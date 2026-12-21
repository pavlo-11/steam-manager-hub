using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using AsfIpcProbe;

namespace Sam.SteamActivity
{
    internal sealed class WindowsReservationProvider : ISteamSessionReservationProvider
    {
        private readonly WindowsNamedMutexSteamSessionLockProvider provider = new WindowsNamedMutexSteamSessionLockProvider();

        public async Task<ISteamSessionReservation> AcquireAsync(string key, CancellationToken token) =>
            new Reservation(await provider.AcquireAsync(key, token).ConfigureAwait(false));

        private sealed class Reservation : ISteamSessionReservation
        {
            private readonly ISteamSessionLockLease lease;
            internal Reservation(ISteamSessionLockLease lease) { this.lease = lease; }
            public bool WasAbandoned => lease.WasAbandoned;
            public void Dispose() => lease.Dispose();
        }
    }

    public enum ActivityResult { Unknown, Completed, Busy, RecoveryRequired, Unbound, StopFailed, ConfirmationRequired }

    public sealed class SteamSessionReleaseException : InvalidOperationException
    {
        public SteamSessionReleaseException() : base("Steam session release could not be confirmed.") { }
    }

    public sealed class SteamActivityCoordinator
    {
        private readonly AccountBindingRegistry bindings;
        private readonly IAsfBotControl bots;
        private readonly FileTransitionJournal journal;
        private readonly ISteamSessionReservationProvider locks = new WindowsReservationProvider();

        public SteamActivityCoordinator(AccountBindingRegistry bindings, IAsfBotControl bots, FileTransitionJournal journal)
        {
            this.bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));
            this.bots = bots ?? throw new ArgumentNullException(nameof(bots));
            this.journal = journal ?? throw new ArgumentNullException(nameof(journal));
        }

        private async Task<BotSnapshot> Observe(string name, CancellationToken token)
        {
            var s = await bots.GetSnapshotAsync(name, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return s != null && string.Equals(name, s.BotName, StringComparison.OrdinalIgnoreCase)
                && s.SteamConnection != SteamConnectionState.Unknown && s.Farm != FarmState.Unknown
                && Enum.IsDefined(typeof(SteamConnectionState), s.SteamConnection)
                && Enum.IsDefined(typeof(FarmState), s.Farm) ? s : null;
        }

        public Task<ActivityResult> RunSamAsync(string key, Func<CancellationToken, Task> operation, CancellationToken token)
        {
            if (operation == null) throw new ArgumentNullException(nameof(operation));
            return RunSamAuthorizedAsync(key, (_, ct) => operation(ct), token);
        }

        public Task<ActivityResult> ReconcileAsync(string key, CancellationToken token) =>
            RunTransitionAsync(key, null, token);

        // Local contexts share the very same account reservation as the ASF transition.
        // Confirmation and release of the previous context happen before acquiring it.
        public static async Task<ActivityResult> RunIndependentAsync(string key,
            Func<CancellationToken, Task> operation, CancellationToken token)
        {
            ISteamSessionReservation reservation;
            using (var wait = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                wait.CancelAfter(TimeSpan.FromSeconds(1));
                try { reservation = await new WindowsReservationProvider().AcquireAsync(key, wait.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (!token.IsCancellationRequested) { return ActivityResult.Busy; }
            }
            using (reservation)
            {
                token.ThrowIfCancellationRequested();
                if (reservation.WasAbandoned) return ActivityResult.RecoveryRequired;
                await operation(token).ConfigureAwait(false);
                return ActivityResult.Completed;
            }
        }

        public Task<ActivityResult> RunSamAuthorizedAsync(string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, CancellationToken token)
            => RunSamAuthorizedAsync(key, operation, false, token);

        public Task<ActivityResult> RunSamAuthorizedAsync(string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, bool leaveAsfStopped, CancellationToken token, bool allowStopAsf = true)
        {
            if (operation == null) throw new ArgumentNullException(nameof(operation));
            return RunTransitionAsync(key, operation, leaveAsfStopped, token, allowStopAsf);
        }

        private async Task<ActivityResult> RunTransitionAsync(string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, CancellationToken token) =>
            await RunTransitionAsync(key, operation, false, token).ConfigureAwait(false);

        private async Task<ActivityResult> RunTransitionAsync(string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, bool leaveAsfStopped, CancellationToken token, bool allowStopAsf = true)
        {
            token.ThrowIfCancellationRequested();
            SteamAccountBinding binding;
            if (!bindings.TryGet(key, out binding)) return ActivityResult.Unbound;
            key = binding.AccountKey;
            string name = binding.BotName;
            FileStream guard;
            try { guard = journal.Begin(key); }
            catch (IOException ex) when ((ex.HResult & 65535) == 32) { return ActivityResult.Busy; }
            using (guard)
            using (var botGuard = AsfBotControl.BeginBot(name))
            {
                if (botGuard == null) return ActivityResult.Busy;
                ISteamSessionReservation reservation;
                using (var wait = CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    wait.CancelAfter(TimeSpan.FromSeconds(15));
                    try { reservation = await locks.AcquireAsync(key, wait.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) when (!token.IsCancellationRequested) { return ActivityResult.Busy; }
                }
                using (reservation)
                {
                    TransitionRecord old;
                    try { old = await journal.ReadAsync(key, token).ConfigureAwait(false); }
                    catch (InvalidDataException) { return ActivityResult.RecoveryRequired; }
                    bool pending = old != null && old.Stage != "Completed" && old.RecoveryState != "Reconciled";
                    if (reservation.WasAbandoned)
                    {
                        if (!pending)
                            old = new TransitionRecord { AccountKey = key, BotName = name, StartedUtc = DateTime.UtcNow,
                                Target = ActivityEngine.Sam, Stage = "Prepared" };
                        old.RecoveryState = "NeedsReview";
                        await journal.WriteAsync(old, CancellationToken.None).ConfigureAwait(false);
                        pending = true;
                        if (operation != null) return ActivityResult.RecoveryRequired;
                    }
                    var current = await Observe(name, token).ConfigureAwait(false);
                    if (operation == null)
                    {
                        if (current == null) return ActivityResult.Unknown;
                        if (pending)
                        {
                            if (old.RecoveryState == "Conflict" || !string.Equals(old.BotName, name, StringComparison.OrdinalIgnoreCase))
                                return ActivityResult.RecoveryRequired;
                            if (old.RecoveryState == "NeedsReview")
                            {
                                // An abandoned mutex has no trustworthy baseline. A
                                // confirmed disconnected snapshot permits clearing the
                                // recovery marker without issuing any ASF command.
                                if (current.SteamConnection != SteamConnectionState.Disconnected)
                                    return ActivityResult.RecoveryRequired;
                                old.Stage = old.RecoveryState = "Completed";
                                old.LastConfirmation = ConfirmationStatus.Confirmed;
                                await journal.WriteAsync(old, token).ConfigureAwait(false);
                                return ActivityResult.Completed;
                            }
                            bool originalConnected = current.SteamConnection == SteamConnectionState.Connected;
                            bool originalPaused = current.Farm == FarmState.Paused;
                            bool matchesOriginal = originalConnected == old.OriginalConnected && originalPaused == old.OriginalPaused;
                            bool interruptedStop = old.OriginalConnected &&
                                current.SteamConnection == SteamConnectionState.Disconnected &&
                                (old.Stage == "Stopping" || old.Stage == "Stopped" || old.Stage == "Active" ||
                                 old.Stage == "RestoringConnection" || old.Stage == "RestoringFarmPause");
                            bool interruptedPauseRestore = old.OriginalConnected &&
                                current.SteamConnection == SteamConnectionState.Connected &&
                                old.Stage == "RestoringFarmPause";
                            if (!matchesOriginal && !interruptedStop && !interruptedPauseRestore)
                                return ActivityResult.RecoveryRequired;
                            if (!matchesOriginal)
                            {
                                old.RecoveryState = "Restoring";
                                await journal.WriteAsync(old, CancellationToken.None).ConfigureAwait(false);
                                try { await RestoreOriginalAsync(name, old).ConfigureAwait(false); }
                                catch
                                {
                                    old.Stage = "Active";
                                    old.RecoveryState = "Restoring";
                                    try { await journal.WriteAsync(old, CancellationToken.None).ConfigureAwait(false); } catch { }
                                    return ActivityResult.RecoveryRequired;
                                }
                            }
                            old.Stage = old.RecoveryState = "Completed";
                            old.LastConfirmation = ConfirmationStatus.Confirmed;
                            await journal.WriteAsync(old, token).ConfigureAwait(false);
                        }
                        return ActivityResult.Completed;
                    }
                    if (current == null) return ActivityResult.Unknown;
                    if (pending)
                    {
                        if (old.RecoveryState == "NeedsReview" || !string.Equals(old.BotName, name, StringComparison.OrdinalIgnoreCase) || old.Stage != "Prepared" ||
                            old.OriginalConnected !=
                                (current.SteamConnection == SteamConnectionState.Connected) ||
                            old.OriginalPaused != (current.Farm == FarmState.Paused))
                            return ActivityResult.RecoveryRequired;
                        // Reconciled. Only the newly requested operation may run.
                    }

                    bool mustStop = current.SteamConnection == SteamConnectionState.Connected || current.KeepRunning == true;
                    if (mustStop && !allowStopAsf) return ActivityResult.ConfirmationRequired;

                    using (var switchSignal = SteamActivitySwitchSignal.BeginSam(name))
                    {
                    var record = new TransitionRecord
                    {
                        AccountKey = key, BotName = name, StartedUtc = DateTime.UtcNow,
                        OriginalConnected = current.SteamConnection == SteamConnectionState.Connected,
                        OriginalPaused = current.Farm == FarmState.Paused, Stage = "Prepared",
                        RecoveryState = "Pending", Target = ActivityEngine.Sam
                    };
                    await journal.WriteAsync(record, token).ConfigureAwait(false);
                    if (mustStop)
                    {
                        record.Stage = "Stopping";
                        await journal.WriteAsync(record, token).ConfigureAwait(false);
                        var stop = await (bots is AsfBotControl control
                            ? control.StopUnderGuard(name, token)
                            : bots.StopAsync(name, token)).ConfigureAwait(false);
                        record.LastConfirmation = stop?.Confirmation ?? ConfirmationStatus.Unknown;
                        if (record.LastConfirmation != ConfirmationStatus.Confirmed ||
                            stop.StateAfterCommand?.SteamConnection != SteamConnectionState.Disconnected ||
                            stop.StateAfterCommand.KeepRunning == true ||
                            !string.Equals(stop.StateAfterCommand.BotName, name, StringComparison.OrdinalIgnoreCase))
                        {
                            await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                            return record.LastConfirmation == ConfirmationStatus.Failed ? ActivityResult.StopFailed : ActivityResult.Unknown;
                        }
                    }
                    record.Stage = "Stopped";
                    await journal.WriteAsync(record, token).ConfigureAwait(false);
                    // Check again after Stop while the account mutex is still held.
                    var verified = await Observe(name, token).ConfigureAwait(false);
                    if (verified == null) return ActivityResult.Unknown;
                    if (verified.SteamConnection != SteamConnectionState.Disconnected || verified.KeepRunning == true)
                        return ActivityResult.RecoveryRequired;
                    record.Stage = "Active";
                    await journal.WriteAsync(record, token).ConfigureAwait(false);
                    if (!switchSignal.IsRequested) SteamActivitySwitchSignal.ClearFarmModeSelected(name);
                    token.ThrowIfCancellationRequested();
                    Exception operationFailure = null;
                    try
                    {
                        using (var lifetime = CancellationTokenSource.CreateLinkedTokenSource(token))
                        {
                            Func<CancellationToken, Task> verify = async ct =>
                            {
                                using (var check = CancellationTokenSource.CreateLinkedTokenSource(ct, lifetime.Token))
                                {
                                    var state = await Observe(name, check.Token).ConfigureAwait(false);
                                    if (state?.SteamConnection != SteamConnectionState.Disconnected || state.KeepRunning == true)
                                    {
                                        lifetime.Cancel();
                                        throw new InvalidOperationException("ASF disconnection lost.");
                                    }
                                }
                            };
                            var monitor = MonitorAsync(verify, lifetime, switchSignal);
                            try
                            {
                                await operation(verify, lifetime.Token).ConfigureAwait(false);
                                lifetime.Token.ThrowIfCancellationRequested();
                            }
                            finally
                            {
                                lifetime.Cancel();
                                await monitor.ConfigureAwait(false);
                            }
                        }
                    }
                    catch (SteamSessionReleaseException)
                    {
                        record.RecoveryState = "NeedsReview";
                        record.LastConfirmation = ConfirmationStatus.Unknown;
                        await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                        return ActivityResult.RecoveryRequired;
                    }
                    catch (Exception ex) { operationFailure = ex; }
                    if (leaveAsfStopped || switchSignal.IsRequested)
                    {
                        var after = await Observe(name, CancellationToken.None).ConfigureAwait(false);
                        if (after == null || after.SteamConnection != SteamConnectionState.Disconnected || after.KeepRunning == true)
                        {
                            record.Stage = "Active";
                            record.RecoveryState = "NeedsReview";
                            record.LastConfirmation = ConfirmationStatus.Unknown;
                            try { await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false); } catch { }
                            return ActivityResult.Unknown;
                        }
                        record.Stage = record.RecoveryState = "Completed";
                        record.LastConfirmation = ConfirmationStatus.Confirmed;
                        await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                        if (operationFailure != null) ExceptionDispatchInfo.Capture(operationFailure).Throw();
                        return ActivityResult.Completed;
                    }
                    // SAM's Steam client has been disposed by the guarded operation
                    // before control returns here. Restore only the connection/farm
                    // state observed before Stop; never start a bot that was offline.
                    try
                    {
                        record.RecoveryState = "Restoring";
                        await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                        await RestoreOriginalAsync(name, record).ConfigureAwait(false);
                        record.Stage = record.RecoveryState = "Completed";
                        record.LastConfirmation = ConfirmationStatus.Confirmed;
                        await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                    }
                    catch
                    {
                        record.Stage = "Active";
                        record.RecoveryState = "Restoring";
                        try { await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false); } catch { }
                        return ActivityResult.RecoveryRequired;
                    }
                    if (operationFailure != null) ExceptionDispatchInfo.Capture(operationFailure).Throw();
                    return ActivityResult.Completed;
                    }
                }
            }
        }

        private static async Task MonitorAsync(Func<CancellationToken, Task> verify, CancellationTokenSource lifetime,
            SteamActivitySwitchSignal switchSignal)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), lifetime.Token).ConfigureAwait(false);
                    if (switchSignal.IsRequested)
                    {
                        lifetime.Cancel();
                        return;
                    }
                    await verify(lifetime.Token).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
            catch { lifetime.Cancel(); }
        }

        private async Task RestoreOriginalAsync(string name, TransitionRecord record)
        {
            var current = await Observe(name, CancellationToken.None).ConfigureAwait(false);
            if (current == null) throw new InvalidOperationException("ASF state is unknown; restoration was withheld.");

            bool connected = current.SteamConnection == SteamConnectionState.Connected;
            if (connected != record.OriginalConnected)
            {
                if (!record.OriginalConnected)
                    throw new InvalidOperationException("ASF connected unexpectedly while SAM held the lease; automatic Stop was withheld.");
                record.Stage = "RestoringConnection";
                await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                var result = await (bots is AsfBotControl startControl
                    ? startControl.StartUnderGuard(name, CancellationToken.None)
                    : bots.StartAsync(name, CancellationToken.None)).ConfigureAwait(false);
                if (result == null || result.Confirmation != ConfirmationStatus.Confirmed ||
                    result.StateAfterCommand == null ||
                    (result.StateAfterCommand.SteamConnection == SteamConnectionState.Connected) != record.OriginalConnected)
                    throw new InvalidOperationException("ASF connection restoration was not confirmed.");
                current = await Observe(name, CancellationToken.None).ConfigureAwait(false);
                if (current == null || (current.SteamConnection == SteamConnectionState.Connected) != record.OriginalConnected)
                    throw new InvalidOperationException("ASF connection restoration did not persist.");
            }

            // FarmState.Idle and FarmState.Farming both mean unpaused for this
            // handoff. Preserve only the pause bit that was actually captured.
            bool paused = current.Farm == FarmState.Paused;
            if (paused != record.OriginalPaused)
            {
                record.Stage = "RestoringFarmPause";
                await journal.WriteAsync(record, CancellationToken.None).ConfigureAwait(false);
                var result = record.OriginalPaused
                    ? await (bots is AsfBotControl pauseControl
                        ? pauseControl.PauseUnderGuard(name, CancellationToken.None)
                        : bots.PauseAsync(name, CancellationToken.None)).ConfigureAwait(false)
                    : await (bots is AsfBotControl resumeControl
                        ? resumeControl.ResumeUnderGuard(name, CancellationToken.None)
                        : bots.ResumeAsync(name, CancellationToken.None)).ConfigureAwait(false);
                if (result == null || result.Confirmation != ConfirmationStatus.Confirmed ||
                    result.StateAfterCommand == null ||
                    (result.StateAfterCommand.Farm == FarmState.Paused) != record.OriginalPaused)
                    throw new InvalidOperationException("ASF farmer pause restoration was not confirmed.");
                current = await Observe(name, CancellationToken.None).ConfigureAwait(false);
                if (current == null || (current.Farm == FarmState.Paused) != record.OriginalPaused)
                    throw new InvalidOperationException("ASF farmer pause restoration did not persist.");
            }
        }
    }
}
