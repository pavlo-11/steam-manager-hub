using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe
{
    internal enum ActivityEngine { SamEngine, AsfEngine }
    internal enum SteamActivityState { Idle, SAMActive, ASFActive, Transitioning, Conflict, Unknown }

    internal sealed class SteamAccountBinding
    {
        public string AccountKey { get; set; }
        public string AsfBotName { get; set; }
    }

    internal sealed class SteamActivityCoordinator
    {
        private readonly IAsfBotControl _asf;
        private readonly ISteamSessionLockProvider _lockProvider;
        private readonly ITransitionJournal _journal;
        private readonly ConcurrentDictionary<string, SteamActivityState> _states =
            new ConcurrentDictionary<string, SteamActivityState>(StringComparer.OrdinalIgnoreCase);

        public SteamActivityCoordinator(IAsfBotControl asf, ISteamSessionLockProvider lockProvider, ITransitionJournal journal)
        {
            _asf = asf ?? throw new ArgumentNullException(nameof(asf));
            _lockProvider = lockProvider ?? throw new ArgumentNullException(nameof(lockProvider));
            _journal = journal ?? throw new ArgumentNullException(nameof(journal));
        }

        public SteamActivityState GetState(string accountKey)
        {
            SteamActivityState state;
            return !string.IsNullOrWhiteSpace(accountKey) && _states.TryGetValue(accountKey, out state)
                ? state : SteamActivityState.Unknown;
        }

        public async Task<SteamActivityState> RefreshStateAsync(SteamAccountBinding binding, CancellationToken token)
        {
            Validate(binding);
            ISteamSessionLockLease accountLock = await _lockProvider.AcquireAsync(binding.AccountKey, token).ConfigureAwait(false);
            try
            {
                BotSnapshot snapshot = await ReconcileOnAcquireAsync(binding, accountLock, token).ConfigureAwait(false);
                SteamActivityState state = StateFromSnapshot(snapshot);
                _states[binding.AccountKey] = state;
                return state;
            }
            catch (InvalidDataException)
            {
                _states[binding.AccountKey] = SteamActivityState.Conflict;
                throw;
            }
            finally { accountLock.Dispose(); }
        }

        public async Task<SteamActivityLease> AcquireAsync(SteamAccountBinding binding, ActivityEngine target, CancellationToken token)
        {
            Validate(binding);
            if (!Enum.IsDefined(typeof(ActivityEngine), target)) throw new ArgumentOutOfRangeException(nameof(target));
            ISteamSessionLockLease accountLock = await _lockProvider.AcquireAsync(binding.AccountKey, token).ConfigureAwait(false);
            TransitionJournalEntry entry = null;
            try
            {
                BotSnapshot checkedState = await ReconcileOnAcquireAsync(binding, accountLock, token).ConfigureAwait(false);
                if (!IsKnown(checkedState)) throw new InvalidOperationException("Steam/ASF state is unknown; no lease was granted.");

                BotSnapshot original = checkedState;
                entry = new TransitionJournalEntry
                {
                    AccountKey = binding.AccountKey,
                    AsfBotName = binding.AsfBotName,
                    OriginalConnected = original.SteamConnection == SteamConnectionState.Connected,
                    OriginalPaused = original.Farm == FarmState.Paused,
                    TargetEngine = target,
                    Stage = TransitionStage.Prepared,
                    StartedAtUtc = DateTime.UtcNow,
                    LastConfirmation = "NotSent",
                    RecoveryState = JournalRecoveryState.Pending
                };
                await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                _states[binding.AccountKey] = SteamActivityState.Transitioning;

                if (target == ActivityEngine.SamEngine && entry.OriginalConnected)
                {
                    entry.Stage = TransitionStage.StopSent;
                    entry.LastConfirmation = "Pending";
                    await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                    BotActionResult stop = await _asf.StopAsync(binding.AsfBotName, token).ConfigureAwait(false);
                    entry.LastConfirmation = stop?.Confirmation.ToString() ?? "Unknown";
                    await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                    RequireConfirmedConnection(stop, SteamConnectionState.Disconnected, BotAction.Stop);
                }
                else if (target == ActivityEngine.AsfEngine && !entry.OriginalConnected)
                {
                    entry.Stage = TransitionStage.StartSent;
                    entry.LastConfirmation = "Pending";
                    await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                    BotActionResult start = await _asf.StartAsync(binding.AsfBotName, token).ConfigureAwait(false);
                    entry.LastConfirmation = start?.Confirmation.ToString() ?? "Unknown";
                    await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                    RequireConfirmedConnection(start, SteamConnectionState.Connected, BotAction.Start);
                }

                entry.Stage = TransitionStage.LeaseActive;
                entry.LastConfirmation = "Confirmed";
                await _journal.WriteAsync(entry, token).ConfigureAwait(false);
                _states[binding.AccountKey] = target == ActivityEngine.SamEngine ? SteamActivityState.SAMActive : SteamActivityState.ASFActive;
                return new SteamActivityLease(() => ReleaseAsync(binding, entry, accountLock));
            }
            catch
            {
                if (entry != null)
                {
                    try
                    {
                        entry.RecoveryState = JournalRecoveryState.Pending;
                        await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                    }
                    catch { }
                }
                if (_states[binding.AccountKey] == SteamActivityState.Transitioning)
                {
                    BotSnapshot observed = null;
                    try { observed = await _asf.GetSnapshotAsync(binding.AsfBotName, CancellationToken.None).ConfigureAwait(false); } catch { }
                    _states[binding.AccountKey] = observed == null || !IsKnown(observed)
                        ? SteamActivityState.Unknown : SteamActivityState.Conflict;
                }
                accountLock.Dispose();
                throw;
            }
        }

        private async Task<BotSnapshot> ReconcileOnAcquireAsync(SteamAccountBinding binding, ISteamSessionLockLease accountLock, CancellationToken token)
        {
            TransitionJournalEntry entry;
            try { entry = await _journal.ReadAsync(binding.AccountKey, binding.AsfBotName, token).ConfigureAwait(false); }
            catch (InvalidDataException)
            {
                _states[binding.AccountKey] = SteamActivityState.Conflict;
                throw;
            }

            // Always read after acquiring the named mutex. This is mandatory after
            // AbandonedMutexException and also avoids trusting stale process state.
            BotSnapshot current = await _asf.GetSnapshotAsync(binding.AsfBotName, token).ConfigureAwait(false);
            if (!IsKnown(current))
            {
                _states[binding.AccountKey] = SteamActivityState.Unknown;
                if (entry != null)
                {
                    entry.RecoveryState = JournalRecoveryState.AwaitingIpc;
                    await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                }
                throw new InvalidOperationException("ASF state could not be verified; no Steam lease or recovery command was issued.");
            }

            if (entry == null)
            {
                _states[binding.AccountKey] = StateFromSnapshot(current);
                return current;
            }

            if (entry.RecoveryState == JournalRecoveryState.Conflict)
            {
                _states[binding.AccountKey] = SteamActivityState.Conflict;
                throw new InvalidOperationException("Transition journal is marked Conflict and requires explicit manual reconciliation.");
            }

            if (!MatchesOriginal(entry, current))
            {
                if (!IsPlausibleInterruptedState(entry, current))
                {
                    entry.RecoveryState = JournalRecoveryState.Conflict;
                    entry.LastConfirmation = "ObservedStateMismatch";
                    await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                    _states[binding.AccountKey] = SteamActivityState.Conflict;
                    throw new InvalidOperationException("Live ASF state differs from the journal outside the expected transition; automatic commands were withheld.");
                }

                await RestoreOriginalAsync(binding, entry, CancellationToken.None).ConfigureAwait(false);
                current = await _asf.GetSnapshotAsync(binding.AsfBotName, CancellationToken.None).ConfigureAwait(false);
                if (!MatchesOriginal(entry, current))
                {
                    _states[binding.AccountKey] = SteamActivityState.Conflict;
                    throw new InvalidOperationException("ASF restoration could not be verified; no lease was granted.");
                }
            }

            entry.Stage = TransitionStage.Restored;
            entry.RecoveryState = JournalRecoveryState.Restored;
            entry.LastConfirmation = "Confirmed";
            await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
            await _journal.DeleteAsync(binding.AccountKey, CancellationToken.None).ConfigureAwait(false);
            _states[binding.AccountKey] = StateFromSnapshot(current);
            return current;
        }

        private async Task ReleaseAsync(SteamAccountBinding binding, TransitionJournalEntry entry, ISteamSessionLockLease accountLock)
        {
            _states[binding.AccountKey] = SteamActivityState.Transitioning;
            try
            {
                entry.Stage = TransitionStage.LeaseReleased;
                entry.RecoveryState = JournalRecoveryState.Restoring;
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                await RestoreOriginalAsync(binding, entry, CancellationToken.None).ConfigureAwait(false);
                BotSnapshot restored = await _asf.GetSnapshotAsync(binding.AsfBotName, CancellationToken.None).ConfigureAwait(false);
                if (!MatchesOriginal(entry, restored)) throw new InvalidOperationException("Restored ASF state did not match the journal baseline.");
                entry.Stage = TransitionStage.Restored;
                entry.RecoveryState = JournalRecoveryState.Restored;
                entry.LastConfirmation = "Confirmed";
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                await _journal.DeleteAsync(binding.AccountKey, CancellationToken.None).ConfigureAwait(false);
                _states[binding.AccountKey] = StateFromSnapshot(restored);
            }
            catch (Exception ex)
            {
                try
                {
                    entry.RecoveryState = ex is OperationCanceledException ? JournalRecoveryState.AwaitingIpc : JournalRecoveryState.Pending;
                    await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                }
                catch { }
                BotSnapshot current = null;
                try { current = await _asf.GetSnapshotAsync(binding.AsfBotName, CancellationToken.None).ConfigureAwait(false); } catch { }
                _states[binding.AccountKey] = current == null || !IsKnown(current) ? SteamActivityState.Unknown : SteamActivityState.Conflict;
                throw new InvalidOperationException("Could not restore the ASF state captured before the Steam activity lease. Journal retained for reconciliation.", ex);
            }
            finally { accountLock.Dispose(); }
        }

        private async Task RestoreOriginalAsync(SteamAccountBinding binding, TransitionJournalEntry entry, CancellationToken token)
        {
            BotSnapshot current = await _asf.GetSnapshotAsync(binding.AsfBotName, token).ConfigureAwait(false);
            if (!IsKnown(current)) throw new InvalidOperationException("ASF state is unknown; restoration commands are withheld.");

            bool desiredConnected = entry.OriginalConnected;
            bool connected = current.SteamConnection == SteamConnectionState.Connected;
            if (connected != desiredConnected)
            {
                entry.Stage = TransitionStage.RestoringConnection;
                entry.RecoveryState = JournalRecoveryState.Restoring;
                entry.LastConfirmation = "Pending";
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                BotAction action = desiredConnected ? BotAction.Start : BotAction.Stop;
                BotActionResult result = desiredConnected
                    ? await _asf.StartAsync(binding.AsfBotName, token).ConfigureAwait(false)
                    : await _asf.StopAsync(binding.AsfBotName, token).ConfigureAwait(false);
                entry.LastConfirmation = result?.Confirmation.ToString() ?? "Unknown";
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                RequireConfirmedConnection(result, desiredConnected ? SteamConnectionState.Connected : SteamConnectionState.Disconnected, action);
                current = await _asf.GetSnapshotAsync(binding.AsfBotName, token).ConfigureAwait(false);
                if (!IsKnown(current) || (current.SteamConnection == SteamConnectionState.Connected) != desiredConnected)
                    throw new InvalidOperationException("Connection restoration was not visible in a fresh ASF snapshot.");
            }

            bool paused = current.Farm == FarmState.Paused;
            if (paused != entry.OriginalPaused)
            {
                entry.Stage = TransitionStage.RestoringFarmPause;
                entry.RecoveryState = JournalRecoveryState.Restoring;
                entry.LastConfirmation = "Pending";
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                BotAction action = entry.OriginalPaused ? BotAction.Pause : BotAction.Resume;
                BotActionResult result = entry.OriginalPaused
                    ? await _asf.PauseAsync(binding.AsfBotName, token).ConfigureAwait(false)
                    : await _asf.ResumeAsync(binding.AsfBotName, token).ConfigureAwait(false);
                entry.LastConfirmation = result?.Confirmation.ToString() ?? "Unknown";
                await _journal.WriteAsync(entry, CancellationToken.None).ConfigureAwait(false);
                if (result == null || result.Confirmation != ConfirmationStatus.Confirmed)
                    throw new InvalidOperationException(action + " farmer state restoration was not confirmed.");
                current = await _asf.GetSnapshotAsync(binding.AsfBotName, token).ConfigureAwait(false);
                if (!IsKnown(current) || (current.Farm == FarmState.Paused) != entry.OriginalPaused)
                    throw new InvalidOperationException(action + " farmer pause state was not visible in a fresh ASF snapshot.");
            }
        }

        private static bool IsPlausibleInterruptedState(TransitionJournalEntry entry, BotSnapshot current)
        {
            bool connected = current.SteamConnection == SteamConnectionState.Connected;
            bool connectionMatches = connected == entry.OriginalConnected;
            bool pauseMatches = (current.Farm == FarmState.Paused) == entry.OriginalPaused;
            if (connectionMatches && pauseMatches) return true;

            bool inRestorePhase = entry.Stage == TransitionStage.LeaseReleased ||
                entry.Stage == TransitionStage.RestoringConnection || entry.Stage == TransitionStage.RestoringFarmPause;
            bool expectedConnectionChange = entry.OriginalConnected
                ? !connected && entry.TargetEngine == ActivityEngine.SamEngine && entry.Stage != TransitionStage.Prepared
                : connected && entry.TargetEngine == ActivityEngine.AsfEngine && entry.Stage != TransitionStage.Prepared;
            bool pauseMismatchAllowed = pauseMatches || entry.Stage == TransitionStage.RestoringFarmPause;
            return pauseMismatchAllowed && (expectedConnectionChange || (connectionMatches && inRestorePhase && entry.Stage == TransitionStage.RestoringFarmPause));
        }

        private static bool MatchesOriginal(TransitionJournalEntry entry, BotSnapshot snapshot)
        {
            return IsKnown(snapshot) &&
                (snapshot.SteamConnection == SteamConnectionState.Connected) == entry.OriginalConnected &&
                (snapshot.Farm == FarmState.Paused) == entry.OriginalPaused;
        }

        private static void RequireConfirmedConnection(BotActionResult result, SteamConnectionState expected, BotAction action)
        {
            if (result == null || result.Confirmation != ConfirmationStatus.Confirmed || result.StateAfterCommand == null || result.StateAfterCommand.SteamConnection != expected)
                throw new InvalidOperationException(action + " was not confirmed; Steam lease was not granted.");
        }

        private static bool IsKnown(BotSnapshot snapshot)
        { return snapshot != null && snapshot.SteamConnection != SteamConnectionState.Unknown && snapshot.Farm != FarmState.Unknown; }

        private static SteamActivityState StateFromSnapshot(BotSnapshot snapshot)
        {
            if (snapshot == null || snapshot.SteamConnection == SteamConnectionState.Unknown) return SteamActivityState.Unknown;
            return snapshot.SteamConnection == SteamConnectionState.Connected ? SteamActivityState.ASFActive : SteamActivityState.Idle;
        }

        private static void Validate(SteamAccountBinding binding)
        {
            if (binding == null || string.IsNullOrWhiteSpace(binding.AccountKey) || string.IsNullOrWhiteSpace(binding.AsfBotName))
                throw new ArgumentException("A stable account key and one ASF bot name are required.", nameof(binding));
        }
    }

    internal sealed class SteamActivityLease
    {
        private readonly object _sync = new object();
        private Func<Task> _release;
        private Task _releaseTask;
        internal SteamActivityLease(Func<Task> release) { _release = release ?? throw new ArgumentNullException(nameof(release)); }
        public Task ReleaseAsync()
        {
            lock (_sync)
            {
                if (_releaseTask == null)
                {
                    Func<Task> release = _release;
                    _release = null;
                    _releaseTask = release();
                }
                return _releaseTask;
            }
        }
    }
}
