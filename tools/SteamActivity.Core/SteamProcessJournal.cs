using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Web.Script.Serialization;

namespace Sam.SteamActivity
{
    public sealed class SteamProcessIdentity
    {
        public ulong Account { get; set; }
        public int Pid { get; set; }
        public long StartedTicks { get; set; }
        public SteamActivityKind Kind { get; set; }
    }

    // The journal only remembers what to verify. A matching live process and account
    // marker are both required before it can be displayed or signalled.
    public sealed class SteamProcessJournal
    {
        private readonly string directory;
        public SteamProcessJournal(string root) { directory = Path.Combine(root, "steam-processes"); }

        private string Location(SteamProcessIdentity entry) => Path.Combine(directory,
            entry.Pid.ToString(System.Globalization.CultureInfo.InvariantCulture) + "-" +
            entry.StartedTicks.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".session");

        public void Record(SteamProcessIdentity entry)
        {
            Directory.CreateDirectory(directory);
            string path = Location(entry);
            string temp = path + ".tmp";
            try
            {
                File.WriteAllText(temp, new JavaScriptSerializer().Serialize(entry));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally { File.Delete(temp); }
        }

        public void Remove(SteamProcessIdentity entry) => File.Delete(Location(entry));

        public static bool IsLive(SteamProcessIdentity entry, Func<SteamActivityKind, string, bool> trustedImage)
        {
            if (entry == null || entry.Pid <= 0 || entry.StartedTicks <= 0 || entry.Account == 0 ||
                (entry.Kind != SteamActivityKind.GameTime && entry.Kind != SteamActivityKind.Scheduler &&
                 entry.Kind != SteamActivityKind.Achievements)) return false;
            try
            {
                using (var process = Process.GetProcessById(entry.Pid))
                {
                    if (process.HasExited || process.StartTime.ToUniversalTime().Ticks != entry.StartedTicks ||
                        !trustedImage(entry.Kind, process.MainModule?.FileName)) return false;
                    string key = entry.Account.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    return SteamActivitySwitchSignal.HasGameProcess(key, entry.Pid, entry.StartedTicks) &&
                        (entry.Kind != SteamActivityKind.GameTime ||
                         SteamActivitySwitchSignal.HasGameTimeProcess(key, entry.Pid, entry.StartedTicks));
                }
            }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
        }

        public List<SteamProcessIdentity> Recover(ulong account, Func<SteamActivityKind, string, bool> trustedImage)
        {
            var live = new List<SteamProcessIdentity>();
            if (!Directory.Exists(directory)) return live;
            foreach (string path in Directory.EnumerateFiles(directory, "*.session"))
            {
                try
                {
                    SteamProcessIdentity entry = null;
                    if (new FileInfo(path).Length <= 1024)
                    {
                        try { entry = new JavaScriptSerializer().Deserialize<SteamProcessIdentity>(File.ReadAllText(path)); }
                        catch (ArgumentException) { }
                        catch (InvalidOperationException) { }
                    }
                    if (entry == null || !string.Equals(path, Location(entry), StringComparison.OrdinalIgnoreCase) ||
                        !IsLive(entry, trustedImage))
                        File.Delete(path);
                    else if (entry.Account == account)
                        live.Add(entry);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                catch (System.ComponentModel.Win32Exception) { }
            }
            return live;
        }
    }
}
