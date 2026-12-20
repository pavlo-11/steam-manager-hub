using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Sam.SteamActivity
{
    public sealed class FileTransitionJournal : ITransitionJournal
    {
        private readonly string root;
        public FileTransitionJournal(string directory)
        {
            root = Path.GetFullPath(directory);
            Directory.CreateDirectory(root);
        }

        private static string Digest(byte[] bytes)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
        }

        internal string Location(string key) => Path.Combine(root,
            Digest(Encoding.UTF8.GetBytes(key.Trim().ToUpperInvariant())) + ".json");

        // Serialize journal transactions before Stop. This does not grant a Steam lease.
        internal FileStream Begin(string key) =>
            new FileStream(Location(key) + ".guard", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

        public bool IsBusy(string key)
        {
            try { using (Begin(key)) return false; }
            catch (IOException ex) when ((ex.HResult & 65535) == 32) { return true; }
        }

        private static void Validate(TransitionRecord r, string key)
        {
            if (r == null || r.Version != 1 || string.IsNullOrWhiteSpace(key) ||
                !string.Equals(key, r.AccountKey, StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(r.BotName) || r.Target != ActivityEngine.Sam ||
                r.StartedUtc == default(DateTime) || r.StartedUtc.Kind != DateTimeKind.Utc ||
                !Enum.IsDefined(typeof(ConfirmationStatus), r.LastConfirmation) ||
                !(r.Stage == "Prepared" || r.Stage == "Stopping" || r.Stage == "Stopped" ||
                  r.Stage == "Active" || r.Stage == "RestoringConnection" ||
                  r.Stage == "RestoringFarmPause" || r.Stage == "Completed") ||
                (r.Stage == "Completed" ? r.RecoveryState != "Completed" :
                    r.RecoveryState != "Pending" && r.RecoveryState != "NeedsReview" &&
                    r.RecoveryState != "Reconciled" && r.RecoveryState != "Restoring"))
                throw new InvalidDataException();
        }

        public Task<TransitionRecord> ReadAsync(string key, CancellationToken token) => Task.Run(() =>
        {
            string data;
            try { data = File.ReadAllText(Location(key)); }
            catch (FileNotFoundException) { return null; }
            if (data.Length < 66 || data[64] != '\n') throw new InvalidDataException();
            string json = data.Substring(65);
            if (Digest(Encoding.UTF8.GetBytes(json)) != data.Substring(0, 64)) throw new InvalidDataException();
            try
            {
                var serializer = new JavaScriptSerializer();
                var record = serializer.Deserialize<TransitionRecord>(json);
                Validate(record, key);
                if (serializer.Serialize(record) != json) throw new InvalidDataException();
                return record;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException)
            { throw new InvalidDataException(); }
        }, token);

        public Task WriteAsync(TransitionRecord record, CancellationToken token)
        {
            Validate(record, record.AccountKey);
            string path = Location(record.AccountKey);
            string json = new JavaScriptSerializer().Serialize(record);
            byte[] data = Encoding.UTF8.GetBytes(Digest(Encoding.UTF8.GetBytes(json)) + "\n" + json);
            return Task.Run(() =>
            {
                string temp = Path.Combine(root, Path.GetRandomFileName() + ".tmp");
                bool created = false;
                try
                {
                    using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
                    {
                        created = true;
                        stream.Write(data, 0, data.Length);
                        stream.Flush(true);
                    }
                    token.ThrowIfCancellationRequested();
                    if (File.Exists(path)) File.Replace(temp, path, null);
                    else File.Move(temp, path);
                }
                finally { if (created) File.Delete(temp); }
            }, token);
        }

        public Task DeleteAsync(string key, CancellationToken token) => Task.Run(() => File.Delete(Location(key)), token);
    }
}
