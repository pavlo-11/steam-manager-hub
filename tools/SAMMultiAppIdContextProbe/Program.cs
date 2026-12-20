using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using SAM.API;

namespace SAMMultiAppIdContextProbe
{
    internal static class Program
    {
        private const int MinGames = 2;
        private const int MaxGames = 5;
        private const int DefaultMinutes = 15;
        private const int MaxMinutes = 1440;
        private static volatile bool _stopRequested;
        private static string _runDirectory;

        private static int Main(string[] args)
        {
            if (args.Length > 0 && string.Equals(args[0], "--worker", StringComparison.OrdinalIgnoreCase))
                return RunWorker(args);

            return RunController(args);
        }

        private static int RunController(string[] args)
        {
            int minutes;
            List<uint> appIds;
            if (!ReadControllerArguments(args, out minutes, out appIds)) return 2;

            string runId = Guid.NewGuid().ToString("N");
            _runDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SAM-MultiAppIdProbe", "runs", runId);
            Directory.CreateDirectory(_runDirectory);
            WriteLog("controller-start", "pid=" + CurrentPid() + " appIds=" + string.Join(",", appIds) + " maxMinutes=" + minutes);

            if (!IsSteamRunning())
            {
                Console.Error.WriteLine("Клиент Steam не запущен. Войдите в Steam и повторите.");
                WriteLog("controller-failed", "steam-not-running");
                return 3;
            }

            var workers = new List<Worker>();
            Console.CancelKeyPress += OnCancelKeyPress;
            try
            {
                string exe = Process.GetCurrentProcess().MainModule.FileName;
                foreach (uint appId in appIds)
                {
                    var start = new ProcessStartInfo(exe,
                        "--worker " + appId.ToString(CultureInfo.InvariantCulture) + " " +
                        minutes.ToString(CultureInfo.InvariantCulture) + " " + runId)
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                    };
                    Process process = Process.Start(start);
                    if (process == null) throw new InvalidOperationException("Не удалось создать дочерний процесс для AppID " + appId);
                    workers.Add(new Worker(appId, process));
                    WriteLog("worker-launched", "appId=" + appId + " pid=" + process.Id);
                }

                Console.WriteLine("Запущена проверка " + workers.Count + " AppID-контекстов. Дочерние процессы используют текущую авторизацию клиента Steam.");
                Console.WriteLine("Журнал: " + _runDirectory);
                Console.WriteLine("Ожидаю проверки AppID и владения для каждой игры...");

                while (workers.Any(w => !w.Ready && !w.Failed) && !_stopRequested)
                {
                    foreach (Worker worker in workers) RefreshWorker(worker);
                    Thread.Sleep(250);
                }

                foreach (Worker worker in workers) RefreshWorker(worker);
                int readyCount = workers.Count(w => w.Ready);
                int failedCount = workers.Count - readyCount;
                Console.WriteLine("Проверки завершены: готово " + readyCount + ", ошибок " + failedCount + ".");
                foreach (Worker worker in workers)
                    Console.WriteLine("AppID " + worker.AppId + ": " + (worker.Ready ? "контекст удерживается" : worker.Failure ?? "процесс завершился до готовности"));

                if (readyCount == 0)
                {
                    Console.Error.WriteLine("Нет готовых контекстов. Подробности находятся в указанном журнале.");
                    return 4;
                }

                Console.WriteLine("Сравните подтверждённое Steam время каждой игры до и после теста. Локальный таймер не доказывает начисление.");
                Console.WriteLine("Нажмите Q или Enter, чтобы штатно остановить все контексты. Автоостановка: " + minutes + " мин.");
                Stopwatch timer = Stopwatch.StartNew();
                while (!_stopRequested && timer.Elapsed < TimeSpan.FromMinutes(minutes) && workers.Any(IsAlive))
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.Q || key == ConsoleKey.Enter) _stopRequested = true;
                    }
                    foreach (Worker worker in workers) RefreshWorker(worker);
                    TimeSpan remain = TimeSpan.FromMinutes(minutes) - timer.Elapsed;
                    Console.Write("\rГотовых контекстов: {0}/{1} · прошло {2:hh\\:mm\\:ss} · автостоп {3:hh\\:mm\\:ss}   ",
                        workers.Count(w => w.Ready && IsAlive(w)), workers.Count, timer.Elapsed, remain);
                    Thread.Sleep(250);
                }
                Console.WriteLine();
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Ошибка управляющего пробника: " + ex.GetType().Name + ". Подробности записаны без секретов.");
                WriteLog("controller-error", "type=" + ex.GetType().FullName + " hresult=0x" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture));
                return 10;
            }
            finally
            {
                Console.CancelKeyPress -= OnCancelKeyPress;
                foreach (Worker worker in workers)
                {
                    try { File.WriteAllText(StopPath(worker.AppId), "stop"); }
                    catch (Exception ex) { WriteLog("stop-signal-failed", "appId=" + worker.AppId + " type=" + ex.GetType().Name); }
                }

                foreach (Worker worker in workers)
                {
                    try
                    {
                        if (!worker.Process.WaitForExit(15000))
                        {
                            WriteLog("worker-grace-period-expired", "appId=" + worker.AppId + " pid=" + worker.Process.Id);
                            worker.Process.Kill();
                            worker.Process.WaitForExit(5000);
                        }
                        WriteLog("worker-exited", "appId=" + worker.AppId + " pid=" + SafePid(worker.Process) + " exitCode=" + SafeExitCode(worker.Process));
                    }
                    catch (Exception ex) { WriteLog("worker-cleanup-error", "appId=" + worker.AppId + " type=" + ex.GetType().Name); }
                    finally { worker.Process.Dispose(); }
                }
                WriteLog("controller-end", "stopRequested=" + _stopRequested.ToString().ToLowerInvariant());
            }
        }

        private static int RunWorker(string[] args)
        {
            uint appId;
            int minutes;
            Guid runId;
            if (args.Length != 4 || !uint.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out appId) || appId == 0 ||
                !int.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out minutes) || minutes < 1 || minutes > MaxMinutes ||
                !Guid.TryParseExact(args[3], "N", out runId)) return 2;

            string runDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SAM-MultiAppIdProbe", "runs", runId.ToString("N"));
            string logPath = Path.Combine(runDirectory, "app-" + appId.ToString(CultureInfo.InvariantCulture) + ".log");
            string priorAppId = Environment.GetEnvironmentVariable("SteamAppId", EnvironmentVariableTarget.Process);
            string priorGameId = Environment.GetEnvironmentVariable("SteamGameId", EnvironmentVariableTarget.Process);
            Client client = null;
            bool disposed = false;
            string result = "initialization-failed";
            Stopwatch hold = new Stopwatch();
            try
            {
                Log(logPath, "worker-start", "pid=" + CurrentPid() + " appId=" + appId);
                Environment.SetEnvironmentVariable("SteamAppId", appId.ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", appId.ToString(CultureInfo.InvariantCulture), EnvironmentVariableTarget.Process);
                Log(logPath, "sam-api-initialize-start", "appId=" + appId);
                client = new Client();
                client.Initialize(appId);
                Log(logPath, "sam-api-initialize-ok", "appId=" + appId);

                ulong steamId = client.SteamUser == null ? 0 : client.SteamUser.GetSteamId();
                if (steamId == 0) { result = "steam-account-not-connected"; throw new ProbeFailure("SAM.API не видит авторизованный аккаунт Steam."); }
                uint actualAppId = client.SteamUtils == null ? 0 : client.SteamUtils.GetAppId();
                Log(logPath, "appid-check", "requested=" + appId + " actual=" + actualAppId + " match=" + (actualAppId == appId).ToString().ToLowerInvariant());
                if (actualAppId != appId) { result = "appid-mismatch"; throw new ProbeFailure("Steam не подтвердил запрошенный AppID."); }

                bool owned = client.SteamApps008 != null && client.SteamApps008.IsSubscribedApp(appId);
                Log(logPath, "ownership-check", "owned=" + owned.ToString().ToLowerInvariant());
                if (!owned) { result = "app-not-owned"; throw new ProbeFailure("Текущий аккаунт не подтвердил доступность игры."); }

                hold.Start();
                File.WriteAllText(Path.Combine(runDirectory, "app-" + appId + ".ready"), "ready");
                Log(logPath, "context-hold-start", "appId=" + appId);
                while (hold.Elapsed < TimeSpan.FromMinutes(minutes) && !File.Exists(Path.Combine(runDirectory, "app-" + appId + ".stop")))
                    Thread.Sleep(250);
                result = hold.Elapsed >= TimeSpan.FromMinutes(minutes) ? "maximum-duration-reached" : "controller-stop-requested";
                Log(logPath, "context-hold-end", "reason=" + result + " elapsedSeconds=" + ((long)hold.Elapsed.TotalSeconds).ToString(CultureInfo.InvariantCulture));
                return 0;
            }
            catch (ProbeFailure ex)
            {
                Log(logPath, "worker-failed", "reason=" + result);
                File.WriteAllText(Path.Combine(runDirectory, "app-" + appId + ".failed"), result + ": " + ex.Message);
                return 4;
            }
            catch (Exception ex)
            {
                result = "exception-" + ex.GetType().Name;
                Log(logPath, "worker-error", "type=" + ex.GetType().FullName + " hresult=0x" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture));
                try { File.WriteAllText(Path.Combine(runDirectory, "app-" + appId + ".failed"), result); } catch { }
                return 10;
            }
            finally
            {
                hold.Stop();
                if (client != null)
                {
                    try { client.Dispose(); disposed = true; Log(logPath, "sam-api-dispose-ok", "appId=" + appId); }
                    catch (Exception ex) { Log(logPath, "sam-api-dispose-failed", "type=" + ex.GetType().FullName + " hresult=0x" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture)); }
                }
                Environment.SetEnvironmentVariable("SteamAppId", priorAppId, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", priorGameId, EnvironmentVariableTarget.Process);
                Log(logPath, "worker-end", "reason=" + result + " releaseConfirmed=" + disposed.ToString().ToLowerInvariant());
            }
        }

        private static bool ReadControllerArguments(string[] args, out int minutes, out List<uint> appIds)
        {
            minutes = DefaultMinutes;
            appIds = new List<uint>();
            if (args.Length == 0)
            {
                Console.Write("AppID игр через пробел (2–5 игр): ");
                string line = Console.ReadLine() ?? string.Empty;
                args = line.Split(new[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            }
            else if (args.Length > 0 && args[0].StartsWith("--minutes=", StringComparison.OrdinalIgnoreCase))
            {
                string value = args[0].Substring("--minutes=".Length);
                if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out minutes) || minutes < 1 || minutes > MaxMinutes)
                { Console.Error.WriteLine("Длительность должна быть от 1 до 1440 минут."); return false; }
                args = args.Skip(1).ToArray();
            }

            foreach (string value in args)
            {
                uint id;
                if (value.StartsWith("--minutes=", StringComparison.OrdinalIgnoreCase))
                {
                    if (!int.TryParse(value.Substring("--minutes=".Length), NumberStyles.None, CultureInfo.InvariantCulture, out minutes) || minutes < 1 || minutes > MaxMinutes)
                    { Console.Error.WriteLine("Длительность должна быть от 1 до 1440 минут."); return false; }
                    continue;
                }
                if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out id) || id == 0)
                { Console.Error.WriteLine("Некорректный AppID: " + value); return false; }
                appIds.Add(id);
            }
            if (appIds.Count < MinGames || appIds.Count > MaxGames || appIds.Distinct().Count() != appIds.Count)
            {
                Console.Error.WriteLine("Укажите от 2 до 5 уникальных AppID. Пример: SAMMultiAppIdContextProbe.exe 440 570 730 --minutes=15");
                return false;
            }
            return true;
        }

        private static void RefreshWorker(Worker worker)
        {
            if (worker.Ready || worker.Failed) return;
            string ready = Path.Combine(_runDirectory, "app-" + worker.AppId + ".ready");
            string failed = Path.Combine(_runDirectory, "app-" + worker.AppId + ".failed");
            if (File.Exists(ready)) worker.Ready = true;
            else if (File.Exists(failed)) { worker.Failed = true; worker.Failure = File.ReadAllText(failed); }
            else if (worker.Process.HasExited) { worker.Failed = true; worker.Failure = "процесс завершился, код " + SafeExitCode(worker.Process); }
        }

        private static bool IsAlive(Worker worker) { try { return !worker.Process.HasExited; } catch { return false; } }
        private static bool IsSteamRunning()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName("steam");
                bool running = processes.Length > 0;
                foreach (Process process in processes) process.Dispose();
                return running;
            }
            catch { return false; }
        }
        private static void OnCancelKeyPress(object sender, ConsoleCancelEventArgs e) { e.Cancel = true; _stopRequested = true; }
        private static string StopPath(uint appId) { return Path.Combine(_runDirectory, "app-" + appId + ".stop"); }
        private static string CurrentPid() { return Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture); }
        private static string SafePid(Process p) { try { return p.Id.ToString(CultureInfo.InvariantCulture); } catch { return "unavailable"; } }
        private static string SafeExitCode(Process p) { try { return p.HasExited ? p.ExitCode.ToString(CultureInfo.InvariantCulture) : "running"; } catch { return "unavailable"; } }
        private static void WriteLog(string stage, string detail) { Log(Path.Combine(_runDirectory, "controller.log"), stage, detail); }
        private static void Log(string path, string stage, string detail)
        {
            try { File.AppendAllText(path, DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture) + " " + stage + " " + detail + Environment.NewLine); } catch { }
        }

        private sealed class Worker
        {
            public Worker(uint appId, Process process) { AppId = appId; Process = process; }
            public uint AppId { get; private set; }
            public Process Process { get; private set; }
            public bool Ready { get; set; }
            public bool Failed { get; set; }
            public string Failure { get; set; }
        }

        private sealed class ProbeFailure : Exception { public ProbeFailure(string message) : base(message) { } }
    }
}
