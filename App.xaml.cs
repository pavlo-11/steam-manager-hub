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
    }
}
