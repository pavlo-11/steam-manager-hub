using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AsfIpcProbe
{
    internal enum TransitionStage { Prepared, StopSent, StartSent, LeaseActive, LeaseReleased, RestoringConnection, RestoringFarmPause, Restored }
    internal enum JournalRecoveryState { Pending, AwaitingIpc, Restoring, Conflict, Restored }

    internal sealed class TransitionJournalEntry
    {
        public int FormatVersion { get; set; } = 1;
        public string AccountKey { get; set; }
        public string AsfBotName { get; set; }
        public bool OriginalConnected { get; set; }
        public bool OriginalPaused { get; set; }
        public ActivityEngine TargetEngine { get; set; }
        public TransitionStage Stage { get; set; }
        public DateTime StartedAtUtc { get; set; }
        public string LastConfirmation { get; set; }
        public JournalRecoveryState RecoveryState { get; set; }
    }

    internal interface ITransitionJournal
    {
        Task<TransitionJournalEntry> ReadAsync(string accountKey, string botName, CancellationToken token);
        Task WriteAsync(TransitionJournalEntry entry, CancellationToken token);
        Task DeleteAsync(string accountKey, CancellationToken token);
    }

    internal sealed class FileTransitionJournal : ITransitionJournal
    {
        private readonly string _directory;
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer { MaxJsonLength = 128 * 1024 };

        public FileTransitionJournal(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Journal directory is required.", nameof(directory));
            _directory = Path.GetFullPath(directory);
        }

        public Task<TransitionJournalEntry> ReadAsync(string accountKey, string botName, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string path = GetPath(accountKey);
            if (!File.Exists(path)) return Task.FromResult<TransitionJournalEntry>(null);
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                TransitionJournalEntry entry = _serializer.Deserialize<TransitionJournalEntry>(json);
                ValidateEntry(entry, accountKey, botName);
                return Task.FromResult(entry);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is FormatException || ex is InvalidDataException)
            { throw new InvalidDataException("Transition journal is corrupt or incomplete.", ex); }
        }

        public Task WriteAsync(TransitionJournalEntry entry, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (entry == null) throw new ArgumentNullException(nameof(entry));
            ValidateEntry(entry, entry.AccountKey, entry.AsfBotName);
            Directory.CreateDirectory(_directory);
            string target = GetPath(entry.AccountKey);
            string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            byte[] bytes = new UTF8Encoding(false).GetBytes(_serializer.Serialize(entry));
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                token.ThrowIfCancellationRequested();
                if (File.Exists(target)) File.Replace(temp, target, null);
                else File.Move(temp, target);
                return Task.CompletedTask;
            }
            finally { try { if (File.Exists(temp)) File.Delete(temp); } catch { } }
        }

        public Task DeleteAsync(string accountKey, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string path = GetPath(accountKey);
            if (File.Exists(path)) File.Delete(path);
            return Task.CompletedTask;
        }

        private string GetPath(string accountKey)
        {
            InProcessSteamSessionLockProvider.ValidateAccountKey(accountKey);
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(accountKey.Trim().ToUpperInvariant()));
            var name = new StringBuilder(hash.Length * 2);
            foreach (byte value in hash) name.Append(value.ToString("x2"));
            return Path.Combine(_directory, "transition_" + name + ".json");
        }

        internal static void ValidateEntry(TransitionJournalEntry entry, string accountKey, string botName)
        {
            if (entry == null || entry.FormatVersion != 1 || string.IsNullOrWhiteSpace(entry.AccountKey) ||
                !string.Equals(entry.AccountKey, accountKey, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(entry.AsfBotName) || !string.Equals(entry.AsfBotName, botName, StringComparison.OrdinalIgnoreCase) ||
                !Enum.IsDefined(typeof(ActivityEngine), entry.TargetEngine) || !Enum.IsDefined(typeof(TransitionStage), entry.Stage) ||
                !Enum.IsDefined(typeof(JournalRecoveryState), entry.RecoveryState) || entry.StartedAtUtc == DateTime.MinValue ||
                entry.StartedAtUtc.Kind != DateTimeKind.Utc || entry.LastConfirmation == null || entry.LastConfirmation.Length > 64)
                throw new InvalidDataException("Transition journal is missing required fields or belongs to another account/bot.");
        }
    }
}
