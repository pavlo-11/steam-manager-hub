using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Sam.SteamActivity
{
    public sealed class AsfBotControl : IAsfBotControl
    {
        private enum Action { Pause, Resume, Start, Stop }
        private readonly AsfIpcReadClient client;
        private readonly int deadline, interval, startDeadline;
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> Gates =
            new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

        public AsfBotControl(AsfIpcReadClient client) : this(client, 15000, 500) {}
        public AsfBotControl(AsfIpcReadClient client, int startDeadline)
            : this(client, 15000, 200, startDeadline) {}

        internal AsfBotControl(AsfIpcReadClient client, int deadline, int interval, int? startDeadline = null)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.deadline = deadline;
            this.interval = interval;
            this.startDeadline = startDeadline ?? deadline;
        }

        public async Task<BotSnapshot> GetSnapshotAsync(string name, CancellationToken token)
        {
            var read = await client.GetBotSnapshotAsync(name, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return read.Status == BotReadStatus.Success ? read.Snapshot : new BotSnapshot { BotName = name };
        }

        public Task<BotCommandResult> PauseAsync(string n, CancellationToken t) => Execute(n, Action.Pause, t);
        public Task<BotCommandResult> ResumeAsync(string n, CancellationToken t) => Execute(n, Action.Resume, t);
        public Task<BotCommandResult> StartAsync(string n, CancellationToken t) => Execute(n, Action.Start, t);
        public Task<BotCommandResult> StopAsync(string n, CancellationToken t) => Execute(n, Action.Stop, t);

        public async Task<BotCommandResult> StartAfterSamAsync(string name, CancellationToken token) =>
            await ExecuteAfterSamAsync(name, Action.Start, token).ConfigureAwait(false);
        public async Task<BotCommandResult> ResumeAfterSamAsync(string name, CancellationToken token) =>
            await ExecuteAfterSamAsync(name, Action.Resume, token).ConfigureAwait(false);

        private async Task<BotCommandResult> ExecuteAfterSamAsync(string name, Action action, CancellationToken token)
        {
            name = AccountBindingRegistry.SingleBot(name);
            SteamActivitySwitchSignal.SetFarmModeSelected(name);
            using (var guard = await SteamActivitySwitchSignal.RequestAndAcquireAsync(name, TimeSpan.FromSeconds(45), token).ConfigureAwait(false))
            {
                if (guard == null)
                {
                    SteamActivitySwitchSignal.ClearFarmModeSelected(name);
                    return new BotCommandResult { Confirmation = ConfirmationStatus.Timeout, SafeError = "SAM operation did not release the bot." };
                }
                var result = await Execute(name, action, token, true).ConfigureAwait(false);
                if (result.Confirmation == ConfirmationStatus.Confirmed) SteamActivitySwitchSignal.SetFarmModeSelected(name);
                else SteamActivitySwitchSignal.ClearFarmModeSelected(name);
                return result;
            }
        }

        // Use the same cross-process bot guard and account reservation as the SAM lease.
        public async Task<BotCommandResult> StartFarmingAsync(string name, string accountKey, FileTransitionJournal journal,
            bool switchFromSam, CancellationToken token, Func<CancellationToken, Task<string>> releaseGameProcesses = null)
        {
            name = AccountBindingRegistry.SingleBot(name);
            using (var pending = SteamActivitySwitchSignal.BeginFarmSwitch(name))
            {
                if (pending == null) return Result("Bot busy.");
                return await StartFarmingUnderSwitchAsync(name, accountKey, journal, switchFromSam, token, releaseGameProcesses).ConfigureAwait(false);
            }
        }

        private async Task<BotCommandResult> StartFarmingUnderSwitchAsync(string name, string accountKey,
            FileTransitionJournal journal, bool switchFromSam, CancellationToken token, Func<CancellationToken, Task<string>> releaseGameProcesses)
        {
            bool retainFarmMode = false;
            if (switchFromSam) SteamActivitySwitchSignal.SetFarmModeSelected(name);
            try
            {
                using (var guard = switchFromSam
                    ? await SteamActivitySwitchSignal.RequestAndAcquireAsync(name, TimeSpan.FromSeconds(45), token).ConfigureAwait(false)
                    : BeginBot(name))
                {
                    if (guard == null) return Result(switchFromSam ? "SAM operation did not release the bot." : "Bot busy.");
                    using (var wait = CancellationTokenSource.CreateLinkedTokenSource(token))
                    {
                        wait.CancelAfter(TimeSpan.FromSeconds(5));
                        try
                        {
                            using (var reservation = await new WindowsReservationProvider().AcquireAsync(accountKey, wait.Token).ConfigureAwait(false))
                            {
                                if (reservation.WasAbandoned)
                                {
                                    var interrupted = await journal.ReadAsync(accountKey, token).ConfigureAwait(false);
                                    if (interrupted == null || interrupted.Stage == "Completed")
                                        await journal.WriteAsync(new TransitionRecord { AccountKey = accountKey, BotName = name,
                                            StartedUtc = DateTime.UtcNow, Target = ActivityEngine.Sam,
                                            Stage = "Prepared", RecoveryState = "NeedsReview" }, token).ConfigureAwait(false);
                                    return Result("Steam handoff needs recovery.");
                                }
                                var record = await journal.ReadAsync(accountKey, token).ConfigureAwait(false);
                                if (record != null && record.Stage != "Completed") return Result("Steam handoff needs recovery.");

                                if (releaseGameProcesses != null)
                                {
                                    var releaseError = await releaseGameProcesses(token).ConfigureAwait(false);
                                    if (releaseError != null) return Result(releaseError);
                                }
                                token.ThrowIfCancellationRequested();
                                var current = await GetSnapshotAsync(name, token).ConfigureAwait(false);
                                if (current.SteamConnection == SteamConnectionState.Unknown) return Result("ASF bot state unavailable.");
                                if (current.SteamConnection == SteamConnectionState.Disconnected && current.KeepRunning != false)
                                    return Result("ASF is already connecting.", current);
                                if (current.SteamConnection == SteamConnectionState.Connected)
                                {
                                    if (!ulong.TryParse(accountKey, out ulong expected) || current.SteamId != expected)
                                        return Result("ASF account does not match.", current);
                                    if (current.Farm == FarmState.Unknown) return Result("ASF farming state unavailable.", current);
                                }
                                var outcome = current.SteamConnection == SteamConnectionState.Disconnected
                                    ? await StartUnderGuard(name, token).ConfigureAwait(false)
                                    : new BotCommandResult { Confirmation = ConfirmationStatus.Confirmed, StateAfterCommand = current };
                                if (outcome.Confirmation == ConfirmationStatus.Confirmed &&
                                    outcome.StateAfterCommand?.Farm == FarmState.Paused &&
                                    ulong.TryParse(accountKey, out ulong bound) && outcome.StateAfterCommand.SteamId == bound)
                                    outcome = await ResumeUnderGuard(name, token).ConfigureAwait(false);
                                retainFarmMode = outcome.Confirmation == ConfirmationStatus.Confirmed;
                                if (retainFarmMode) SteamActivitySwitchSignal.SetFarmModeSelected(name);
                                return outcome;
                            }
                        }
                        catch (OperationCanceledException) when (!token.IsCancellationRequested && wait.IsCancellationRequested)
                        { return Result("SAM operation did not release the bot."); }
                        catch (System.IO.InvalidDataException) { return Result("Steam handoff needs recovery."); }
                    }
                }
            }
            finally
            {
                if (switchFromSam && !retainFarmMode) SteamActivitySwitchSignal.ClearFarmModeSelected(name);
            }
        }

        private static BotCommandResult Result(string reason, BotSnapshot snapshot = null) =>
            new BotCommandResult { Confirmation = ConfirmationStatus.Failed, SafeError = reason, StateAfterCommand = snapshot };

        private async Task<ConfirmationStatus> Send(string name, Action action, CancellationToken token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, "Api/Bot/" + Uri.EscapeDataString(name) + "/" + action))
            {
                if (action == Action.Pause)
                    request.Content = new StringContent("{\"Permanent\":true,\"ResumeInSeconds\":0}", Encoding.UTF8, "application/json");
                using (var response = await client.Transport.SendAsync(request, token).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) return ConfirmationStatus.Failed;
                    if (response.Content == null) return ConfirmationStatus.Unknown;
                    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var data = new JavaScriptSerializer().DeserializeObject(body) as Dictionary<string, object>;
                    object success;
                    if (data == null || !data.TryGetValue("Success", out success) || !(success is bool))
                        return ConfirmationStatus.Unknown;
                    return (bool)success ? ConfirmationStatus.Confirmed : ConfirmationStatus.Failed;
                }
            }
        }

        // A separate bot command guard prevents another Core process starting
        // the bot while SAM owns its account. No account mutex is taken here.
        internal static IDisposable BeginBot(string name)
        {
            bool created;
            var guard = new EventWaitHandle(false, EventResetMode.ManualReset,
                @"Local\" + WindowsName(name), out created);
            if (created) return guard;
            guard.Dispose();
            return null;
        }

        private static string WindowsName(string name)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
                return "SamBot_" + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(name.ToUpperInvariant())));
        }

        internal Task<BotCommandResult> StopUnderGuard(string name, CancellationToken token) =>
            Execute(name, Action.Stop, token, true);
        internal Task<BotCommandResult> StartUnderGuard(string name, CancellationToken token) =>
            Execute(name, Action.Start, token, true);
        internal Task<BotCommandResult> PauseUnderGuard(string name, CancellationToken token) =>
            Execute(name, Action.Pause, token, true);
        internal Task<BotCommandResult> ResumeUnderGuard(string name, CancellationToken token) =>
            Execute(name, Action.Resume, token, true);

        private async Task<BotCommandResult> Execute(string name, Action action, CancellationToken token, bool guarded = false)
        {
            name = AccountBindingRegistry.SingleBot(name);
            token.ThrowIfCancellationRequested();
            using (var guard = guarded ? null : BeginBot(name))
            {
                if (!guarded && guard == null)
                    return new BotCommandResult { Confirmation = ConfirmationStatus.Failed, SafeError = "Bot busy." };
                return await ExecuteExclusive(name, action, token).ConfigureAwait(false);
            }
        }

        private async Task<BotCommandResult> ExecuteExclusive(string name, Action action, CancellationToken token)
        {
            var gate = Gates.GetOrAdd(name, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync(token).ConfigureAwait(false);
            var result = new BotCommandResult();
            bool commandAccepted = false;
            try
            {
                using (var poll = CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                poll.CancelAfter(action == Action.Start ? startDeadline : deadline);
                if (action == Action.Start && startDeadline != deadline)
                {
                    var before = await client.GetBotSnapshotAsync(name, poll.Token).ConfigureAwait(false);
                    if (before.Status != BotReadStatus.Success || before.Snapshot?.KeepRunning != false ||
                        before.Snapshot.SteamConnection != SteamConnectionState.Disconnected)
                        return new BotCommandResult { Confirmation = ConfirmationStatus.Unknown,
                            StateAfterCommand = before.Snapshot, SafeError = "Start requires an observed stopped bot." };
                }
                try { result.Confirmation = await Send(name, action, poll.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (!token.IsCancellationRequested && !poll.IsCancellationRequested) { result.Confirmation = ConfirmationStatus.Timeout; }
                catch (Exception ex) when (ex is HttpRequestException || ex is ArgumentException || ex is FormatException || ex is InvalidOperationException)
                { result.Confirmation = ConfirmationStatus.Unknown; }

                commandAccepted = result.Confirmation == ConfirmationStatus.Confirmed;
                if (commandAccepted) result.Confirmation = ConfirmationStatus.Timeout;
                    while (true)
                    {
                        var read = await client.GetBotSnapshotAsync(name, poll.Token).ConfigureAwait(false);
                        poll.Token.ThrowIfCancellationRequested();
                        if (read.Snapshot != null) result.StateAfterCommand = read.Snapshot;
                        var s = result.StateAfterCommand;
                        if (!commandAccepted) break;
                        if (action == Action.Start && startDeadline != deadline &&
                            (s?.RequiredInput == 3 || s?.RequiredInput == 5 || s?.RequiredInput == 7))
                        {
                            result.Confirmation = ConfirmationStatus.Unknown;
                            result.SafeError = "Steam Guard input required.";
                            break;
                        }
                        if (read.Status == BotReadStatus.Timeout || read.Status == BotReadStatus.Unavailable)
                        {
                            await Task.Delay(interval, poll.Token).ConfigureAwait(false);
                            continue;
                        }
                        if (read.Status != BotReadStatus.Success || s == null)
                        {
                            result.Confirmation = ConfirmationStatus.Unknown;
                            break;
                        }
                        bool farm = action == Action.Pause || action == Action.Resume;
                        if (farm ? s.Farm == FarmState.Unknown : s.SteamConnection == SteamConnectionState.Unknown)
                        {
                            result.Confirmation = ConfirmationStatus.Unknown;
                            break;
                        }
                        if (farm ? (s.Farm == FarmState.Paused) == (action == Action.Pause)
                                 : action == Action.Start ? s.SteamConnection == SteamConnectionState.Connected
                                 : s.SteamConnection == SteamConnectionState.Disconnected && (startDeadline == deadline || s.KeepRunning == false))
                        {
                            result.Confirmation = ConfirmationStatus.Confirmed;
                            break;
                        }
                        await Task.Delay(interval, poll.Token).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested)
            {
                result.Confirmation = commandAccepted && result.StateAfterCommand == null
                    ? ConfirmationStatus.Unknown : ConfirmationStatus.Timeout;
            }
            finally { gate.Release(); }
            token.ThrowIfCancellationRequested();
            return result;
        }
    }
}
