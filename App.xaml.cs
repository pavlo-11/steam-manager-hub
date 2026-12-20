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
        private const string SteamDiagnosticBuildId = "SAM-Recovered-SteamOpen-20261220-A";

        public static string AppLocalDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SamModernScheduler");

        public static void LogError(string context, Exception ex)
        {
            Debug.WriteLine($"{context}: {ex.Message}");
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
                        File.AppendAllText(path, line, new UTF8Encoding(false));
                }
            }
            catch (Exception ex) { Debug.WriteLine("Steam diagnostic log: " + ex.GetType().Name); }
        }
    }
}
