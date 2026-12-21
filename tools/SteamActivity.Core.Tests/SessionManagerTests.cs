using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        private static void SessionManagerTests()
        {
            Run("Steam matrix permits passive reads and requires approval for conflicting contexts", () =>
            {
                foreach (SteamActivityKind activity in Enum.GetValues(typeof(SteamActivityKind)))
                    Assert(SteamSessionPolicy.Evaluate(activity, SteamActivityKind.PassiveRead) == SteamAdmission.Allow, "passive read blocked");
                Assert(SteamSessionPolicy.Evaluate(SteamActivityKind.GameTime, SteamActivityKind.GameTime, true) == SteamAdmission.Allow, "group join blocked");
                Assert(SteamSessionPolicy.Evaluate(SteamActivityKind.GameTime, SteamActivityKind.GameTime) == SteamAdmission.Busy, "unrelated group joined");
                Assert(SteamSessionPolicy.Evaluate(SteamActivityKind.Scheduler, SteamActivityKind.GameTime) == SteamAdmission.ConfirmRelease, "missing scheduler confirmation");
                Assert(SteamSessionPolicy.Evaluate(SteamActivityKind.Asf, SteamActivityKind.Achievements) == SteamAdmission.CheckBot, "ASF not checked");
                Assert(SteamSwitchPreflight.RequiresConfirmation(true, true, false, true, true), "old approval covered a new process");
            });
            Run("Unbound SAM uses the same account reservation and honours cancellation", () =>
            {
                string key = Guid.NewGuid().ToString("N");
                using (var lease = new WindowsReservationProvider().AcquireAsync(key, CancellationToken.None).GetAwaiter().GetResult())
                {
                    var result = SteamActivityCoordinator.RunIndependentAsync(key,
                        _ => throw new InvalidOperationException("ran while reserved"), CancellationToken.None).GetAwaiter().GetResult();
                    Assert(result == ActivityResult.Busy, "independent SAM bypassed the existing reservation");
                    using (var cancel = new CancellationTokenSource())
                    {
                        cancel.Cancel();
                        Throws<OperationCanceledException>(() => SteamActivityCoordinator.RunIndependentAsync(key,
                            _ => throw new InvalidOperationException("ran after cancellation"), cancel.Token).GetAwaiter().GetResult());
                    }
                }
                Assert(SteamActivityCoordinator.RunIndependentAsync(key, _ => Task.CompletedTask, CancellationToken.None)
                    .GetAwaiter().GetResult() == ActivityResult.Completed, "reservation did not release");
            });
            Run("Steam process recovery requires PID, start time, trusted executable and account marker", () =>
            {
                string root = Path.Combine(Path.GetTempPath(), "sam-session-" + Guid.NewGuid().ToString("N"));
                var journal = new SteamProcessJournal(root);
                try
                {
                    using (var process = Process.GetCurrentProcess())
                    {
                        var entry = new SteamProcessIdentity { Account = 123, Pid = process.Id,
                            StartedTicks = process.StartTime.ToUniversalTime().Ticks, Kind = SteamActivityKind.GameTime };
                        string image = process.MainModule.FileName;
                        Func<SteamActivityKind, string, bool> trusted = (_, path) => path == image;
                        using (SteamActivitySwitchSignal.TrackGameProcess("123", entry.Pid, entry.StartedTicks))
                        using (SteamActivitySwitchSignal.TrackGameTimeProcess("123", entry.Pid, entry.StartedTicks))
                        {
                            journal.Record(entry);
                            var stale = new SteamProcessIdentity { Account = 123, Pid = process.Id,
                                StartedTicks = entry.StartedTicks - 1, Kind = SteamActivityKind.GameTime };
                            journal.Record(stale);
                            Assert(journal.Recover(999, trusted).Count == 0, "another account recovered");
                            Assert(journal.Recover(123, trusted).Count == 1, "verified process not recovered");
                            Assert(Directory.GetFiles(Path.Combine(root, "steam-processes"), "*.session").Length == 1, "stale PID record not removed");
                            Assert(!SteamProcessJournal.IsLive(entry, (_, __) => false), "untrusted executable accepted");
                        }
                        Assert(journal.Recover(123, trusted).Count == 0, "process without live marker recovered");
                    }
                }
                finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
            });
        }
    }
}
