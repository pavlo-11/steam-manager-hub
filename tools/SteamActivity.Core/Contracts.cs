using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity
{
    public enum FarmState { Unknown, Idle, Farming, Paused }
    public enum SteamConnectionState { Unknown, Disconnected, Connected }
    public enum ConfirmationStatus { Unknown, Confirmed, Timeout, Failed }
    public interface IAsfAuthentication { string GetPassword(); }
    public enum ActivityEngine { Sam, Asf }
    public enum CoordinatorState { Idle, SamActive, AsfActive, Transitioning, Conflict, Unknown }

    public sealed class BotSnapshot
    {
        public string BotName { get; set; }
        public ulong? SteamId { get; set; }
        public int? RequiredInput { get; set; }
        public bool? KeepRunning { get; set; }
        public bool? IsPlayingPossible { get; set; }
        public int? GamesToFarmCount { get; set; }
        public List<FarmingGameSnapshot> GamesToFarm { get; set; }
        public List<FarmingGameSnapshot> CurrentGamesFarming { get; set; }
        public long? EstimatedFarmSeconds { get; set; }
        public bool IsPreparingToFarm => SteamConnection == SteamConnectionState.Connected &&
            Farm == FarmState.Idle && IsPlayingPossible == true && KeepRunning != false && GamesToFarmCount > 0;
        public FarmState Farm { get; set; }
        public SteamConnectionState SteamConnection { get; set; }
    }

    public sealed class FarmingGameSnapshot
    {
        public uint AppID { get; set; }
        public string GameName { get; set; }
        public ushort? CardsRemaining { get; set; }
        public float? HoursPlayed { get; set; }
    }

    public enum BotReadStatus { Success, Timeout, Unavailable, HttpError, InvalidResponse, NotFound, Unknown }
    public sealed class BotReadResult
    {
        public BotReadStatus Status { get; set; }
        public BotSnapshot Snapshot { get; set; }
        public int? HttpStatusCode { get; set; }
        public string SafeError { get; set; }
    }
    public interface IAsfBotStateReader
    {
        Task<BotReadResult> GetBotSnapshotAsync(string botName, CancellationToken token);
    }

    public sealed class BotCommandResult
    {
        public ConfirmationStatus Confirmation { get; set; }
        public BotSnapshot StateAfterCommand { get; set; }
        public string SafeError { get; set; }
    }

    // Whitelisted status only. This intentionally carries no account key,
    // bot name, credentials, authentication code, HTTP headers, or payloads.
    public sealed class BotControlDiagnosticEvent
    {
        public string Stage { get; set; }
        public string Action { get; set; }
        public BotReadStatus? ReadStatus { get; set; }
        public int? HttpStatusCode { get; set; }
        public ConfirmationStatus? Confirmation { get; set; }
        public SteamConnectionState? SteamConnection { get; set; }
        public FarmState? Farm { get; set; }
        public bool? KeepRunning { get; set; }
        public int? RequiredInput { get; set; }
        public long? ElapsedMilliseconds { get; set; }
    }

    public interface IAsfBotControl
    {
        Task<BotSnapshot> GetSnapshotAsync(string botName, CancellationToken token);
        Task<BotCommandResult> PauseAsync(string botName, CancellationToken token);
        Task<BotCommandResult> ResumeAsync(string botName, CancellationToken token);
        Task<BotCommandResult> StartAsync(string botName, CancellationToken token);
        Task<BotCommandResult> StopAsync(string botName, CancellationToken token);
    }

    public interface ISteamSessionReservationProvider
    {
        Task<ISteamSessionReservation> AcquireAsync(string accountKey, CancellationToken token);
    }

    public interface ISteamSessionReservation : IDisposable
    {
        bool WasAbandoned { get; }
    }

    public interface ITransitionJournal
    {
        Task<TransitionRecord> ReadAsync(string accountKey, CancellationToken token);
        Task WriteAsync(TransitionRecord record, CancellationToken token);
        Task DeleteAsync(string accountKey, CancellationToken token);
    }

    public sealed class TransitionRecord
    {
        public int Version { get; set; } = 1;
        public string AccountKey { get; set; }
        public string BotName { get; set; }
        public bool OriginalConnected { get; set; }
        public bool OriginalPaused { get; set; }
        public ActivityEngine Target { get; set; }
        public string Stage { get; set; }
        public DateTime StartedUtc { get; set; }
        public ConfirmationStatus LastConfirmation { get; set; }
        public string RecoveryState { get; set; }
    }

    public sealed class SteamAccountBinding
    {
        public string AccountKey { get; internal set; }
        public string BotName { get; internal set; }
    }
}
