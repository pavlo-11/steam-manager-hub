using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Sam.SteamActivity;

namespace SamModernScheduler1111
{
    internal sealed class AsfIntegration : IDisposable
    {
        internal sealed class LaunchProgress
        {
            public string Status { get; set; }
            public string Stage { get; set; }
            public long StartedAt { get; set; }
            public long StageStartedAt { get; set; }
            public bool IsPending { get; set; }
            public bool IpcReady { get; set; }
            public bool IsFirstRun { get; set; }
        }

        private readonly string root;
        private readonly Func<Settings, AsfIpcReadClient> createClient;
        private readonly Func<HttpMessageHandler> createStopHandler;
        private readonly Action<string, Exception> logError;
        private string SettingsPath => Path.Combine(root, "asf-settings.json");
        private string GuardPath => Path.Combine(root, "asf-settings.lock");
        private AsfIpcReadClient client;
        private readonly object processSync = new object();
        private Process ownedAsfProcess;
        private string ownedAsfHome;
        private DateTimeOffset ownedAsfStarted;
        private int ownedAsfPid;
        private bool ownedAsfExitRequested;
        private string lastAsfExit;
        private Task launchTask;
        private string launchStatus;
        private string launchScope;
        private DateTimeOffset launchRequestedAt;
        private readonly SemaphoreSlim processCommand = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim backgroundProbe = new SemaphoreSlim(1, 1);
        private LaunchReport launchReport;
        private DateTimeOffset authAttempt;
        private bool startUnresolved;

        private sealed class LaunchReport
        {
            public int Pid { get; set; }
            public DateTimeOffset Started { get; set; }
            public string Executable { get; set; }
            public string WorkingDirectory { get; set; }
            public string Arguments { get; set; }
            public bool DatabaseExistedAtStart { get; set; }
            public long? DatabaseBytes { get; set; }
            public Dictionary<string, DateTimeOffset> Stages { get; set; } = new Dictionary<string, DateTimeOffset>();
            public DateTimeOffset? Exited { get; set; }
            public int? ExitCode { get; set; }
            public string ExitReason { get; set; }
            public string LoginError { get; set; }
        }
        private SteamActivityCoordinator coordinator;
        private Settings activeConfiguration;
        private readonly SemaphoreSlim operationGate = new SemaphoreSlim(1, 1);
        private bool disposed;
        private static readonly object recoveredIpcPasswordSync = new object();
        private static string recoveredIpcPasswordConfigPath;
        private static DateTime recoveredIpcPasswordConfigWriteTime;
        private static string recoveredProtectedIpcPassword;
        internal static string BundledExecutablePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ASF", "ArchiSteamFarm.exe");

        internal static string ResolveExecutablePath(string path) =>
            string.IsNullOrWhiteSpace(path) ? BundledExecutablePath : path.Trim();

        internal sealed class Settings : IAsfAuthentication
        {
            public bool Enabled { get; set; }
            public string Address { get; set; } = "http://localhost:1242/";
            public string ExecutablePath { get; set; } = BundledExecutablePath;
            public bool LeaveRunningOnSamClose { get; set; }
            public string ProtectedPassword { get; set; }
            public Dictionary<string, string> Bindings { get; set; } = new Dictionary<string, string>();

            public string GetPassword()
            {
                if (string.IsNullOrEmpty(ProtectedPassword)) return null;
                byte[] clear = ProtectedData.Unprotect(Convert.FromBase64String(ProtectedPassword), null, DataProtectionScope.CurrentUser);
                try { return Encoding.UTF8.GetString(clear); }
                finally { Array.Clear(clear, 0, clear.Length); }
            }

            internal void SetPassword(string value)
            {
                byte[] clear = Encoding.UTF8.GetBytes(value);
                try { ProtectedPassword = Convert.ToBase64String(ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser)); }
                finally { Array.Clear(clear, 0, clear.Length); }
            }

            internal AccountBindingRegistry Registry()
            {
                var registry = new AccountBindingRegistry();
                foreach (var binding in Bindings)
                {
                    ulong id;
                    if (!ulong.TryParse(binding.Key, NumberStyles.None, CultureInfo.InvariantCulture, out id) ||
                        id == 0 || id.ToString(CultureInfo.InvariantCulture) != binding.Key)
                        throw new InvalidDataException("Invalid Steam account key.");
                    registry.Add(binding.Key, binding.Value);
                }
                return registry;
            }
        }

        internal AsfIntegration(string root, Func<Settings, AsfIpcReadClient> createClient = null,
            Func<HttpMessageHandler> createStopHandler = null, Action<string, Exception> logError = null)
        {
            this.root = root;
            this.createClient = createClient ?? NewClient;
            this.createStopHandler = createStopHandler;
            this.logError = logError;
        }

        internal string GetAsfProcessStatus()
        {
            lock (processSync)
            {
                try
                {
                    if (ownedAsfProcess != null && !ownedAsfProcess.HasExited) return "ASF запущен из SAM";
                    if (ownedAsfProcess != null)
                    {
                        CaptureAsfExit(ownedAsfProcess);
                    }
                    if (lastAsfExit != null) return lastAsfExit;
                    return AnyAsfProcessRunning() ? "ASF уже запущен" : "ASF не запущен";
                }
                catch { return "Состояние процесса ASF неизвестно"; }
            }
        }

        internal static (string Executable, string Home) ResolveLaunchPaths(string configuredPath)
        {
            string configured = Path.GetFullPath(ResolveExecutablePath(configuredPath));
            string home = Path.GetDirectoryName(configured);
            string bundled = Path.GetFullPath(BundledExecutablePath);
            string bundledHome = Path.GetDirectoryName(bundled);
            var buildDirectory = Directory.GetParent(bundledHome);
            var outputDirectory = buildDirectory?.Parent;
            // Keep the existing ASF home (including its config and database) when switching SAM builds.
            var configuredBuild = Directory.GetParent(home);
            if (string.Equals(Path.GetFileName(home), "ASF", StringComparison.OrdinalIgnoreCase) &&
                outputDirectory != null &&
                string.Equals(configuredBuild?.Parent?.FullName, outputDirectory.FullName, StringComparison.OrdinalIgnoreCase))
                return (bundled, home);
            return (configured, home);
        }

        internal static bool IsBundledAsfExecutable(string executable) =>
            !string.IsNullOrWhiteSpace(executable) &&
            string.Equals(Path.GetFullPath(executable), Path.GetFullPath(BundledExecutablePath), StringComparison.OrdinalIgnoreCase);

        private string StartAsfProcess(string executablePath)
        {
            var launch = ResolveLaunchPaths(executablePath);
            string fullPath = launch.Executable;
            if (!File.Exists(fullPath) || !string.Equals(Path.GetFileName(fullPath), "ArchiSteamFarm.exe", StringComparison.OrdinalIgnoreCase))
                throw new FileNotFoundException("По указанному пути не найден ArchiSteamFarm.exe.");

            Directory.CreateDirectory(root);
            using (File.Open(Path.Combine(root, "asf-launch.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            lock (processSync)
            {
                if (disposed) throw new ObjectDisposedException(nameof(AsfIntegration));
                if (ownedAsfProcess != null && !ownedAsfProcess.HasExited) return "ASF уже запущен из SAM.";
                if (AnyAsfProcessRunning())
                {
                    if (!IsExpectedAsfRunning(fullPath))
                        throw new InvalidOperationException("Another ASF executable is already running.");
                    return "ASF уже запущен. Второй процесс не создан.";
                }
                // The old handle may still be present if the window did not request status after exit.
                ownedAsfProcess?.Dispose();
                ownedAsfProcess = null;

                var workingDirectory = launch.Home;
                string configDirectory = Path.Combine(workingDirectory, "config");
                Directory.CreateDirectory(configDirectory);
                if (IsBundledAsfExecutable(fullPath))
                    InitializeBundledConfig(configDirectory);
                RequireManualBots(configDirectory);
                var start = new ProcessStartInfo
                {
                    FileName = fullPath,
                    WorkingDirectory = workingDirectory,
                    Arguments = "--no-restart --no-config-migrate --no-config-watch --path \"" + workingDirectory.TrimEnd(Path.DirectorySeparatorChar) + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                var process = new Process { StartInfo = start, EnableRaisingEvents = true };
                if (!process.Start()) { process.Dispose(); throw new InvalidOperationException("Не удалось запустить ASF."); }
                ownedAsfProcess = process;
                ownedAsfHome = workingDirectory;
                ownedAsfPid = process.Id;
                try { ownedAsfStarted = process.StartTime; }
                catch (InvalidOperationException) { ownedAsfStarted = DateTimeOffset.UtcNow; }
                ownedAsfExitRequested = false;
                lastAsfExit = null;
                launchReport = new LaunchReport { Pid = ownedAsfPid, Started = ownedAsfStarted,
                    Executable = fullPath, WorkingDirectory = workingDirectory, Arguments = start.Arguments,
                    DatabaseExistedAtStart = File.Exists(Path.Combine(configDirectory, "ASF.db")) };
                try { launchReport.DatabaseBytes = new FileInfo(Path.Combine(configDirectory, "ASF.db")).Length; }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                SaveReport();
                App.LogAsfFlow("process-started", "start", "success", elapsedMilliseconds: 0);
                lock (inputSync)
                {
                    inputScope = null;
                    pendingInput = 0;
                    inputAccepted = false;
                    authAttempt = default;
                    startUnresolved = false;
                }
                process.Exited += (sender, args) => Task.Run(() =>
                {
                    lock (processSync)
                        if (ReferenceEquals(ownedAsfProcess, process)) CaptureAsfExit(process);
                });
                if (process.HasExited) CaptureAsfExit(process);
                return "ASF запускается в фоне. Дождитесь готовности IPC и нажмите «Проверить подключение».";
            }
        }

        internal static void RequireManualBots(string directory)
        {
            var json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            foreach (string file in Directory.EnumerateFiles(directory, "*.json"))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (name.StartsWith(".", StringComparison.Ordinal) ||
                    name.Equals("ASF", StringComparison.OrdinalIgnoreCase)) continue;
                var config = json.Deserialize<Dictionary<string, object>>(File.ReadAllText(file));
                if (config == null || config.Any(entry => entry.Key.Equals("Enabled", StringComparison.OrdinalIgnoreCase)
                    && !object.Equals(entry.Value, false)))
                    throw new InvalidOperationException("Для запуска из SAM установите Enabled: false в конфигурации бота ASF. Ручной запуск останется доступен.");
            }
        }

        internal static void InitializeBundledConfig(string directory)
        {
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ASF.json");
            const string delayKey = "MinFarmingDelayAfterBlock";
            string configuredMarker = Path.Combine(directory, ".sam-min-farming-delay-initialized");
            bool applySamDefault = !File.Exists(configuredMarker);
            var json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Dictionary<string, object> config;
            if (File.Exists(path))
            {
                config = json.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                if (config == null) throw new InvalidDataException("ASF.json is not a JSON object.");
            }
            else
            {
                config = new Dictionary<string, object>(StringComparer.Ordinal)
                {
                    ["Headless"] = true,
                    ["IPC"] = true,
                    ["UpdateChannel"] = 0,
                    ["UpdatePeriod"] = 0
                };
                applySamDefault = true;
            }

            string existingDelayKey = config.Keys.FirstOrDefault(key =>
                string.Equals(key, delayKey, StringComparison.OrdinalIgnoreCase));
            if (applySamDefault || existingDelayKey == null)
                config[existingDelayKey ?? delayKey] = 5;
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temp, json.Serialize(config), new UTF8Encoding(false));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                if (!File.Exists(configuredMarker))
                    File.WriteAllText(configuredMarker, "1", new UTF8Encoding(false));
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        internal Settings PrepareBundledFirstRun(Settings saved)
        {
            if (File.Exists(SettingsPath) || AnyAsfProcessRunning() || !File.Exists(BundledExecutablePath)) return saved;
            string directory = Path.Combine(Path.GetDirectoryName(BundledExecutablePath), "config");
            if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any()) return saved;
            Directory.CreateDirectory(directory);
            string configPath = Path.Combine(directory, "ASF.json");
            byte[] secret = new byte[32];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(secret);
            string ipcPassword = Convert.ToBase64String(secret);
            Array.Clear(secret, 0, secret.Length);
            var settings = new Settings { Enabled = true };
            settings.SetPassword(ipcPassword);
            string temporary = configPath + "." + Guid.NewGuid().ToString("N");
            try
            {
                var config = new { Headless = true, IPC = true, IPCPassword = ipcPassword, UpdateChannel = 0, UpdatePeriod = 0 };
                File.WriteAllText(temporary, new JavaScriptSerializer().Serialize(config), new UTF8Encoding(false));
                File.Move(temporary, configPath);
                try { Save(settings, saved); }
                catch
                {
                    if (!File.Exists(SettingsPath) && File.Exists(configPath)) File.Delete(configPath);
                    throw;
                }
                return settings;
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
                ipcPassword = null;
            }
        }

        private bool IsExpectedAsfRunning(string executable)
        {
            lock (processSync)
            {
                if (ownedAsfProcess != null && !ownedAsfProcess.HasExited)
                    return string.Equals(launchReport?.Executable, executable, StringComparison.OrdinalIgnoreCase);
            }
            var processes = Process.GetProcessesByName("ArchiSteamFarm");
            try
            {
                return processes.Length == 1 && string.Equals(processes[0].MainModule?.FileName, executable,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
            {
                return false;
            }
            finally
            {
                foreach (var process in processes) process.Dispose();
            }
        }

        // Called with processSync held. Keep only a recognized reason, never raw log text.
        private void CaptureAsfExit(Process process)
        {
            if (lastAsfExit != null) return;
            int exitCode;
            try { exitCode = process.ExitCode; }
            catch (InvalidOperationException) { return; }
            RefreshReport(false);
            var now = DateTimeOffset.UtcNow;
            string reason = AsfIpcReadClient.FindRecentLoginError(ReadLaunchLog(ownedAsfHome), null,
                ownedAsfStarted.AddSeconds(-1), now, ownedAsfPid);
            launchReport.Exited = now;
            launchReport.ExitCode = exitCode;
            launchReport.LoginError = reason;
            launchReport.ExitReason = ownedAsfExitRequested ? "SamExitRequested" :
                launchReport.Stages.ContainsKey("IpcShutdown") ? "IpcShutdownLogged" : "NoConfirmedCause";
            SaveReport();
            App.LogAsfFlow("process-exit", "stop", "completed",
                elapsedMilliseconds: Math.Max(0, (long)(now - ownedAsfStarted).TotalMilliseconds));
            lastAsfExit = "ASF завершён (PID " + ownedAsfPid + ", код " + exitCode + "). " +
                (ownedAsfExitRequested ? "SAM отправил запрос завершения." : "SAM не отправлял запрос завершения.") +
                (reason == null ? "" : " Ошибка входа в этом процессе: " + reason + ".");
        }

        private static string[] ReadLaunchLog(string home)
        {
            try
            {
                using (var stream = new FileStream(Path.Combine(home, "log.txt"), FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete))
                {
                    stream.Seek(Math.Max(0, stream.Length - 65536), SeekOrigin.Begin);
                    using (var reader = new StreamReader(stream))
                    {
                        if (stream.Position != 0) reader.ReadLine();
                        var lines = reader.ReadToEnd().Split('\n').Select(line => line.TrimEnd('\r')).ToArray();
                        return lines;
                    }
                }
            }
            catch (IOException) { return Array.Empty<string>(); }
            catch (UnauthorizedAccessException) { return Array.Empty<string>(); }
        }

        // Persist only allowlisted stage names and metadata. No raw log text goes into this report.
        internal static bool RecordLaunchStages(Dictionary<string, DateTimeOffset> stages, IEnumerable<string> lines,
            int pid, DateTimeOffset started)
        {
            int before = stages.Count;
            foreach (string line in lines)
            {
                var fields = line.Split(new[] { '|' }, 5);
                if (fields.Length != 5 || fields[1] != "ArchiSteamFarm-" + pid ||
                    !DateTimeOffset.TryParseExact(fields[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeLocal, out var time) || time < started.AddSeconds(-1)) continue;
                string message = fields[4];
                string stage = fields[3] == "ASF" && message.StartsWith("InitCore()", StringComparison.Ordinal) ? "Core"
                    : fields[3] == "ASF" && message.StartsWith("InitGlobalDatabaseAndServices()", StringComparison.Ordinal) ? "GlobalDatabaseAndServices"
                    : fields[3] == "ASF" && message.StartsWith("InitPlugins()", StringComparison.Ordinal) ? "Plugins"
                    : fields[3] == "Microsoft.Hosting.Lifetime" && message.StartsWith("Now listening on:", StringComparison.Ordinal) ? "IpcListening"
                    : fields[3] == "Microsoft.Hosting.Lifetime" && message.StartsWith("Application is shutting down", StringComparison.Ordinal) ? "IpcShutdown"
                    : null;
                if (stage != null && !stages.ContainsKey(stage)) stages.Add(stage, time);
            }
            return stages.Count != before;
        }

        private void RefreshReport(bool ipcReady)
        {
            var report = launchReport;
            if (report == null) return;
            bool changed = RecordLaunchStages(report.Stages, ReadLaunchLog(report.WorkingDirectory), report.Pid, report.Started);
            if (ipcReady && !report.Stages.ContainsKey("IpcVerified"))
            {
                report.Stages.Add("IpcVerified", DateTimeOffset.UtcNow);
                changed = true;
            }
            if (changed) SaveReport();
        }

        private void SaveReport()
        {
            var report = launchReport;
            string directory = Path.Combine(root, "asf-launch");
            string path = Path.Combine(directory, report.Started.UtcDateTime.ToString("yyyyMMdd-HHmmssfff") + "-" + report.Pid + ".json");
            string temp = path + ".tmp";
            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(temp, new JavaScriptSerializer().Serialize(report), new UTF8Encoding(false));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine("ASF launch report: " + ex.GetType().Name);
            }
        }

        private static bool AnyAsfProcessRunning()
        {
            Process[] processes = Process.GetProcessesByName("ArchiSteamFarm");
            try { return processes.Length != 0; }
            finally { foreach (var process in processes) process.Dispose(); }
        }

        internal FileStream TryReserveOfflineAsf(Settings settings)
        {
            if (!Uri.TryCreate(settings?.Address, UriKind.Absolute, out Uri address) || !address.IsLoopback ||
                (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps)) return null;

            FileStream reservation = null;
            try
            {
                reservation = File.Open(Path.Combine(root, "asf-launch.lock"), FileMode.OpenOrCreate,
                    FileAccess.ReadWrite, FileShare.None);
                if (AnyAsfProcessRunning() || IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
                    .Any(endpoint => endpoint.Port == address.Port)) return null;
                FileStream result = reservation;
                reservation = null;
                return result;
            }
            catch (IOException) { return null; }
            catch (NetworkInformationException) { return null; }
            finally { reservation?.Dispose(); }
        }

        internal enum GameSteamRoute { Independent, HandoffRequired, HandoffUnknown }

        internal static GameSteamRoute ResolveGameSteamRoute(bool asfProcessRunning, bool asfEnabledForAccount, bool? botUsingSteam) =>
            !asfProcessRunning ? GameSteamRoute.Independent :
            asfEnabledForAccount || botUsingSteam == true ? GameSteamRoute.HandoffRequired :
            botUsingSteam == false ? GameSteamRoute.Independent : GameSteamRoute.HandoffUnknown;

        internal static bool RequiresAsfHandoff(Settings settings, string account) =>
            settings != null && settings.Enabled && settings.Bindings.ContainsKey(account);

        private static string LaunchScope(Settings settings) => settings.ExecutablePath + "|" + settings.Address;

        internal string QueueLaunch(Settings settings, CancellationToken token)
        {
            lock (processSync)
            {
                if (launchTask != null && !launchTask.IsCompleted) return "ASF уже отслеживается.";
                launchScope = LaunchScope(settings);
                launchStatus = "Команда принята. Запускаем ASF.";
                launchRequestedAt = DateTimeOffset.UtcNow;
                lastAsfExit = null;
                launchTask = Task.Run(() => MonitorLaunchAsync(settings, token));
                App.LogAsfFlow("process-start-request", "start", "started");
                return launchStatus;
            }
        }

        internal string GetLaunchStatus(Settings settings)
        {
            lock (processSync)
                return launchScope == LaunchScope(settings) ? lastAsfExit ?? launchStatus : null;
        }

        internal LaunchProgress GetLaunchProgress(Settings settings)
        {
            lock (processSync)
            {
                if (launchScope != LaunchScope(settings)) return null;
                var report = launchReport;
                string stage = "Process";
                DateTimeOffset stageStarted = report?.Started ?? launchRequestedAt;
                if (report != null)
                {
                    if (report.Stages.TryGetValue("IpcListening", out var ipcAt)) { stage = "WaitingForIpc"; stageStarted = ipcAt; }
                    else if (report.Stages.TryGetValue("Plugins", out var pluginsAt)) { stage = "Plugins"; stageStarted = pluginsAt; }
                    else if (report.Stages.TryGetValue("GlobalDatabaseAndServices", out var servicesAt)) { stage = "GlobalDatabaseAndServices"; stageStarted = servicesAt; }
                    else if (report.Stages.TryGetValue("Core", out var coreAt)) { stage = "Core"; stageStarted = coreAt; }
                    if (launchStatus == "ASF запущен. IPC доступен." || launchStatus == "ASF запущен. IPC доступен. Можно запускать бота.") stage = "Ready";
                }
                bool ready = stage == "Ready";
                bool alive = ownedAsfProcess != null && !ownedAsfProcess.HasExited;
                return new LaunchProgress
                {
                    Status = lastAsfExit ?? launchStatus,
                    Stage = stage,
                    StartedAt = (report?.Started ?? launchRequestedAt).ToUnixTimeMilliseconds(),
                    StageStartedAt = stageStarted.ToUnixTimeMilliseconds(),
                    IsPending = alive && !ready && launchTask != null && !launchTask.IsCompleted,
                    IpcReady = ready,
                    IsFirstRun = report != null && !report.DatabaseExistedAtStart
                };
            }
        }

        private async Task MonitorLaunchAsync(Settings settings, CancellationToken token)
        {
            try
            {
                await processCommand.WaitAsync(token).ConfigureAwait(false);
                try { token.ThrowIfCancellationRequested(); StartAsfProcess(settings.ExecutablePath); }
                finally { processCommand.Release(); }

                using (var probe = createClient(settings))
                {
                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        string process = GetAsfProcessStatus();
                        if (process != "ASF запущен из SAM" && process != "ASF уже запущен")
                        {
                            lock (processSync) launchStatus = process;
                            return;
                        }

                        if (!await backgroundProbe.WaitAsync(0, token).ConfigureAwait(false))
                        {
                            await Task.Delay(500, token).ConfigureAwait(false);
                            continue;
                        }
                        System.Net.HttpStatusCode? health;
                        try { health = await probe.CheckHealthAsync(token).ConfigureAwait(false); }
                        finally { backgroundProbe.Release(); }
                        bool ready = health.HasValue && (int)health.Value >= 200 && (int)health.Value < 300;
                        bool becameReady = false;
                        lock (processSync)
                        {
                            if (lastAsfExit != null) return;
                            becameReady = ready && launchStatus != "ASF запущен. IPC доступен." &&
                                launchStatus != "ASF запущен. IPC доступен. Можно запускать бота.";
                            RefreshReport(ready);
                            var stages = launchReport?.Stages;
                            string stage = stages?.ContainsKey("IpcListening") == true ? "IPC открыл порт"
                                : stages?.ContainsKey("Plugins") == true ? "загрузка плагинов"
                                : stages?.ContainsKey("GlobalDatabaseAndServices") == true ? "инициализация базы и сервисов"
                                : "инициализация процесса";
                            launchStatus = ready ? "ASF запущен. IPC доступен." :
                                health.HasValue ? "IPC ответил HTTP " + (int)health.Value + "." :
                                stages?.ContainsKey("IpcVerified") == true ? "Связь с IPC потеряна." :
                                "ASF запускается: " + stage + ".";
                        }
                        if (becameReady) App.LogAsfFlow("process-ready", "check", "ready",
                            httpStatus: health.HasValue ? (int?)health.Value : null);
                        await Task.Delay(ready ? 2000 : 500, token).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex)
            {
                App.LogAsfFlow("request-error", "start", "failed");
                lock (processSync)
                    launchStatus = ex is InvalidOperationException && ex.Message.StartsWith("Для запуска из SAM", StringComparison.Ordinal)
                        ? ex.Message : ex is InvalidOperationException && ex.Message == "Another ASF executable is already running."
                        ? "Уже запущен ASF из другого каталога." : "Запуск ASF не подтверждён (" + ex.GetType().Name + ").";
            }
        }

        internal async Task<string> StopAsfProcessAsync(Settings settings, CancellationToken token)
        {
            await processCommand.WaitAsync(token).ConfigureAwait(false);
            try { return await StopProcessCoreAsync(settings, token).ConfigureAwait(false); }
            finally { processCommand.Release(); }
        }

        private async Task<string> StopProcessCoreAsync(Settings settings, CancellationToken token)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            Uri baseAddress;
            if (!Uri.TryCreate(settings.Address, UriKind.Absolute, out baseAddress) || !baseAddress.IsLoopback ||
                (baseAddress.Scheme != Uri.UriSchemeHttp && baseAddress.Scheme != Uri.UriSchemeHttps) ||
                baseAddress.UserInfo.Length != 0 || baseAddress.Query.Length != 0 || baseAddress.Fragment.Length != 0)
                return "Неверный локальный адрес IPC; ASF не остановлен.";

            string secret;
            try { secret = settings.GetPassword(); }
            catch { return "Пароль IPC недоступен; ASF не остановлен."; }

            var builder = new UriBuilder(baseAddress);
            if (!builder.Path.EndsWith("/", StringComparison.Ordinal)) builder.Path += "/";
            using (var handler = createStopHandler?.Invoke() ?? new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false, UseCookies = false })
            using (var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) })
            {
                if (!string.IsNullOrEmpty(secret)) http.DefaultRequestHeaders.Add("Authentication", secret);
                using (var request = new HttpRequestMessage(HttpMethod.Post, new Uri(builder.Uri, "Api/ASF/Exit")))
                {
                    lock (processSync) if (ownedAsfProcess != null && !ownedAsfProcess.HasExited) ownedAsfExitRequested = true;
                    using (var response = await http.SendAsync(request, token).ConfigureAwait(false))
                    {
                    if (!response.IsSuccessStatusCode) return "ASF отклонил завершение (HTTP " + (int)response.StatusCode + ").";
                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var envelope = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                    object success;
                    if (envelope == null || !envelope.TryGetValue("Success", out success) || !(success is bool) || !(bool)success)
                        return "ASF не подтвердил штатное завершение.";
                    }
                }
            }

            Process process;
            lock (processSync) process = ownedAsfProcess;
            if (process != null)
            {
                bool exited = await Task.Run(() => process.WaitForExit(10000)).ConfigureAwait(false);
                if (!exited) return "ASF подтвердил команду; завершение процесса ещё не подтверждено.";
                lock (processSync)
                {
                    if (ReferenceEquals(ownedAsfProcess, process))
                    {
                        CaptureAsfExit(process);
                        ownedAsfProcess = null;
                    }
                    process.Dispose();
                }
            }
            return "ASF подтвердил штатное завершение.";
        }

        internal Settings Load()
        {
            try
            {
                var settings = new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(SettingsPath))
                    ?? throw new InvalidDataException("Invalid ASF settings.");
                settings.ExecutablePath = ResolveExecutablePath(settings.ExecutablePath);
                settings.Registry();
                RestoreMissingBundledIpcPassword(settings);
                return settings;
            }
            catch (FileNotFoundException) { return new Settings(); }
            catch (DirectoryNotFoundException) { return new Settings(); }
        }

        private static void RestoreMissingBundledIpcPassword(Settings settings)
        {
            if (settings == null || !string.IsNullOrWhiteSpace(settings.ProtectedPassword) ||
                !string.Equals(Path.GetFullPath(settings.ExecutablePath), Path.GetFullPath(BundledExecutablePath),
                    StringComparison.OrdinalIgnoreCase)) return;

            string path = Path.Combine(Path.GetDirectoryName(BundledExecutablePath), "config", "ASF.json");
            if (!File.Exists(path)) return;
            try
            {
                var config = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
                if (config != null && config.TryGetValue("IPCPassword", out object value) &&
                    value is string password && !string.IsNullOrWhiteSpace(password))
                {
                    lock (recoveredIpcPasswordSync)
                    {
                        DateTime writeTime = File.GetLastWriteTimeUtc(path);
                        string fullPath = Path.GetFullPath(path);
                        if (!string.Equals(recoveredIpcPasswordConfigPath, fullPath, StringComparison.OrdinalIgnoreCase) ||
                            recoveredIpcPasswordConfigWriteTime != writeTime || string.IsNullOrEmpty(recoveredProtectedIpcPassword))
                        {
                            settings.SetPassword(password);
                            recoveredIpcPasswordConfigPath = fullPath;
                            recoveredIpcPasswordConfigWriteTime = writeTime;
                            recoveredProtectedIpcPassword = settings.ProtectedPassword;
                        }
                        settings.ProtectedPassword = recoveredProtectedIpcPassword;
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Trace.WriteLine("RestoreBundledAsfIpcPassword: " + ex.GetType().Name); }
        }

        internal FileStream OpenSession()
        {
            Directory.CreateDirectory(root);
            try
            {
                using (new FileStream(GuardPath, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite)) { }
            }
            catch (IOException) when (File.Exists(GuardPath)) { }
            return File.Open(GuardPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        internal void Save(Settings settings, Settings expected = null)
        {
            settings.Registry();
            using (NewClient(settings)) { }
            Directory.CreateDirectory(root);
            using (new FileStream(GuardPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
            {
                if (expected != null && !SettingsMatch(Load(), expected))
                    throw new IOException("ASF settings changed in another window.");
                var temp = SettingsPath + "." + Guid.NewGuid().ToString("N");
                try
                {
                    File.WriteAllText(temp, new JavaScriptSerializer().Serialize(settings));
                    if (File.Exists(SettingsPath)) File.Replace(temp, SettingsPath, null);
                    else File.Move(temp, SettingsPath);
                }
                finally { File.Delete(temp); }
            }
        }

        private static bool SettingsMatch(Settings current, Settings expected)
        {
            if (current.Enabled != expected.Enabled || current.Address != expected.Address ||
                current.ExecutablePath != expected.ExecutablePath ||
                current.LeaveRunningOnSamClose != expected.LeaveRunningOnSamClose ||
                current.ProtectedPassword != expected.ProtectedPassword ||
                current.Bindings.Count != expected.Bindings.Count) return false;
            foreach (var binding in current.Bindings)
                if (!expected.Bindings.TryGetValue(binding.Key, out string name) || name != binding.Value)
                    return false;
            return true;
        }

        private static AsfIpcReadClient NewClient(Settings settings) =>
            new AsfIpcReadClient(new Uri(settings.Address), settings.GetPassword(), TimeSpan.FromSeconds(5));

        internal sealed class ObservedStatus
        {
            public string Process { get; set; }
            public Version Version { get; set; }
            public string Ipc { get; set; }
            public BotSnapshot Bot { get; set; }
            public string Handoff { get; set; }
            public DateTimeOffset ObservedAt { get; set; }

            public string Format()
            {
                string version = Version == null ? "" : " | ASF " + Version +
                    (Version.Equals(new Version(7, 0, 0, 12)) ? "" : " (совместимость IPC не проверена)");
                string inputHint;
                switch (Bot?.RequiredInput)
                {
                    case 3: inputHint = " | Требуется код Steam Guard из письма."; break;
                    case 5: inputHint = " | Требуется мобильный код Steam Guard."; break;
                    case 7: inputHint = " | Требуется одобрить вход в приложении Steam."; break;
                    default: inputHint = ""; break;
                }
                return Process + version + " | IPC: " + Ipc +
                    (Bot == null ? "" : " | Steam: " + Bot.SteamConnection + " | Farm: " + Bot.Farm) +
                    (Handoff == null ? "" : " | SAM: " + Handoff) + inputHint +
                    " | Проверено: " + ObservedAt.ToLocalTime().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            }
        }

        internal async Task<string> CheckAsync(Settings settings, string key, CancellationToken token) =>
            (await ObserveAsync(settings, key, token).ConfigureAwait(false)).Format();

        internal async Task<ObservedStatus> ObserveAsync(Settings settings, string key, CancellationToken token)
        {
            var journal = new FileTransitionJournal(Path.Combine(root, "asf-transitions"));
            string transition = null;
            if (!string.IsNullOrEmpty(key))
            {
                try
                {
                    var record = await journal.ReadAsync(key, token);
                    transition = record == null || record.Stage == "Completed" ? "Idle" : record.Stage;
                    if (record?.RecoveryState == "Reconciled")
                        transition += " (reconciled)";
                    else if (record != null && record.Stage != "Completed")
                        transition += journal.IsBusy(key) ? " (transition in progress)" :
                            record.Stage != "Prepared" || record.RecoveryState == "NeedsReview" ? " (RecoveryRequired)" : " (reconciliation pending)";
                }
                catch (InvalidDataException) { transition = "RecoveryRequired"; }
            }
            using (var probe = createClient(settings))
            {
                var observation = new ObservedStatus { Process = GetAsfProcessStatus(), Handoff = transition };
                if (settings.Bindings.TryGetValue(key, out string bot))
                {
                    var read = await probe.GetBotSnapshotAsync(bot, token).ConfigureAwait(false);
                    observation.Ipc = read.Status + (read.HttpStatusCode >= 400 ? " (HTTP " + read.HttpStatusCode + ")" : "");
                    if (read.HttpStatusCode == 401 || read.HttpStatusCode == 403)
                        observation.Ipc += " · пароль IPC не принят";
                    observation.Bot = read.Snapshot;
                    if (read.Status == BotReadStatus.Success)
                        observation.Version = await probe.GetVersionAsync(token).ConfigureAwait(false);
                }
                else
                {
                    var status = await probe.CheckHealthAsync(token).ConfigureAwait(false);
                    observation.Ipc = (status.HasValue ? "HTTP " + (int)status.Value : "Unknown") + " · Нет привязки бота";
                    if (status.HasValue && (int)status.Value >= 200 && (int)status.Value < 300)
                        observation.Version = await probe.GetVersionAsync(token).ConfigureAwait(false);
                }
                observation.ObservedAt = DateTimeOffset.UtcNow;
                return observation;
            }
        }

        internal async Task<bool?> IsBotUsingSteamAsync(Settings settings, string accountKey, CancellationToken token)
        {
            if (settings == null || string.IsNullOrWhiteSpace(accountKey)) return null;
            string bot;
            if (!settings.Bindings.TryGetValue(accountKey, out bot)) return null;
            using (var probe = createClient(settings))
            {
                var read = await probe.GetBotSnapshotAsync(bot, token).ConfigureAwait(false);
                if (read.Status != BotReadStatus.Success || read.Snapshot == null ||
                    read.Snapshot.SteamConnection == SteamConnectionState.Unknown) return null;
                return read.Snapshot.SteamConnection == SteamConnectionState.Connected;
            }
        }

        internal async Task<string> ControlAsync(string key, string command, CancellationToken token)
            => await ControlAsync(key, command, false, token).ConfigureAwait(false);

        internal async Task<string> ControlAsync(string key, string command, bool stopCurrentSam, CancellationToken token,
            Func<CancellationToken, Task<string>> releaseGameProcesses = null)
        {
            var elapsed = Stopwatch.StartNew();
            App.LogAsfFlow("control-queued", command, "waiting");
            bool acquired = false;
            try
            {
                await processCommand.WaitAsync(token).ConfigureAwait(false);
                acquired = true;
                App.LogAsfFlow("control-entered", command, "started", elapsedMilliseconds: elapsed.ElapsedMilliseconds);
                string result = await ControlCoreAsync(key, command, stopCurrentSam, token, releaseGameProcesses).ConfigureAwait(false);
                App.LogAsfFlow("control-finished", command, "completed", elapsedMilliseconds: elapsed.ElapsedMilliseconds);
                return result;
            }
            catch (OperationCanceledException)
            {
                App.LogAsfFlow("control-finished", command, "cancelled", elapsedMilliseconds: elapsed.ElapsedMilliseconds);
                throw;
            }
            catch
            {
                App.LogAsfFlow("control-finished", command, "failed", elapsedMilliseconds: elapsed.ElapsedMilliseconds);
                throw;
            }
            finally { if (acquired) processCommand.Release(); }
        }

        private async Task<string> ControlCoreAsync(string key, string command, bool stopCurrentSam, CancellationToken token,
            Func<CancellationToken, Task<string>> releaseGameProcesses)
        {
            using (OpenSession())
            {
                var saved = Load();
                if (!saved.Bindings.TryGetValue(key, out string name))
                    return "Для текущего аккаунта Steam не привязан бот ASF.";
                if (!saved.Enabled)
                    return "Включите интеграцию ASF в настройках.";
                if ((command == "start" || command == "resume") && AnyAsfProcessRunning() &&
                    !IsExpectedAsfRunning(ResolveLaunchPaths(saved.ExecutablePath).Executable))
                    return "Уже работает ASF из другого каталога. Завершите его перед входом из этой сборки.";
                using (var ipc = createClient(saved))
                {
                    var control = new AsfBotControl(ipc, 30000, LogBotControlDiagnostic);
                    BotCommandResult result;
                    var attemptStartedUtc = DateTimeOffset.UtcNow;
                    bool startFarm = command == "start" || command == "resume";
                    if (startFarm)
                    {
                        var before = await ipc.GetBotSnapshotAsync(name, token).ConfigureAwait(false);
                        TraceBotRead("bot-read", command, before);
                        if (before.Status != BotReadStatus.Success)
                            return before.HttpStatusCode == 401 || before.HttpStatusCode == 403
                                ? "ASF отклонил пароль IPC. Проверьте пароль в настройках SAM и в ASF.json; команда бота не отправлена."
                                : "Дождитесь готовности IPC и регистрации бота. " + before.SafeError;
                        TraceSetup("bot-registered steam=" + before.Snapshot.SteamConnection);
                        if (before.Snapshot.IsPreparingToFarm) return "ASF уже готовит фарм. Повторный запуск не требуется.";
                        var prompt = UpdateAuthPrompt(saved, name, before.Snapshot);
                        lock (inputSync)
                        {
                            if (prompt.Type != 0) return "Сначала передайте запрошенный ввод Steam Guard.";
                            if (startUnresolved && !prompt.ContinueAvailable)
                                return "Предыдущий вход не подтверждён. Проверьте статус или остановите бота перед новой попыткой.";
                            if (before.Snapshot.SteamConnection == SteamConnectionState.Disconnected && before.Snapshot.KeepRunning == false)
                            {
                                authAttempt = attemptStartedUtc;
                                startUnresolved = true;
                                inputAccepted = false;
                            }
                        }
                    }
                    switch (command)
                    {
                        case "start":
                        case "resume":
                            result = await control.StartFarmingAsync(name, key,
                                new FileTransitionJournal(Path.Combine(root, "asf-transitions")), stopCurrentSam, token, releaseGameProcesses).ConfigureAwait(false);
                            break;
                        case "stop": result = await control.StopAsync(name, token); break;
                        case "pause": result = await control.PauseAsync(name, token); break;
                        default: throw new ArgumentException("Unknown ASF command.");
                    }
                    UpdateAuthPrompt(saved, name, result.StateAfterCommand);
                    App.LogAsfFlow("control-result", command,
                        result.Confirmation == ConfirmationStatus.Confirmed ? "confirmed" :
                        result.Confirmation == ConfirmationStatus.Timeout ? "timeout" :
                        result.Confirmation == ConfirmationStatus.Failed ? "failed" : "unknown",
                        steamState: result.StateAfterCommand?.SteamConnection.ToString(),
                        farmState: result.StateAfterCommand?.Farm.ToString(),
                        keepRunning: result.StateAfterCommand?.KeepRunning,
                        requiredInput: result.StateAfterCommand?.RequiredInput);
                    if (command == "stop" && result.Confirmation == ConfirmationStatus.Confirmed)
                    {
                        lock (inputSync)
                        {
                            startUnresolved = false;
                            authAttempt = default;
                            pendingInput = 0;
                            inputAccepted = false;
                        }
                    }
                    if (result.SafeError != null && result.Confirmation == ConfirmationStatus.Failed)
                    {
                        lock (inputSync)
                        {
                            startUnresolved = false;
                            authAttempt = default;
                        }
                    }
                    if (result.SafeError == "Steam Guard input required.")
                        return "ASF ожидает ввод Steam Guard.";
                    if (result.SafeError == "Steam handoff needs recovery.")
                        return "Предыдущее переключение Steam не завершено. Проверьте состояние бота и выполните восстановление в настройках ASF.";
                    if (result.SafeError == "Game process release not confirmed.")
                        return "Steam всё ещё отслеживает окно SAM. Закрытие окна не подтверждено, запуск ASF не отправлен.";
                    if (result.SafeError == "Game process release needs consent.")
                        return "Нужно подтвердить закрытие окон с игровой сессией SAM.";
                    if (result.SafeError == "SAM operation did not release the bot.")
                        return "SAM не подтвердил освобождение Steam. Команда фарма не отправлена.";
                    if (result.SafeError == "ASF is already connecting.")
                        return "Бот уже подключается к Steam. Повторный запуск пропущен.";
                    if (result.SafeError == "ASF bot state unavailable." || result.SafeError == "ASF farming state unavailable.")
                        return "ASF не вернул актуальное состояние бота. Команда фарма не отправлена.";
                    if (result.SafeError == "ASF account does not match.")
                        return "Steam ID подключённого бота не совпадает с привязкой SAM.";
                    if (result.SafeError == "Bot busy.")
                        return "Аккаунт занят другой операцией SAM или ASF. Обновите статус перед повтором.";
                    if (result.SafeError == "Start requires an observed stopped bot.")
                        return "Повторный запуск пропущен. Бот уже запущен или его остановка не подтверждена.";
                    if ((command == "start" || command == "resume") && result?.Confirmation == ConfirmationStatus.Confirmed &&
                        (!result.StateAfterCommand?.SteamId.HasValue ?? true ||
                         result.StateAfterCommand.SteamId.Value != ulong.Parse(key, CultureInfo.InvariantCulture)))
                    {
                        var stopped = await control.StopAsync(name, token).ConfigureAwait(false);
                        string identityProblem = result.StateAfterCommand?.SteamId.HasValue == true
                            ? "Steam ID подключённого бота не совпадает с привязкой. "
                            : "ASF не вернул Steam ID для проверки привязки. ";
                        return identityProblem + (stopped.Confirmation == ConfirmationStatus.Confirmed
                            ? "Бот остановлен. Проверьте конфигурацию ASF."
                            : "Не удалось подтвердить остановку бота. Проверьте ASF.");
                    }
                    if (result.Confirmation == ConfirmationStatus.Confirmed)
                    {
                        if (startFarm) return DescribeFarm(result.StateAfterCommand);
                        if (command == "pause" || command == "stop")
                        {
                            SteamActivitySwitchSignal.ClearFarmModeSelected(name);
                            return "Команда подтверждена.";
                        }
                    }
                    if (startFarm && result.Confirmation != ConfirmationStatus.Confirmed &&
                        string.IsNullOrEmpty(result.SafeError))
                    {
                        string error;
                        lock (processSync)
                            error = launchReport == null || attemptStartedUtc < launchReport.Started ? null :
                                AsfIpcReadClient.FindRecentLoginError(ReadLaunchLog(launchReport.WorkingDirectory), name,
                                    attemptStartedUtc, DateTimeOffset.UtcNow, launchReport.Pid);
                        if (error == null) error = await ipc.GetRecentLoginErrorAsync(name, attemptStartedUtc, token).ConfigureAwait(false);
                        if (error != null)
                        {
                            TraceSetup("login-result=" + error);
                            string message = "Во время запуска ASF записал ошибку входа Steam: " + error + ".";
                            if (error == "RateLimitExceeded")
                            {
                                var stopped = await control.StopAsync(name, token).ConfigureAwait(false);
                                lock (inputSync) startUnresolved = stopped.Confirmation != ConfirmationStatus.Confirmed;
                                message = "Steam ограничил частоту входа. Время снятия ограничения неизвестно. " +
                                    (stopped.Confirmation == ConfirmationStatus.Confirmed ? "Бот остановлен." :
                                        "Остановку бота через IPC подтвердить не удалось.");
                            }
                            return message + "\n" + await CheckAsync(saved, key, token).ConfigureAwait(false);
                        }
                    }
                    if (command == "start" && result.Confirmation == ConfirmationStatus.Timeout &&
                        string.IsNullOrEmpty(result.SafeError))
                    {
                        return "Подключение бота не подтверждено. Если вы одобрили вход в Steam, проверьте статус ASF перед повторным запуском."
                            + "\n" + await CheckAsync(saved, key, token);
                    }
                    return (result.Confirmation == ConfirmationStatus.Confirmed ? "Команда подтверждена." :
                        "Команда не подтверждена: " + result.Confirmation + ".") + "\n" + await CheckAsync(saved, key, token);
                }
            }
        }

        internal static string DescribeFarm(BotSnapshot snapshot)
        {
            if (snapshot?.SteamConnection != SteamConnectionState.Connected)
                return "Вход бота в Steam не подтверждён.";
            if (snapshot.Farm == FarmState.Farming) return "Фарм карточек идёт.";
            if (snapshot.IsPlayingPossible == false)
                return "Бот подключён. Steam ещё считает аккаунт занятым. ASF ждёт его освобождения.";
            if (snapshot.Farm == FarmState.Paused) return "Бот подключён. Фарм приостановлен.";
            if (snapshot.Farm == FarmState.Idle) return "Бот подключён. ASF проверяет доступность фарма или ожидает карточки.";
            return "Бот подключён. Состояние фарма пока неизвестно.";
        }

        internal bool IsFarmModeSelected(string accountKey)
        {
            try
            {
                var settings = Load();
                return settings.Bindings.TryGetValue(accountKey, out string name) && SteamActivitySwitchSignal.IsFarmModeSelected(name);
            }
            catch { return false; }
        }

        internal void ClearFarmModeSelected(string accountKey)
        {
            var settings = Load();
            if (settings.Bindings.TryGetValue(accountKey, out string name)) SteamActivitySwitchSignal.ClearFarmModeSelected(name);
        }

        internal Task<ActivityResult> RunAsync(Settings settings, string key, Func<CancellationToken, Task> operation, CancellationToken token) =>
            WithCoordinatorAsync(settings, coordinator => coordinator.RunSamAsync(key, operation, token), token);

        internal Task<ActivityResult> RunAuthorizedAsync(Settings settings, string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, CancellationToken token) =>
            RunAuthorizedAsync(settings, key, operation, false, token);

        internal Task<ActivityResult> RunAuthorizedAsync(Settings settings, string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, bool leaveAsfStopped, CancellationToken token, bool allowStopAsf = true) =>
            WithCoordinatorAsync(settings, coordinator => coordinator.RunSamAuthorizedAsync(key, operation, leaveAsfStopped, token, allowStopAsf), token);

        internal async Task<ActivityResult> RunCoordinatedSamAsync(string key,
            Func<Func<CancellationToken, Task>, CancellationToken, Task> operation, bool consent, CancellationToken token)
        {
            using (OpenSession())
            {
                var settings = Load();
                bool bound = settings.Bindings.ContainsKey(key);
                using (var offline = bound ? TryReserveOfflineAsf(settings) : null)
                {
                    if (bound && offline == null)
                    {
                        string process = GetAsfProcessStatus();
                        if (process == "ASF запущен из SAM" || process == "ASF уже запущен" || process == "Состояние процесса ASF неизвестно")
                        {
                            bool handoff = RequiresAsfHandoff(settings, key);
                            bool? usingSteam = handoff ? (bool?)null :
                                await IsBotUsingSteamAsync(settings, key, token);
                            var route = ResolveGameSteamRoute(true, handoff, usingSteam);
                            if (route == GameSteamRoute.HandoffUnknown) return ActivityResult.Unknown;
                            if (route != GameSteamRoute.Independent)
                                return await RunAuthorizedAsync(settings, key, operation, consent, token, allowStopAsf: consent);
                        }
                    }
                    return await SteamActivityCoordinator.RunIndependentAsync(key, ct => operation(null, ct), token);
                }
            }
        }

        internal Action<string> SetupDiagnostic { get; set; }
        private void TraceSetup(string stage) => SetupDiagnostic?.Invoke(stage);

        private static void TraceBotRead(string stage, string operation, BotReadResult read)
        {
            App.LogAsfFlow(stage, operation, read?.Status == BotReadStatus.Success ? "success" : "unavailable",
                read?.Status.ToString(), read?.HttpStatusCode, read?.Snapshot?.SteamConnection.ToString(),
                read?.Snapshot?.Farm.ToString(), read?.Snapshot?.KeepRunning, read?.Snapshot?.RequiredInput);
        }

        private string lastAuthTraceSignature;
        private void TraceAuthPrompt(BotReadResult read)
        {
            var snapshot = read?.Snapshot;
            string signature = (read?.Status.ToString() ?? "Unknown") + "|" + snapshot?.SteamConnection + "|" +
                snapshot?.Farm + "|" + snapshot?.KeepRunning + "|" + snapshot?.RequiredInput;
            bool changed;
            lock (inputSync)
            {
                changed = !string.Equals(lastAuthTraceSignature, signature, StringComparison.Ordinal);
                if (changed) lastAuthTraceSignature = signature;
            }
            if (changed)
                App.LogAsfFlow("auth-prompt", "check", read?.Status == BotReadStatus.Success ? "success" : "unavailable",
                    read?.Status.ToString(), read?.HttpStatusCode, snapshot?.SteamConnection.ToString(),
                    snapshot?.Farm.ToString(), snapshot?.KeepRunning, snapshot?.RequiredInput);
        }

        private static void LogBotControlDiagnostic(BotControlDiagnosticEvent trace)
        {
            if (trace == null) return;
            string outcome = trace.Confirmation.HasValue
                ? trace.Confirmation.Value == ConfirmationStatus.Confirmed ? "confirmed" :
                  trace.Confirmation.Value == ConfirmationStatus.Timeout ? "timeout" :
                  trace.Confirmation.Value == ConfirmationStatus.Failed ? "failed" : "unknown"
                : null;
            App.LogAsfFlow(trace.Stage, trace.Action, outcome, trace.ReadStatus?.ToString(), trace.HttpStatusCode,
                trace.SteamConnection?.ToString(), trace.Farm?.ToString(), trace.KeepRunning, trace.RequiredInput,
                trace.ElapsedMilliseconds);
        }

        internal async Task<string> CreateBotAsync(Settings settings, string accountKey, string botName,
            string steamLogin, string steamPassword, CancellationToken token)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            accountKey = ValidateAccountKey(accountKey);
            botName = AccountBindingRegistry.ValidateBotName(botName);
            if (string.IsNullOrWhiteSpace(steamLogin) || string.IsNullOrEmpty(steamPassword))
                return "Укажите логин и пароль Steam в форме создания бота.";
            if (!settings.Enabled) return "Сначала включите ASF IPC и сохраните настройки.";

            var launch = ResolveLaunchPaths(settings.ExecutablePath);
            string exe = launch.Executable;
            if (!File.Exists(exe)) return "Не найден ASF рядом с SAM. Проверьте комплект ASF.";
            string configDirectory = Path.Combine(launch.Home, "config");
            Directory.CreateDirectory(configDirectory);
            string configPath = Path.Combine(configDirectory, botName + ".json");
            bool updateExistingConfig = File.Exists(configPath);
            if (updateExistingConfig &&
                (!settings.Bindings.TryGetValue(accountKey, out string boundBot) ||
                 !string.Equals(boundBot, botName, StringComparison.OrdinalIgnoreCase)))
                return "Файл ASF с таким именем уже существует, но не привязан к текущему аккаунту. Он не изменён.";
            foreach (var binding in settings.Bindings)
                if (!string.Equals(binding.Key, accountKey, StringComparison.Ordinal) &&
                    string.Equals(binding.Value, botName, StringComparison.OrdinalIgnoreCase))
                    return "Это имя бота уже привязано к другому Steam-аккаунту.";

            using (var http = CreateIpcHttp(settings))
            {
                if (!await IsHealthReadyAsync(http, token).ConfigureAwait(false))
                {
                    return GetLaunchProgress(settings)?.IsPending == true
                        ? "ASF ещё инициализируется. Бот не создан; введённые данные формы остаются на экране. Дождитесь готовности IPC."
                        : "IPC ASF пока недоступен. Сначала запустите ASF и дождитесь IPC; введённые данные формы остаются на экране.";
                }

                string encrypted;
                try
                {
                    encrypted = await PostForResultAsync(http, "Api/ASF/Encrypt",
                        new { CryptoMethod = 2, StringToEncrypt = steamPassword }, token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
                catch (Exception ex) { logError?.Invoke("AsfEncrypt", ex); return "ASF не смог зашифровать пароль. Конфигурация бота не создана."; }
                if (string.IsNullOrWhiteSpace(encrypted) || encrypted == steamPassword) return "ASF вернул пустой зашифрованный пароль. Конфигурация не создана.";

                Dictionary<string, object> config;
                if (updateExistingConfig)
                {
                    config = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(configPath));
                    if (config == null) return "Существующий файл ASF повреждён или имеет неверный формат. Он не изменён.";
                }
                else
                {
                    config = new Dictionary<string, object> { { "Enabled", false } };
                }
                config["SteamLogin"] = steamLogin.Trim();
                config["SteamPassword"] = encrypted;
                config["PasswordFormat"] = 2;
                TraceSetup("encrypted");
                string tempPath = configPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.WriteAllText(tempPath, new JavaScriptSerializer().Serialize(config), new UTF8Encoding(false));
                    try
                    {
                        if (updateExistingConfig) File.Replace(tempPath, configPath, null);
                        else File.Move(tempPath, configPath);
                    }
                    catch (IOException) when (!updateExistingConfig && File.Exists(configPath))
                    { return "Файл конфигурации с таким именем уже существует; он не изменён."; }

                    var written = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(configPath));
                    if (written == null || !written.TryGetValue("SteamLogin", out var login) || !Equals(login, steamLogin.Trim()) ||
                        !written.TryGetValue("SteamPassword", out var secret) || !Equals(secret, encrypted) ||
                        !written.TryGetValue("PasswordFormat", out var format) || !Equals(format, 2))
                        return "Не удалось подтвердить запись данных входа ASF.";
                    TraceSetup("config-verified");
                    var next = Load();
                    next.Enabled = true;
                    next.Bindings[accountKey] = botName;
                    Save(next, settings);
                    settings.Bindings[accountKey] = botName;

                    bool owned;
                    lock (processSync) owned = ownedAsfProcess != null && !ownedAsfProcess.HasExited;
                    string savedMessage = updateExistingConfig ? "Конфигурация бота обновлена." : "Бот сохранён и привязан.";
                    if (!owned || Directory.EnumerateFiles(configDirectory, "*.json").Any(file =>
                        !string.Equals(file, configPath, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(Path.GetFileName(file), "ASF.json", StringComparison.OrdinalIgnoreCase)))
                        return savedMessage + " Перезапустите ASF, чтобы загрузить конфигурацию.";

                    await processCommand.WaitAsync(token).ConfigureAwait(false);
                    try
                    {
                        string stop = await StopProcessCoreAsync(next, token).ConfigureAwait(false);
                        if (stop != "ASF подтвердил штатное завершение.")
                            return savedMessage + " Перезапустите ASF, чтобы загрузить конфигурацию. " + stop;
                        StartAsfProcess(next.ExecutablePath);
                        lock (inputSync)
                        {
                            inputScope = null;
                            authAttempt = default;
                            startUnresolved = false;
                            pendingInput = 0;
                            inputAccepted = false;
                        }
                        TraceSetup("restart-requested");
                    }
                    finally { processCommand.Release(); }
                    return savedMessage + " ASF загружает конфигурацию. Когда бот станет доступен, нажмите «Запустить бота».";
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    // Never include exception text here: it can contain request/config values.
                    string startError = ex.GetType().Name;
                    return "Не удалось завершить настройку бота (" + startError + "). Проверьте состояние ASF перед повтором.";
                }
                finally { try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { } }
            }
        }

        private readonly object inputSync = new object();
        private string inputScope;
        private int pendingInput;
        private bool inputAccepted;
        private int acceptedInputType;
        private bool acceptedDeviceAnswer;

        internal sealed class AuthPrompt
        {
            public int Type { get; set; }
            public bool Available { get; set; }
            public bool ContinueAvailable { get; set; }
            public string Exit { get; set; }
            public string LoginError { get; set; }
            public string Ipc { get; set; }
            public string Steam { get; set; }
            public string Farm { get; set; }
            public bool? IsPlayingPossible { get; set; }
            public bool PreparingFarm { get; set; }
            public List<FarmingGameSnapshot> GamesToFarm { get; set; }
            public List<FarmingGameSnapshot> CurrentGamesFarming { get; set; }
            public long? EstimatedFarmSeconds { get; set; }
            public bool? KeepRunning { get; set; }
            public bool Stopped { get; set; }
            public bool CanStart { get; set; }
            public bool CanConfirmDevice { get; set; }
        }

        // Shared projection only. Ownership and all commands still use the existing coordinator and IPC.
        internal sealed class ActivityView
        {
            public string Account { get; set; }
            public string Kind { get; set; }
            public string Phase { get; set; }
            public string GameName { get; set; }
            public string Detail { get; set; }
            public long Observed { get; set; }
            public long? Since { get; set; }
            public long? FarmWaitSince { get; set; }
            public bool AfterSamHandoff { get; set; }
        }

        private string ActivityViewPath => Path.Combine(root, "steam-activity.json");

        internal void PublishActivity(ActivityView view)
        {
            string temp = ActivityViewPath + "." + Guid.NewGuid().ToString("N");
            try
            {
                Directory.CreateDirectory(root);
                File.WriteAllText(temp, new JavaScriptSerializer().Serialize(view), new UTF8Encoding(false));
                if (File.Exists(ActivityViewPath)) File.Replace(temp, ActivityViewPath, null);
                else File.Move(temp, ActivityViewPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { Debug.WriteLine("Steam activity publication: " + ex.GetType().Name); }
            finally
            {
                try { File.Delete(temp); }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
            }
        }

        internal ActivityView ReadActivity(string account, long now)
        {
            try
            {
                using (var stream = new FileStream(ActivityViewPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var reader = new StreamReader(stream))
                {
                    var view = new JavaScriptSerializer().Deserialize<ActivityView>(reader.ReadToEnd());
                    return view?.Account == account && view.Observed <= now && now - view.Observed <= 12000 ? view : null;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is InvalidOperationException)
            { return null; }
        }

        internal static ActivityView BuildActivity(string account, AuthPrompt bot, bool runningAsf, bool steamClientConnected,
            bool? internet, bool samActive, string switching, long observed, ActivityView previous)
        {
            string phase = internet == false && (steamClientConnected || runningAsf || samActive) ? "offline"
                : (samActive ? "sam"
                : !bot.Available ? (runningAsf && bot.Ipc != null ? "error" : steamClientConnected ? "idle" : "disconnected")
                : bot.Steam == "Connected" && bot.Farm == "Farming" ? "farm"
                : bot.Steam == "Connected" && bot.Farm == "Paused" ? "paused"
                : bot.Steam == "Connected" && bot.IsPlayingPossible == false ? "occupied"
                : bot.Steam == "Connected" && bot.PreparingFarm ? "preparing"
                : bot.Steam == "Connected" ? "connected"
                : bot.Steam == "Disconnected" && bot.KeepRunning == true
                    ? (previous?.Kind == "farm" || previous?.Kind == "occupied" || previous?.Kind == "connected" || previous?.Kind == "paused"
                        ? "lost" : "reconnecting")
                : runningAsf && bot.Steam == "Unknown" ? "checking"
                : steamClientConnected ? "idle" : "disconnected");
            bool sameAccount = previous?.Account == account && previous != null;
            bool handoffCanContinue = phase != "farm" && phase != "paused" && phase != "disconnected" && phase != "error" &&
                !(bot.Steam == "Disconnected" && bot.KeepRunning == false);
            bool afterSamHandoff = handoffCanContinue && (switching == "toAsf" || sameAccount &&
                (previous.AfterSamHandoff || previous.Kind == "toAsf"));
            bool continueAsfSwitch = switching == null && afterSamHandoff &&
                phase != "farm" && phase != "paused" && phase != "disconnected" && phase != "error";
            string kind = switching ?? (continueAsfSwitch ? "toAsf" : phase);
            bool pendingFarm = kind == "occupied" || kind == "preparing";
            bool handoffPending = kind == "toAsf" && afterSamHandoff;
            bool timed = pendingFarm || kind == "toSam" || kind == "toAsf";
            return new ActivityView
            {
                Account = account, Kind = kind, Phase = phase, Observed = observed,
                Since = timed ? (sameAccount && previous.Kind == kind ? previous.Since ?? observed : observed) : (long?)null,
                // Cancel the same start if the release and preparation snapshots straddle a click.
                FarmWaitSince = pendingFarm || handoffPending ? (sameAccount ? previous.FarmWaitSince ?? observed : observed) : (long?)null,
                AfterSamHandoff = afterSamHandoff
            };
        }

        internal async Task<long?> GetSamSwitchStartedAsync(string account, CancellationToken token)
        {
            if (string.IsNullOrEmpty(account)) return null;
            var journal = new FileTransitionJournal(Path.Combine(root, "asf-transitions"));
            if (!journal.IsBusy(account)) return null;
            try
            {
                var record = await journal.ReadAsync(account, token);
                return record?.Stage == "Stopping" || record?.Stage == "Stopped"
                    ? new DateTimeOffset(record.StartedUtc).ToUnixTimeMilliseconds() : (long?)null;
            }
            catch (InvalidDataException) { return null; }
        }

        internal async Task<bool> HasInterruptedTransitionAsync(string account, CancellationToken token)
        {
            if (string.IsNullOrEmpty(account) || account == "0") return false;
            var journal = new FileTransitionJournal(Path.Combine(root, "asf-transitions"));
            if (journal.IsBusy(account)) return false;
            try
            {
                var record = await journal.ReadAsync(account, token).ConfigureAwait(false);
                return record != null && record.Stage != "Completed" && record.RecoveryState != "Reconciled";
            }
            catch (InvalidDataException) { return true; }
        }

        private AuthPrompt UpdateAuthPrompt(Settings settings, string bot, BotSnapshot snapshot, int acceptedType = 0)
        {
            lock (inputSync)
            {
                string scope = settings.Address + "|" + settings.ExecutablePath + "|" + bot;
                if (scope != inputScope)
                {
                    inputScope = scope;
                    authAttempt = default;
                    startUnresolved = false;
                    pendingInput = 0;
                    inputAccepted = false;
                }
                if (snapshot?.SteamConnection == SteamConnectionState.Connected)
                {
                    startUnresolved = false;
                    authAttempt = default;
                    pendingInput = 0;
                    inputAccepted = false;
                }
                else if (acceptedType != 0)
                {
                    int pendingInputBeforeAcceptance = pendingInput;
                    pendingInput = 0;
                    inputAccepted = true;
                    acceptedInputType = pendingInputBeforeAcceptance;
                    acceptedDeviceAnswer = acceptedType == 7;
                }
                else if (inputAccepted && acceptedDeviceAnswer && snapshot?.KeepRunning == false &&
                    snapshot.SteamConnection == SteamConnectionState.Disconnected && (snapshot.RequiredInput == null || snapshot.RequiredInput == 0 || snapshot.RequiredInput == 7))
                {
                    pendingInput = 7;
                    inputAccepted = false;
                }
                else if (snapshot?.RequiredInput is int type && type != 0 && (!inputAccepted || type != acceptedInputType))
                {
                    pendingInput = type;
                    inputAccepted = false;
                }

                bool stopped = snapshot?.KeepRunning == false && snapshot.SteamConnection == SteamConnectionState.Disconnected;
                bool canContinue = stopped && inputAccepted && !acceptedDeviceAnswer;
                return new AuthPrompt { Type = pendingInput, Available = snapshot != null,
                    Steam = snapshot?.SteamConnection.ToString(), Farm = snapshot?.Farm.ToString(),
                    IsPlayingPossible = snapshot?.IsPlayingPossible, PreparingFarm = snapshot?.IsPreparingToFarm == true,
                    KeepRunning = snapshot?.KeepRunning,
                    Stopped = stopped, CanStart = stopped && pendingInput == 0 && (!startUnresolved || canContinue),
                    CanConfirmDevice = pendingInput == 7 && snapshot?.RequiredInput == 7 &&
                        snapshot.KeepRunning == true && snapshot.SteamConnection == SteamConnectionState.Disconnected,
                    ContinueAvailable = canContinue };
            }
        }

        internal async Task<AuthPrompt> GetAuthPromptAsync(Settings settings, string key, CancellationToken token,
            Func<bool> isCurrent = null)
        {
            if (!settings.Enabled || !settings.Bindings.TryGetValue(key, out string bot)) return new AuthPrompt();
            using (var probe = createClient(settings))
            {
                // Stay on the caller's dispatcher while validating the view generation and applying the result.
                await backgroundProbe.WaitAsync(token);
                BotReadResult read;
                try
                {
                    if (isCurrent != null && !isCurrent()) return null;
                    read = await probe.GetBotSnapshotAsync(bot, token);
                }
                finally { backgroundProbe.Release(); }
                TraceAuthPrompt(read);
                if (isCurrent != null && !isCurrent()) return null;
                var prompt = ObserveAuthPrompt(settings, bot, read.Snapshot);
                if (read.Snapshot?.SteamConnection == SteamConnectionState.Connected &&
                    ulong.TryParse(key, out ulong expectedAccount) && read.Snapshot.SteamId == expectedAccount)
                {
                    prompt.GamesToFarm = read.Snapshot.GamesToFarm;
                    prompt.CurrentGamesFarming = read.Snapshot.CurrentGamesFarming;
                    prompt.EstimatedFarmSeconds = read.Snapshot.EstimatedFarmSeconds;
                }
                prompt.Ipc = read.Status + (read.HttpStatusCode >= 400 ? " (HTTP " + read.HttpStatusCode + ")" : "");
                if (!prompt.Available)
                {
                    GetAsfProcessStatus();
                    lock (processSync) prompt.Exit = lastAsfExit;
                }
                return prompt;
            }
        }

        private AuthPrompt ObserveAuthPrompt(Settings settings, string bot, BotSnapshot snapshot)
        {
            var prompt = UpdateAuthPrompt(settings, bot, snapshot);
            if (prompt.Type != 0 || prompt.ContinueAvailable || snapshot?.KeepRunning != false ||
                snapshot.SteamConnection != SteamConnectionState.Disconnected) return prompt;

            DateTimeOffset attempt;
            lock (inputSync) attempt = authAttempt;
            if (attempt == default) return prompt;
            string reason;
            lock (processSync)
            {
                if (ownedAsfProcess == null || ownedAsfProcess.HasExited || attempt < ownedAsfStarted ||
                    !string.Equals(launchReport?.WorkingDirectory, ResolveLaunchPaths(settings.ExecutablePath).Home,
                        StringComparison.OrdinalIgnoreCase)) return prompt;
                reason = AsfIpcReadClient.FindRecentLoginError(ReadLaunchLog(ownedAsfHome), bot, attempt,
                    DateTimeOffset.UtcNow, ownedAsfPid);
            }
            // Only infer a type when ASF identifies it explicitly. An untyped input error is not enough.
            lock (inputSync)
            {
                if (authAttempt == attempt && !inputAccepted && pendingInput == 0)
                {
                    if (reason == "TwoFactorCodeMissingOrInvalid" || reason == "TwoFactorCodeMismatch") pendingInput = 5;
                    if (reason == "SteamGuardCodeMissingOrInvalid" || reason == "InvalidLoginAuthCode") pendingInput = 3;
                }
                prompt.Type = pendingInput;
                if (pendingInput != 0) prompt.CanStart = false;
                prompt.LoginError = reason;
            }
            return prompt;
        }

        internal async Task<string> SubmitBotInputAsync(Settings settings, string botName, int inputType,
            string value, CancellationToken token)
        {
            bool acquired = false;
            try
            {
                await processCommand.WaitAsync(token).ConfigureAwait(false);
                acquired = true;
                return await SubmitBotInputCoreAsync(settings, botName, inputType, value, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                App.LogAsfFlow("auth-input-result", "submit", "cancelled",
                    inputKind: inputType == 3 ? "email-code" : inputType == 5 ? "mobile-code" : inputType == 7 ? "device-confirmation" : "other");
                throw;
            }
            catch
            {
                App.LogAsfFlow("auth-input-result", "submit", "failed",
                    inputKind: inputType == 3 ? "email-code" : inputType == 5 ? "mobile-code" : inputType == 7 ? "device-confirmation" : "other");
                throw;
            }
            finally { if (acquired) processCommand.Release(); }
        }

        private async Task<string> SubmitBotInputCoreAsync(Settings settings, string botName, int inputType,
            string value, CancellationToken token)
        {
            string inputKind = inputType == 3 ? "email-code" : inputType == 5 ? "mobile-code" :
                inputType == 7 ? "device-confirmation" : "other";
            App.LogAsfFlow("auth-input-submit", "submit", "started", inputKind: inputKind);
            botName = AccountBindingRegistry.ValidateBotName(botName);
            if (inputType != 3 && inputType != 5 && inputType != 7) return "Неподдерживаемый тип ввода Steam Guard.";
            if (string.IsNullOrWhiteSpace(value) || value.Length > 32 || (inputType == 7 && value != "Y" && value != "N"))
                return "Проверьте значение для Steam Guard.";
            using (OpenSession())
            using (var probe = createClient(settings))
            {
                var read = await probe.GetBotSnapshotAsync(botName, token).ConfigureAwait(false);
                TraceBotRead("bot-read", "submit", read);
                var prompt = ObserveAuthPrompt(settings, botName, read.Snapshot);
                if (AnyAsfProcessRunning() && !IsExpectedAsfRunning(ResolveLaunchPaths(settings.ExecutablePath).Executable))
                    return "Подтвердите работу ASF из текущей сборки перед передачей ввода.";
                if (!CanSubmitPrompt(prompt, inputType))
                {
                    App.LogAsfFlow("auth-input-result", "submit", "rejected", read.Status.ToString(), read.HttpStatusCode,
                        read.Snapshot?.SteamConnection.ToString(), read.Snapshot?.Farm.ToString(), read.Snapshot?.KeepRunning,
                        read.Snapshot?.RequiredInput, inputKind: inputKind);
                    return "Запрос Steam Guard изменился. Обновите статус.";
                }
                using (var http = CreateIpcHttp(settings))
                using (var request = new HttpRequestMessage(HttpMethod.Post,
                    new Uri(http.BaseAddress, "Api/Bot/" + Uri.EscapeDataString(botName) + "/Input")))
                {
                    request.Content = new StringContent(new JavaScriptSerializer().Serialize(new { Type = inputType, Value = value.Trim() }), Encoding.UTF8, "application/json");
                    using (var response = await http.SendAsync(request, token).ConfigureAwait(false))
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            App.LogAsfFlow("auth-input-result", "submit", "rejected", httpStatus: (int)response.StatusCode,
                                inputKind: inputKind);
                            return "ASF отклонил код подтверждения (HTTP " + (int)response.StatusCode + ").";
                        }
                        string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        var envelope = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                        if (envelope == null || !(envelope.TryGetValue("Success", out object success) && success is bool && (bool)success))
                        {
                            App.LogAsfFlow("auth-input-result", "submit", "rejected", httpStatus: (int)response.StatusCode,
                                inputKind: inputKind);
                            return "ASF не подтвердил код. Проверьте код и повторите попытку.";
                        }
                        UpdateAuthPrompt(settings, botName, read.Snapshot, acceptedType: inputType);
                        App.LogAsfFlow("auth-input-result", "submit", "accepted", httpStatus: (int)response.StatusCode,
                            steamState: read.Snapshot?.SteamConnection.ToString(), farmState: read.Snapshot?.Farm.ToString(),
                            keepRunning: read.Snapshot?.KeepRunning, requiredInput: read.Snapshot?.RequiredInput,
                            inputKind: inputKind);
                        return inputType == 7
                            ? "Ответ передан ASF. Ожидаем результат входа."
                            : "ASF принял код Steam Guard. Если бот остановлен, нажмите «Продолжить вход».";
                    }
                }
            }
        }

        internal static bool CanSubmitPrompt(AuthPrompt prompt, int type) =>
            prompt.Available && (type == 7 ? prompt.CanConfirmDevice :
                prompt.Type == type || (type == 5 && prompt.Type == 7 && prompt.Stopped));

        private static string ValidateAccountKey(string key)
        {
            if (!ulong.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value) || value == 0)
                throw new ArgumentException("Invalid Steam account key.");
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static HttpClient CreateIpcHttp(Settings settings)
        {
            Uri address;
            if (!Uri.TryCreate(settings.Address, UriKind.Absolute, out address) || !address.IsLoopback ||
                (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps) ||
                address.UserInfo.Length != 0 || address.Query.Length != 0 || address.Fragment.Length != 0)
                throw new InvalidOperationException("Invalid local ASF IPC address.");
            var builder = new UriBuilder(address);
            if (!builder.Path.EndsWith("/", StringComparison.Ordinal)) builder.Path += "/";
            var http = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false, UseCookies = false })
                { BaseAddress = builder.Uri, Timeout = TimeSpan.FromSeconds(8) };
            string password = settings.GetPassword();
            if (!string.IsNullOrEmpty(password)) http.DefaultRequestHeaders.Add("Authentication", password);
            return http;
        }

        private static async Task<bool> WaitForHealthAsync(HttpClient http, CancellationToken token, TimeSpan timeout)
        {
            var end = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < end)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    using (var response = await http.GetAsync(new Uri(http.BaseAddress, "HealthCheck"), token).ConfigureAwait(false))
                        if (response.IsSuccessStatusCode) return true;
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested) { }
                catch (HttpRequestException) { }
                await Task.Delay(500, token).ConfigureAwait(false);
            }
            return false;
        }

        private static async Task<bool> IsHealthReadyAsync(HttpClient http, CancellationToken token)
        {
            try
            {
                using (var response = await http.GetAsync(new Uri(http.BaseAddress, "HealthCheck"), token).ConfigureAwait(false))
                    return response.IsSuccessStatusCode;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (HttpRequestException) { return false; }
            catch (TaskCanceledException) { return false; }
        }

        private static async Task<string> PostForResultAsync(HttpClient http, string path, object payload, CancellationToken token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, new Uri(http.BaseAddress, path)))
            {
                if (payload != null)
                    request.Content = new StringContent(new JavaScriptSerializer().Serialize(payload), Encoding.UTF8, "application/json");
                using (var response = await http.SendAsync(request, token).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) throw new InvalidOperationException("ASF HTTP error.");
                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var envelope = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                    if (envelope == null || !(envelope.TryGetValue("Success", out object success) && success is bool && (bool)success))
                        throw new InvalidOperationException("ASF request failed.");
                    return envelope.TryGetValue("Result", out object result) ? result as string : null;
                }
            }
        }

        internal async Task<ActivityResult> ReconcileAsync(string key, CancellationToken token)
        {
            using (OpenSession())
            {
                var saved = Load();
                return await WithCoordinatorAsync(saved, c => c.ReconcileAsync(key, token), token);
            }
        }

        private async Task<ActivityResult> WithCoordinatorAsync(Settings settings,
            Func<SteamActivityCoordinator, Task<ActivityResult>> run, CancellationToken token)
        {
            if (!await operationGate.WaitAsync(0, token).ConfigureAwait(false)) return ActivityResult.Busy;
            try
            {
                if (disposed) throw new ObjectDisposedException(nameof(AsfIntegration));
                if (client == null || activeConfiguration == null || !SettingsMatch(activeConfiguration, settings))
                {
                    ResetClient();
                    client = createClient(settings);
                    coordinator = new SteamActivityCoordinator(settings.Registry(), new AsfBotControl(client),
                        new FileTransitionJournal(Path.Combine(root, "asf-transitions")));
                    activeConfiguration = new Settings
                    {
                        Enabled = settings.Enabled,
                        Address = settings.Address,
                        ExecutablePath = settings.ExecutablePath,
                        ProtectedPassword = settings.ProtectedPassword,
                        LeaveRunningOnSamClose = settings.LeaveRunningOnSamClose,
                        Bindings = new Dictionary<string, string>(settings.Bindings)
                    };
                }
                return await run(coordinator).ConfigureAwait(false);
            }
            finally { operationGate.Release(); }
        }

        public void Dispose()
        {
            operationGate.Wait();
            try
            {
                disposed = true;
                ResetClient();
                // Release SAM's process handle without terminating ASF; the close policy is explicit.
                lock (processSync) { ownedAsfProcess?.Dispose(); ownedAsfProcess = null; }
            }
            finally { operationGate.Release(); }
        }

        private void ResetClient()
        {
            client?.Dispose();
            client = null;
            coordinator = null;
            activeConfiguration = null;
        }
    }
}
