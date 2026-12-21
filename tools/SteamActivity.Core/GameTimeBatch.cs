using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity
{
    public enum GameTimeStatus
    {
        Pending, Preparing, Starting, Running, Stopping, Completed, Cancelled, Failed, TimedOut
    }

    public enum GameTimeEndReason
    {
        None, DurationReached, EstimatedTargetReached, UserStopped, CoordinatorStopped,
        SteamDisconnected, AccountChanged, WorkerFailed, Closing, SwitchDeclined, PreparationFailed
    }

    public sealed class GameTimeBatchRequest
    {
        public string RequestId { get; set; }
        public long Sequence { get; set; }
        public string Account { get; set; }
        public List<GameTimeGameRequest> Games { get; } = new List<GameTimeGameRequest>();

        public IEnumerable<GameTimeGameRequest> UniqueGames()
        {
            var seen = new HashSet<uint>();
            foreach (var game in Games)
                if (seen.Add(game.AppId)) yield return game;
        }
    }

    public sealed class GameTimeGameRequest
    {
        public uint AppId { get; set; }
        public string Mode { get; set; }
        public string DurationSeconds { get; set; }
        public string TargetHours { get; set; }

        public bool TryGetLimits(out int? duration, out decimal? target)
        {
            duration = null;
            target = null;
            switch (Mode)
            {
                case "duration":
                    if (!string.IsNullOrEmpty(TargetHours) ||
                        !int.TryParse(DurationSeconds, NumberStyles.None, CultureInfo.InvariantCulture, out int seconds) ||
                        seconds < 60 || seconds > 30 * 24 * 60 * 60) return false;
                    duration = seconds;
                    return true;
                case "target":
                    if (!string.IsNullOrEmpty(DurationSeconds) ||
                        !decimal.TryParse(TargetHours, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal hours) ||
                        hours <= 0 || hours > 100000) return false;
                    target = hours;
                    return true;
                case "unlimited":
                    return string.IsNullOrEmpty(DurationSeconds) && string.IsNullOrEmpty(TargetHours);
                default:
                    return false;
            }
        }
    }

    public sealed class GameTimeBatchResult
    {
        public string RequestId { get; set; }
        public string Account { get; set; }
        public GameTimeGameResult[] Games { get; set; }
    }

    public sealed class GameTimeGameResult
    {
        public uint AppId { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public string Detail { get; set; }
    }

    public sealed class GameTimeWorkerQueue
    {
        private readonly SemaphoreSlim _slots = new SemaphoreSlim(2, 2);

        public async Task RunAsync(Func<Action, Task> run, CancellationToken token)
        {
            await _slots.WaitAsync(token);
            int held = 1;
            void Release()
            {
                if (Interlocked.Exchange(ref held, 0) != 0) _slots.Release();
            }

            try
            {
                token.ThrowIfCancellationRequested();
                await run(Release);
            }
            finally { Release(); }
        }
    }
}
