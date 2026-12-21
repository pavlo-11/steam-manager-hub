using System;
using System.IO;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using AsfIpcProbe;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateMutex(IntPtr attributes, bool owned, string name);
        [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr handle, uint timeout);
        [DllImport("kernel32.dll")] static extern bool ReleaseMutex(IntPtr handle);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);

        static string Name(string key) => WindowsNamedMutexSteamSessionLockProvider.GetMutexNameForTest(key);

        static void Ready()
        {
            Console.WriteLine("OWNED");
            Console.Out.Flush();
            Environment.Exit(Console.ReadLine() == null ? 2 : 3);
        }

        static int Child(string[] args)
        {
            if (args[0] == "playtime-limit")
            {
                using (var worker = GameTimeControlChannel.Open(args[1]))
                {
                    int seconds = 0;
                    bool target = false;
                    return worker.Consume(ref seconds, ref target) && target && seconds == 86400 ? 0 : 5;
                }
            }
            if (args[0].StartsWith("journal-", StringComparison.Ordinal))
            {
                var stage = args[0].Substring("journal-".Length);
                var journal = new FileTransitionJournal(Path.Combine(Path.GetTempPath(), args[1]));
                journal.WriteAsync(new TransitionRecord
                {
                    AccountKey = args[1], BotName = "BotA", OriginalConnected = true,
                    Target = ActivityEngine.Sam, StartedUtc = DateTime.UtcNow,
                    Stage = stage, RecoveryState = stage == "Completed" ? "Completed" : "Pending"
                }, CancellationToken.None).GetAwaiter().GetResult();
                Ready();
                return 1;
            }
            if (args[0] == "session")
            {
                using (var client = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), new Mock()))
                    Session(args[1],client).RunSamAsync(args[1], t => { Ready(); return Task.CompletedTask; },
                        CancellationToken.None).GetAwaiter().GetResult();
                return 1;
            }
            if (args[0] == "native")
            {
                var h = CreateMutex(IntPtr.Zero, false, Name(args[1]));
                if (WaitForSingleObject(h, 3000) != 0) return 1;
                Ready();
            }
            using (var limit = new CancellationTokenSource(3000))
            using (var lease = new WindowsReservationProvider().AcquireAsync(args[1], limit.Token).GetAwaiter().GetResult())
                Ready();
            return 1;
        }

        static void Crash(string type, string target)
        {
            string key = Guid.NewGuid().ToString("N");
            using (var child = Process.Start(new ProcessStartInfo(typeof(Program).Assembly.Location, type + " " + key)
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardInput = true
            }))
            {
                try
                {
                    var ready = child.StandardOutput.ReadLineAsync();
                    Assert(ready.Wait(6000) && ready.Result == "OWNED", "child handshake");
                    using (var witness = Mutex.OpenExisting(Name(key)))
                    {
                        Assert(!witness.WaitOne(0), "double ownership");
                        using (var other = new Mutex(false, Name(key + "B")))
                        {
                            Assert(other.WaitOne(0), "independent account");
                            other.ReleaseMutex();
                        }
                        if (target == "closed") witness.Dispose();
                        child.Kill();
                        Assert(child.WaitForExit(5000), "exit");
                        if (target == "closed")
                        {
                            bool created;
                            using (new Mutex(false, Name(key), out created)) Assert(created, "object still exists");
                        }
                        else if (target == "native")
                        {
                            var h = CreateMutex(IntPtr.Zero, false, Name(key));
                            try
                            {
                                Assert(WaitForSingleObject(h, 2000) == 128, "WAIT_ABANDONED");
                                Assert(ReleaseMutex(h), "release");
                            }
                            finally { CloseHandle(h); }
                        }
                        else
                        {
                            using (var limit = new CancellationTokenSource(3000))
                            using (var lease = new WindowsReservationProvider().AcquireAsync(key, limit.Token).GetAwaiter().GetResult())
                                Assert(lease.WasAbandoned, "missing abandoned flag");
                        }
                        Assert(target == "closed" || witness.WaitOne(2000), "reacquire");
                        if (target != "closed") witness.ReleaseMutex();
                    }
                }
                finally { if (!child.HasExited) child.Kill(); }
            }
        }

        static SteamActivityCoordinator Session(string key, AsfIpcReadClient client)
        {
            var registry = new AccountBindingRegistry();
            registry.Add(key,"BotA");
            return new SteamActivityCoordinator(registry,new AsfBotControl(client),
                new FileTransitionJournal(Path.Combine(Path.GetTempPath(),key)));
        }

        static void ProcessTests()
        {
            foreach (var stage in new[] { "Prepared", "Stopping", "Stopped", "Completed" })
                Run("restart after persisted " + stage, () => CheckCrashBoundary(stage));
            Run("live child SAM lease, process crash, journal recovery", () =>
            {
                string key = Guid.NewGuid().ToString("N");
                using (var child = Process.Start(new ProcessStartInfo(typeof(Program).Assembly.Location, "session " + key)
                {
                    UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardInput = true
                }))
                using (var client = new AsfIpcReadClient(new Uri("http://localhost"),null,TimeSpan.FromSeconds(2),new Mock { Online = false }))
                {
                    try
                    {
                        var ready = child.StandardOutput.ReadLineAsync();
                        Assert(ready.Wait(6000) && ready.Result == "OWNED","child lease");
                        var coordinator = Session(key,client);
                        Assert(coordinator.RunSamAsync(key,t => Task.CompletedTask,CancellationToken.None).Result == ActivityResult.Busy,"concurrent lease");
                        Assert(new AsfBotControl(client).StartAsync("BotA",CancellationToken.None).Result.Confirmation == ConfirmationStatus.Failed,"concurrent control");
                        child.Kill();
                        Assert(child.WaitForExit(5000),"exit");
                        Assert(coordinator.RunSamAsync(key,t => throw new Exception("granted"),CancellationToken.None).Result == ActivityResult.RecoveryRequired,"recovery required");
                        Assert(coordinator.ReconcileAsync(key,CancellationToken.None).Result == ActivityResult.Completed,"manual recovery");
                        Assert(coordinator.RunSamAsync(key,t => Task.CompletedTask,CancellationToken.None).Result == ActivityResult.Completed,"recover");
                    }
                    finally
                    {
                        if (!child.HasExited) { child.Kill(); child.WaitForExit(); }
                        Directory.Delete(Path.Combine(Path.GetTempPath(),key),true);
                    }
                }
            });
            foreach (var from in new[] { "native", "managed" })
                foreach (var to in new[] { "native", "managed" })
                    Run(from + " -> " + to + " exclusion, independent key, crash and reacquire", () => Crash(from, to));
            Run("last handle closed creates new object", () => Crash("managed", "closed"));
            Run("Coordinator persists abandonment before permitting a retry", () =>
            {
                string key = Guid.NewGuid().ToString("N");
                string directory = Path.Combine(Path.GetTempPath(), key);
                try
                {
                    using (var witness = new Mutex(false, Name(key)))
                    using (var client = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2),
                        new Mock { Online = false }))
                    {
                        var owner = new Thread(() => witness.WaitOne());
                        owner.Start();
                        Assert(owner.Join(3000), "owner exited");
                        var coordinator = Session(key, client);
                        for (int i = 0; i < 2; i++)
                            Assert(coordinator.RunSamAsync(key, t => throw new Exception("granted"), CancellationToken.None)
                                .Result == ActivityResult.RecoveryRequired, "abandonment must persist");
                        Assert(coordinator.ReconcileAsync(key, CancellationToken.None).Result == ActivityResult.Completed, "manual recovery");
                    }
                }
                finally { Directory.Delete(directory, true); }
            });
            Run("owner thread exits without release", () =>
            {
                using (var m = new Mutex(false, Name(Guid.NewGuid().ToString())))
                {
                    var thread = new Thread(() => m.WaitOne());
                    thread.Start();
                    Assert(thread.Join(3000), "thread exit");
                    Throws<AbandonedMutexException>(() => m.WaitOne(2000));
                    m.ReleaseMutex();
                }
            });
        }

        private static void CheckCrashBoundary(string stage)
        {
            var key = Guid.NewGuid().ToString("N");
            string directory = Path.Combine(Path.GetTempPath(), key);
            using (var child = Process.Start(new ProcessStartInfo(typeof(Program).Assembly.Location, "journal-" + stage + " " + key)
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardInput = true
            }))
            {
                try
                {
                    var ready = child.StandardOutput.ReadLineAsync();
                    Assert(ready.Wait(6000) && ready.Result == "OWNED", "persisted");
                    child.Kill();
                    Assert(child.WaitForExit(5000), "exit");
                    var mock = new Mock { Online = stage == "Prepared" };
                    using (var client = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock))
                    {
                        var result = Session(key, client).RunSamAsync(key, t => Task.CompletedTask, CancellationToken.None).GetAwaiter().GetResult();
                        Assert(result == (stage == "Stopping" || stage == "Stopped" ? ActivityResult.RecoveryRequired : ActivityResult.Completed), stage);
                        Assert(mock.Posts == (stage == "Prepared" ? 2 : 0), "unexpected command on recovery");
                    }
                }
                finally
                {
                    if (!child.HasExited) { child.Kill(); child.WaitForExit(); }
                    Directory.Delete(directory, true);
                }
            }
        }
    }
}
