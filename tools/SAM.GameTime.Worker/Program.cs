using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using SAM.API;
using Sam.SteamActivity;

namespace Sam.GameTime.Worker
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length != 6 ||
                !uint.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out uint appId) ||
                !ulong.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out ulong account) ||
                !int.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out int duration) ||
                !int.TryParse(args[3], NumberStyles.None, CultureInfo.InvariantCulture, out int parent) ||
                !long.TryParse(args[4], NumberStyles.None, CultureInfo.InvariantCulture, out long started))
                return 5;
            return Run(appId, account, duration, parent, started, args[5]);
        }

        private static bool IsSteamClientRunning()
        {
            bool running = false;
            foreach (var process in Process.GetProcessesByName("steam"))
            using (process)
            {
                try { running |= !process.HasExited; }
                catch (InvalidOperationException) { }
            }
            return running;
        }

        private static int Run(uint appId, ulong account, int durationSeconds, int parentPid, long parentTicks, string readyId)
        {
            string priorApp = Environment.GetEnvironmentVariable("SteamAppId", EnvironmentVariableTarget.Process);
            string priorGame = Environment.GetEnvironmentVariable("SteamGameId", EnvironmentVariableTarget.Process);
            Client client = null;
            EventWaitHandle processExit = null;
            EventWaitHandle timeMarker = null;
            GameTimeControlChannel control = null;
            SteamProcessIdentity identity = null;
            var journal = new SteamProcessJournal(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SamModernScheduler"));
            string reason = "initialization-failed";
            bool ready = false;
            int exitCode = 0;
            try
            {
                if (appId == 0 || account == 0 || durationSeconds < 0 || parentPid <= 0 ||
                    parentTicks <= 0 ||
                    string.IsNullOrWhiteSpace(readyId) || !Guid.TryParseExact(readyId, "N", out _))
                    throw new InvalidOperationException("Некорректные параметры процесса игрового времени.");
                if (!IsParentProcessAlive(parentPid, parentTicks)) return 14;
                using (EventWaitHandle.OpenExisting("Local\\SamGameTimeReady_" + readyId)) { }
                control = GameTimeControlChannel.Open(readyId);
                bool targetLimit = false;
                if (!control.Consume(ref durationSeconds, ref targetLimit)) return 5;
                WriteGameTimeWorkerLog(appId, "worker-start account-bound=true");
                if (!IsSteamClientRunning())
                {
                    reason = "steam-session-lost";
                    throw new InvalidOperationException("Клиент Steam не запущен.");
                }
                Environment.SetEnvironmentVariable("SteamAppId", appId.ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", appId.ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Process);
                client = new Client();
                WriteGameTimeWorkerLog(appId, "sam-api-initialize-start");
                client.Initialize(appId);
                WriteGameTimeWorkerLog(appId, "sam-api-initialize-complete");
                ulong workerAccount = client.SteamUser?.GetSteamId() ?? 0;
                if (workerAccount != account)
                {
                    reason = workerAccount == 0 ? "steam-session-lost" : "account-changed";
                    throw new InvalidOperationException("Не удалось подтвердить текущий аккаунт Steam.");
                }
                if (client.SteamUtils == null || client.SteamUtils.GetAppId() != appId)
                    throw new InvalidOperationException("Steam не подтвердил запрошенный AppID.");
                if (client.SteamApps008 == null || !client.SteamApps008.IsSubscribedApp(appId))
                    throw new InvalidOperationException("Текущий аккаунт Steam не подтвердил владение игрой.");

                using (var self = Process.GetCurrentProcess())
                {
                    processExit = Sam.SteamActivity.SteamActivitySwitchSignal.TrackGameProcess(
                        account.ToString(CultureInfo.InvariantCulture), self.Id, self.StartTime.ToUniversalTime().Ticks);
                    timeMarker = Sam.SteamActivity.SteamActivitySwitchSignal.TrackGameTimeProcess(
                        account.ToString(CultureInfo.InvariantCulture), self.Id, self.StartTime.ToUniversalTime().Ticks);
                    identity = new SteamProcessIdentity { Account = account, Pid = self.Id,
                        StartedTicks = self.StartTime.ToUniversalTime().Ticks, Kind = SteamActivityKind.GameTime };
                    try { journal.Record(identity); }
                    catch (Exception ex) { WriteGameTimeWorkerLog(appId, "journal-record-error type=" + ex.GetType().Name); }
                }
                using (var readyEvent = EventWaitHandle.OpenExisting("Local\\SamGameTimeReady_" + readyId))
                    readyEvent.Set();
                ready = true;
                reason = "user-stop";
                WriteGameTimeWorkerLog(appId, "context-ready ownership-confirmed=true");

                var clock = new GameTimeClock();
                TimeSpan nextCheck = TimeSpan.Zero;
                var previousAwake = TimeSpan.Zero;
                var previousWall = DateTime.UtcNow;
                while (true)
                {
                    if (processExit.WaitOne(0)) { reason = "coordinator-stop"; break; }
                    control.Consume(ref durationSeconds, ref targetLimit);
                    var elapsed = clock.Elapsed;
                    var now = DateTime.UtcNow;
                    // A wall-clock jump also requests revalidation without changing the duration.
                    bool afterResume = Math.Abs(((now - previousWall) - (elapsed - previousAwake)).TotalSeconds) >= 2;
                    previousWall = now;
                    previousAwake = elapsed;
                    if (afterResume || elapsed >= nextCheck)
                    {
                        nextCheck = elapsed + TimeSpan.FromSeconds(5);
                        if (!IsParentProcessAlive(parentPid, parentTicks))
                        { reason = "parent-process-ended"; break; }
                        if (!IsSteamClientRunning() || client.SteamUser == null)
                        { reason = "steam-session-lost"; break; }
                        workerAccount = client.SteamUser.GetSteamId();
                        if (workerAccount != account)
                        { reason = workerAccount == 0 ? "steam-session-lost" : "account-changed"; break; }
                        if (afterResume)
                        {
                            if (client.SteamUtils.GetAppId() != appId || !client.SteamApps008.IsSubscribedApp(appId))
                            { reason = "steam-session-lost"; break; }
                            WriteGameTimeWorkerLog(appId, "resume-context-verified");
                        }
                    }
                    if (durationSeconds > 0 && elapsed.TotalSeconds >= durationSeconds) break;
                    processExit.WaitOne(500);
                }
                if (reason == "user-stop") reason = targetLimit ? "estimated-target-reached" : "duration-reached";
                WriteGameTimeWorkerLog(appId, "context-stop reason=" + reason);
                switch (reason)
                {
                    case "duration-reached": exitCode = 10; break;
                    case "estimated-target-reached": exitCode = 15; break;
                    case "coordinator-stop": exitCode = 11; break;
                    case "steam-session-lost": exitCode = 12; break;
                    case "account-changed": exitCode = 13; break;
                    default: exitCode = 14; break;
                }
            }
            catch (Exception ex)
            {
                WriteGameTimeWorkerLog(appId, "worker-error type=" + ex.GetType().Name + " hresult=0x" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture));
                exitCode = reason == "account-changed" ? 13 : reason == "steam-session-lost" ? 12 : ready ? 7 : 5;
            }
            finally
            {
                try { processExit?.Dispose(); } catch { }
                try { timeMarker?.Dispose(); } catch { }
                control?.Dispose();
                if (client != null)
                {
                    try { client.Dispose(); WriteGameTimeWorkerLog(appId, "sam-api-release-confirmed=true reason=" + reason); }
                    catch (Exception ex) { exitCode = 8; WriteGameTimeWorkerLog(appId, "sam-api-release-failed type=" + ex.GetType().Name); }
                }
                Environment.SetEnvironmentVariable("SteamAppId", priorApp, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", priorGame, EnvironmentVariableTarget.Process);
                if (identity != null)
                {
                    try { journal.Remove(identity); }
                    catch (Exception ex) { WriteGameTimeWorkerLog(appId, "journal-cleanup-error type=" + ex.GetType().Name); }
                }
            }
            return exitCode;
        }

        private static void WriteGameTimeWorkerLog(uint appId, string message)
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SamModernScheduler", "diagnostics", "game-time.log");
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using (var process = Process.GetCurrentProcess())
                using (var mutex = new Mutex(false, @"Local\SamGameTimeWorkerDiagnostic"))
                {
                    bool entered;
                    try { entered = mutex.WaitOne(100); }
                    catch (AbandonedMutexException) { entered = true; }
                    if (!entered) return;
                    try
                    {
                        if (File.Exists(path) && new FileInfo(path).Length >= 512 * 1024)
                        {
                            var previous = path + ".previous";
                            if (File.Exists(previous)) File.Replace(path, previous, null);
                            else File.Move(path, previous);
                        }
                        File.AppendAllText(path, DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture) +
                            " pid=" + process.Id.ToString(CultureInfo.InvariantCulture) + " appid=" +
                            appId.ToString(CultureInfo.InvariantCulture) + " " + message + Environment.NewLine, new UTF8Encoding(false));
                    }
                    finally { mutex.ReleaseMutex(); }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Game time log: " + ex.GetType().Name); }
        }

        private static bool IsParentProcessAlive(int pid, long startedUtcTicks)
        {
            try
            {
                using (var parent = Process.GetProcessById(pid))
                    return !parent.HasExited && parent.StartTime.ToUniversalTime().Ticks == startedUtcTicks;
            }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
            catch (System.ComponentModel.Win32Exception) { return false; }
        }

    }
}
