using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity
{
    /// <summary>Cross-process, per-bot request to finish the current SAM operation before farming.</summary>
    public sealed class SteamActivitySwitchSignal : IDisposable
    {
        private static readonly ConcurrentDictionary<string, EventWaitHandle> FarmModeHandles =
            new ConcurrentDictionary<string, EventWaitHandle>(StringComparer.OrdinalIgnoreCase);
        private readonly string botName;
        private readonly EventWaitHandle request;

        private SteamActivitySwitchSignal(string botName, EventWaitHandle request)
        {
            this.botName = botName;
            this.request = request;
        }

        public static SteamActivitySwitchSignal BeginSam(string botName)
        {
            bool created;
            string name = Name(botName);
            var handle = new EventWaitHandle(false, EventResetMode.ManualReset, name, out created);
            if (!created) handle.Reset();
            return new SteamActivitySwitchSignal(botName, handle);
        }

        // Opening the marker only observes an active SAM operation.
        internal static IDisposable BeginFarmSwitch(string botName)
        {
            var handle = new EventWaitHandle(false, EventResetMode.ManualReset, Name(botName) + "_Farm", out bool created);
            if (created) return handle;
            handle.Dispose();
            return null;
        }

        // Steam can keep an AppID assigned to a process after the client pipe is disposed.
        // This is a process lifetime witness and close request, never another ownership lock.
        public static EventWaitHandle TrackGameProcess(string account, int pid, long startedUtcTicks) =>
            new EventWaitHandle(false, EventResetMode.ManualReset, GameProcessName(account, pid, startedUtcTicks));

        // A typed marker lets SAM distinguish its time-context worker from achievement windows
        // without introducing another ownership lock. The ordinary game marker still handles exit.
        public static EventWaitHandle TrackGameTimeProcess(string account, int pid, long startedUtcTicks) =>
            new EventWaitHandle(false, EventResetMode.ManualReset, GameTimeProcessName(account, pid, startedUtcTicks));

        public static bool HasGameTimeProcess(string account, int pid, long startedUtcTicks)
        {
            if (!EventWaitHandle.TryOpenExisting(GameTimeProcessName(account, pid, startedUtcTicks), out var handle)) return false;
            using (handle) return true;
        }

        public static bool HasGameProcess(string account, int pid, long startedUtcTicks)
        {
            if (!EventWaitHandle.TryOpenExisting(GameProcessName(account, pid, startedUtcTicks), out var handle)) return false;
            using (handle) return true;
        }

        public static bool RequestGameProcessExit(string account, int pid, long startedUtcTicks)
        {
            if (!EventWaitHandle.TryOpenExisting(GameProcessName(account, pid, startedUtcTicks), out var handle)) return false;
            using (handle) return handle.Set();
        }

        private static string GameProcessName(string account, int pid, long startedUtcTicks) =>
            Name(account) + "_Game_" + pid.ToString(System.Globalization.CultureInfo.InvariantCulture) + "_" +
            startedUtcTicks.ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static string GameTimeProcessName(string account, int pid, long startedUtcTicks) =>
            GameProcessName(account, pid, startedUtcTicks) + "_Time";

        public static bool HasPendingFarmSwitch(string botName)
        {
            if (!EventWaitHandle.TryOpenExisting(Name(botName) + "_Farm", out var handle)) return false;
            using (handle) return true;
        }

        public static bool HasActiveSam(string botName)
        {
            if (!EventWaitHandle.TryOpenExisting(Name(botName), out var handle)) return false;
            using (handle) return true;
        }

        public static bool Request(string botName)
        {
            try
            {
                using (var handle = EventWaitHandle.OpenExisting(Name(botName)))
                {
                    handle.Set();
                    return true;
                }
            }
            catch (WaitHandleCannotBeOpenedException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        public static void SetFarmModeSelected(string botName)
        {
            string name = ModeName(botName);
            bool created;
            var handle = new EventWaitHandle(false, EventResetMode.ManualReset, name, out created);
            handle.Set();
            if (!FarmModeHandles.TryAdd(name, handle)) handle.Dispose();
        }

        public static void ClearFarmModeSelected(string botName)
        {
            string name = ModeName(botName);
            try { using (var handle = EventWaitHandle.OpenExisting(name)) handle.Reset(); }
            catch (WaitHandleCannotBeOpenedException) { }
            catch (UnauthorizedAccessException) { }
            if (FarmModeHandles.TryRemove(name, out EventWaitHandle retained)) retained.Dispose();
        }

        public static bool IsFarmModeSelected(string botName)
        {
            try
            {
                using (var handle = EventWaitHandle.OpenExisting(ModeName(botName))) return handle.WaitOne(0);
            }
            catch (WaitHandleCannotBeOpenedException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        public static async Task<bool> RequestAndWaitAsync(string botName, TimeSpan timeout, CancellationToken token)
        {
            using (var guard = await RequestAndAcquireAsync(botName, timeout, token).ConfigureAwait(false))
                return guard != null;
        }

        public static async Task<IDisposable> RequestAndAcquireAsync(string botName, TimeSpan timeout, CancellationToken token)
        {
            Request(botName);
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                token.ThrowIfCancellationRequested();
                IDisposable guard = AsfBotControl.BeginBot(botName);
                if (guard != null) return guard;
                await Task.Delay(200, token).ConfigureAwait(false);
            }
            return null;
        }

        internal bool IsRequested => request.WaitOne(0);

        private static string Name(string botName)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
                return @"Local\SamModeSwitch_" + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(botName.ToUpperInvariant())));
        }

        private static string ModeName(string botName)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
                return @"Local\SamFarmMode_" + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(botName.ToUpperInvariant())));
        }

        public void Dispose() => request.Dispose();
    }
}
