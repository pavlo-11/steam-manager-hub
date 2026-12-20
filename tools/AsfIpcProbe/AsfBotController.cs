using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe
{
    internal enum FarmState { Unknown, Idle, Farming, Paused }
    internal enum SteamConnectionState { Unknown, Disconnected, Connected }
    internal enum BotAction { Pause, Resume, Start, Stop }
    internal enum ConfirmationStatus { Confirmed, Timeout, Failed, Unknown }
    internal enum CommandDisposition { Accepted, Rejected, Unknown }

    internal sealed class BotSnapshot
    {
        public string BotName { get; set; }
        public FarmState Farm { get; set; }
        public SteamConnectionState SteamConnection { get; set; }
        public bool CanRunSamSteamOperation => SteamConnection == SteamConnectionState.Disconnected;
    }

    internal sealed class BotActionResult
    {
        public BotAction Action { get; set; }
        public HttpStatusCode? HttpStatus { get; set; }
        public bool CommandAccepted { get; set; }
        public CommandDisposition CommandDisposition { get; set; }
        public ConfirmationStatus Confirmation { get; set; }
        public string CommandError { get; set; }
        public BotSnapshot StateAfterCommand { get; set; }
        public string StateReadError { get; set; }
        public bool SteamDisconnected => StateAfterCommand != null && StateAfterCommand.SteamConnection == SteamConnectionState.Disconnected;
    }

    // Narrow contract for a future SAM SteamActivityCoordinator. This interface
    // reports ASF state and actions; it does not claim that pausing farming logs Steam out.
    internal interface IAsfBotControl
    {
        Task<BotSnapshot> GetSnapshotAsync(string botName, CancellationToken token);
        Task<BotActionResult> PauseAsync(string botName, CancellationToken token);
        Task<BotActionResult> ResumeAsync(string botName, CancellationToken token);
        Task<BotActionResult> StartAsync(string botName, CancellationToken token);
        Task<BotActionResult> StopAsync(string botName, CancellationToken token);
    }

    internal sealed class AsfBotController : IAsfBotControl
    {
        private readonly AsfIpcClient _client;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _botLocks = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);
        private readonly TimeSpan _confirmationTimeout;
        private readonly TimeSpan _pollInterval;

        public AsfBotController(AsfIpcClient client, TimeSpan? confirmationTimeout = null, TimeSpan? pollInterval = null)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _confirmationTimeout = confirmationTimeout ?? TimeSpan.FromSeconds(15);
            _pollInterval = pollInterval ?? TimeSpan.FromMilliseconds(500);
            if (_confirmationTimeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(confirmationTimeout));
            if (_pollInterval <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(pollInterval));
        }

        public Task<BotSnapshot> GetSnapshotAsync(string botName, CancellationToken token)
        { return WithBotLockAsync(botName, () => ReadSnapshotAsync(botName, token), token); }

        public Task<BotActionResult> PauseAsync(string botName, CancellationToken token)
        { return ExecuteAsync(botName, BotAction.Pause, () => _client.PauseBotAsync(botName, permanent: true, resumeInSeconds: 0, token), token); }

        public Task<BotActionResult> ResumeAsync(string botName, CancellationToken token)
        { return ExecuteAsync(botName, BotAction.Resume, () => _client.ResumeBotAsync(botName, token), token); }

        public Task<BotActionResult> StartAsync(string botName, CancellationToken token)
        { return ExecuteAsync(botName, BotAction.Start, () => _client.StartBotAsync(botName, token), token); }

        public Task<BotActionResult> StopAsync(string botName, CancellationToken token)
        { return ExecuteAsync(botName, BotAction.Stop, () => _client.StopBotAsync(botName, token), token); }

        private async Task<BotActionResult> ExecuteAsync(string botName, BotAction action, Func<Task<ProbeResult<bool>>> send, CancellationToken token)
        {
            ValidateBotName(botName);
            SemaphoreSlim botLock = GetBotLock(botName);
            await botLock.WaitAsync(token).ConfigureAwait(false);
            try
            {
                ProbeResult<bool> command;
                try { command = await send().ConfigureAwait(false); }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    command = ProbeResult<bool>.Fail(0, "Command failed (" + ex.GetType().Name + ").");
                }

                BotSnapshot snapshot = null;
                string readError = null;
                ConfirmationStatus confirmation = ConfirmationStatus.Unknown;
                CommandDisposition disposition = command.ApiSuccess ? CommandDisposition.Accepted :
                    command.DefinitiveRejection ? CommandDisposition.Rejected : CommandDisposition.Unknown;
                try
                {
                    if (disposition == CommandDisposition.Rejected)
                    {
                        snapshot = await ReadSnapshotAsync(botName, token).ConfigureAwait(false);
                        confirmation = ConfirmationStatus.Failed;
                    }
                    else
                    {
                        PollingOutcome outcome = await PollForConfirmationAsync(botName, action, token).ConfigureAwait(false);
                        confirmation = outcome.Confirmation;
                        snapshot = outcome.Snapshot;
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) { readError = "State refresh failed (" + ex.GetType().Name + ")."; }
                if (readError != null && disposition != CommandDisposition.Rejected) confirmation = ConfirmationStatus.Unknown;
                if (snapshot == null && readError == null) readError = "Bot state is unknown because IPC returned no usable state.";

                return new BotActionResult
                {
                    Action = action,
                    HttpStatus = command.StatusCode == 0 ? (HttpStatusCode?)null : command.StatusCode,
                    CommandAccepted = command.ApiSuccess,
                    CommandDisposition = disposition,
                    Confirmation = confirmation,
                    CommandError = command.Error,
                    StateAfterCommand = snapshot,
                    StateReadError = readError
                };
            }
            finally { botLock.Release(); }
        }

        private async Task<PollingOutcome> PollForConfirmationAsync(string botName, BotAction action, CancellationToken token)
        {
            bool observedRelevantState = false;
            BotSnapshot lastSnapshot = null;
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                timeout.CancelAfter(_confirmationTimeout);
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    BotSnapshot snapshot = null;
                    try { snapshot = await ReadSnapshotAsync(botName, timeout.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) when (!token.IsCancellationRequested) { break; }
                    if (timeout.IsCancellationRequested) break;

                    if (snapshot != null)
                    {
                        lastSnapshot = snapshot;
                        bool relevant;
                        bool confirmed = IsExpectedState(action, snapshot, out relevant);
                        observedRelevantState |= relevant;
                        if (confirmed) return new PollingOutcome(ConfirmationStatus.Confirmed, snapshot);
                    }

                    try { await Task.Delay(_pollInterval, timeout.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) when (!token.IsCancellationRequested) { break; }
                }
            }
            token.ThrowIfCancellationRequested();

            return new PollingOutcome(observedRelevantState ? ConfirmationStatus.Timeout : ConfirmationStatus.Unknown, lastSnapshot);
        }

        private sealed class PollingOutcome
        {
            public ConfirmationStatus Confirmation { get; private set; }
            public BotSnapshot Snapshot { get; private set; }
            public PollingOutcome(ConfirmationStatus confirmation, BotSnapshot snapshot)
            { Confirmation = confirmation; Snapshot = snapshot; }
        }

        private static bool IsExpectedState(BotAction action, BotSnapshot snapshot, out bool relevant)
        {
            switch (action)
            {
                case BotAction.Pause:
                    relevant = snapshot.Farm != FarmState.Unknown;
                    return snapshot.Farm == FarmState.Paused;
                case BotAction.Resume:
                    relevant = snapshot.Farm != FarmState.Unknown;
                    return snapshot.Farm != FarmState.Unknown && snapshot.Farm != FarmState.Paused;
                case BotAction.Stop:
                    relevant = snapshot.SteamConnection != SteamConnectionState.Unknown;
                    return snapshot.SteamConnection == SteamConnectionState.Disconnected;
                case BotAction.Start:
                    relevant = snapshot.SteamConnection != SteamConnectionState.Unknown;
                    return snapshot.SteamConnection == SteamConnectionState.Connected;
                default:
                    relevant = false;
                    return false;
            }
        }

        private async Task<BotSnapshot> ReadSnapshotAsync(string botName, CancellationToken token)
        {
            ProbeResult<Dictionary<string, BotStatus>> result = await _client.GetBotsAsync(botName, token).ConfigureAwait(false);
            if (!result.ApiSuccess || result.Value == null) return null;
            BotStatus bot;
            if (!result.Value.TryGetValue(botName, out bot))
            {
                foreach (KeyValuePair<string, BotStatus> pair in result.Value)
                {
                    if (string.Equals(pair.Key, botName, StringComparison.OrdinalIgnoreCase))
                    { bot = pair.Value; break; }
                }
            }
            if (bot == null) return null;

            return new BotSnapshot
            {
                BotName = botName,
                SteamConnection = !bot.IsConnectedAndLoggedOn.HasValue ? SteamConnectionState.Unknown :
                    bot.IsConnectedAndLoggedOn.Value ? SteamConnectionState.Connected : SteamConnectionState.Disconnected,
                Farm = GetFarmState(bot.CardsFarmer)
            };
        }

        private static FarmState GetFarmState(CardsFarmerStatus farmer)
        {
            if (farmer == null || !farmer.Paused.HasValue || !farmer.NowFarming.HasValue) return FarmState.Unknown;
            if (farmer.Paused.Value) return FarmState.Paused;
            if (farmer.NowFarming.Value || (farmer.CurrentGamesFarming != null && farmer.CurrentGamesFarming.Count > 0)) return FarmState.Farming;
            return FarmState.Idle;
        }

        private Task<T> WithBotLockAsync<T>(string botName, Func<Task<T>> action, CancellationToken token)
        { return WithBotLockCoreAsync(botName, action, token); }

        private async Task<T> WithBotLockCoreAsync<T>(string botName, Func<Task<T>> action, CancellationToken token)
        {
            ValidateBotName(botName);
            SemaphoreSlim botLock = GetBotLock(botName);
            await botLock.WaitAsync(token).ConfigureAwait(false);
            try { return await action().ConfigureAwait(false); }
            finally { botLock.Release(); }
        }

        private SemaphoreSlim GetBotLock(string botName) => _botLocks.GetOrAdd(botName, _ => new SemaphoreSlim(1, 1));

        private static void ValidateBotName(string botName)
        {
            if (string.IsNullOrWhiteSpace(botName) || botName == "*" || botName.IndexOf(',') >= 0 || botName.IndexOf(';') >= 0)
                throw new ArgumentException("A single bot name is required.", nameof(botName));
        }
    }
}
