using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace SamModernScheduler1111
{
    public partial class App : Application
    {
        private static readonly object SteamDiagnosticSync = new object();
        private static readonly string SteamDiagnosticBuildId = typeof(App).Assembly.ManifestModule.ModuleVersionId.ToString("N");

        public static string AppLocalDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SamModernScheduler");

        public static void LogError(string context, Exception ex)
        {
            string stage = (context ?? "unknown").Split(' ')[0];
            if (!System.Text.RegularExpressions.Regex.IsMatch(stage, "^[a-zA-Z0-9_]{1,64}$")) stage = "other";
            LogSteamDiagnostic(0, "error stage=" + stage + " type=" + ex.GetType().Name +
                " code=0x" + ex.HResult.ToString("X8"));
        }

        private static void AppendDiagnostic(string path, string line)
        {
            if (File.Exists(path) && new FileInfo(path).Length >= 2 * 1024 * 1024)
            {
                if (File.Exists(path + ".previous")) File.Replace(path, path + ".previous", null);
                else File.Move(path, path + ".previous");
            }
            File.AppendAllText(path, line, new UTF8Encoding(false));
        }

        public static void LogSteamDiagnostic(uint appId, string message)
        {
            try
            {
                string directory = Path.Combine(AppLocalDir, "diagnostics");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "steam-stats.log");
                using (var process = Process.GetCurrentProcess())
                {
                    string line = DateTimeOffset.UtcNow.ToString("O") +
                        " build=" + SteamDiagnosticBuildId +
                        " pid=" + process.Id.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                        " process=" + process.ProcessName +
                        " appid=" + appId.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                        " " + message + Environment.NewLine;
                    lock (SteamDiagnosticSync)
                    {
                        AppendDiagnostic(path, line);
                        if (appId == 0 && (message.StartsWith("library-", StringComparison.Ordinal) ||
                            message.StartsWith("asf-setup ", StringComparison.Ordinal) ||
                            message.StartsWith("asf-flow ", StringComparison.Ordinal) ||
                            message.StartsWith("error stage=", StringComparison.Ordinal)))
                        {
                            string report = DateTime.UtcNow.ToString("O") + " version=" +
                                typeof(App).Assembly.GetName().Version + " build=" + SteamDiagnosticBuildId +
                                " " + message + Environment.NewLine;
                            AppendDiagnostic(Path.Combine(directory, "support.log"), report);
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Steam diagnostic log: " + ex.GetType().Name); }
        }

        // ASF flow diagnostics deliberately accept only low-risk, structured values.
        // Never pass usernames, account IDs, bot names, passwords, codes, tokens,
        // HTTP headers, request bodies, response bodies, or exception messages here.
        public static void LogAsfFlow(string stage, string operation = null, string outcome = null,
            string readStatus = null, int? httpStatus = null, string steamState = null,
            string farmState = null, bool? keepRunning = null, int? requiredInput = null,
            long? elapsedMilliseconds = null, string inputKind = null)
        {
            try
            {
                string message = "asf-flow stage=" + Allowed(stage,
                    "request-received", "request-finished", "control-queued", "control-entered", "control-finished",
                    "bot-read", "control-dispatch", "control-result", "auth-prompt", "auth-input-submit",
                    "auth-input-result", "farm-switch", "account-reservation", "poll", "process-ready",
                    "process-exit", "snapshot-error", "request-error", "http-response", "command-send",
                    "command-acknowledged", "command-entered", "command-timeout", "command-finished",
                    "command-queued", "start-preflight-ready", "start-preflight-rejected", "state-poll",
                    "state-unknown", "guard-input-required", "switch-wait", "switch-acquired",
                    "switch-unavailable", "account-lock-wait", "account-lock-acquired", "control-exception",
                    "process-start-request", "process-started", "process-ready", "process-exit");
                if (operation != null) message += " operation=" + Allowed(operation, "start", "resume", "pause", "stop", "cancel", "submit", "create", "save", "check", "load", "other");
                if (outcome != null) message += " outcome=" + Allowed(outcome,
                    "started", "completed", "accepted", "rejected", "confirmed", "timeout", "failed", "unknown",
                    "waiting", "cancelled", "busy", "ready", "unavailable", "success", "error", "other");
                if (readStatus != null) message += " read=" + Allowed(readStatus, "Success", "Timeout", "Unavailable", "HttpError", "InvalidResponse", "NotFound", "Unknown");
                if (httpStatus.HasValue && httpStatus.Value >= 100 && httpStatus.Value <= 599) message += " http=" + httpStatus.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (steamState != null) message += " steam=" + Allowed(steamState, "Connected", "Disconnected", "Unknown");
                if (farmState != null) message += " farm=" + Allowed(farmState, "Farming", "Paused", "Idle", "Unknown");
                if (keepRunning.HasValue) message += " keepRunning=" + (keepRunning.Value ? "true" : "false");
                if (requiredInput.HasValue) message += " requiredInput=" + (requiredInput.Value == 0 || requiredInput.Value == 3 || requiredInput.Value == 5 || requiredInput.Value == 7
                    ? requiredInput.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "other");
                if (elapsedMilliseconds.HasValue && elapsedMilliseconds.Value >= 0 && elapsedMilliseconds.Value <= 86400000)
                    message += " elapsedMs=" + elapsedMilliseconds.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (inputKind != null) message += " inputKind=" + Allowed(inputKind, "email-code", "mobile-code", "device-confirmation", "other");
                LogSteamDiagnostic(0, message);
            }
            catch (Exception ex) { Debug.WriteLine("ASF flow diagnostic: " + ex.GetType().Name); }
        }

        private static string Allowed(string value, params string[] allowed)
        {
            if (value == null) return "other";
            foreach (string item in allowed)
                if (string.Equals(value, item, StringComparison.Ordinal)) return item;
            return "other";
        }
    }
}
