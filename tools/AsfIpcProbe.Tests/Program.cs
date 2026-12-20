using AsfIpcProbe;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe.Tests
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--mutex-child") return RunMutexChild(args);
            if (args.Length > 0 && args[0] == "--raw-mutex-child") return RunRawMutexChild(args);
            if (args.Length > 0 && args[0] == "--journal-child") return RunJournalChild(args);
            if (args.Length > 0 && args[0] == "--test-abandoned")
            {
                try { TestAbandonedMutexIsDetectedAcrossProcesses().GetAwaiter().GetResult(); Console.WriteLine("Abandoned mutex test passed."); return 0; }
                catch (Exception ex) { Console.Error.WriteLine("Abandoned mutex test failed: " + ex.Message); return 1; }
            }
            if (args.Length > 0 && args[0] == "--test-raw-abandoned")
            {
                try { TestRawAbandonedMutex().GetAwaiter().GetResult(); Console.WriteLine("Raw abandoned mutex test passed."); return 0; }
                catch (Exception ex) { Console.Error.WriteLine("Raw abandoned mutex test failed: " + ex.Message); return 1; }
            }
            try
            {
                TestPauseRefreshesAndSeparatesFarmFromConnection().GetAwaiter().GetResult();
                TestStopRefreshesConnectionState().GetAwaiter().GetResult();
                TestStartUsesConfirmedRouteAndRefreshes().GetAwaiter().GetResult();
                TestFailedCommandStillRefreshes().GetAwaiter().GetResult();
                TestSuccessFalseIsRejected().GetAwaiter().GetResult();
                TestUnavailableRefreshIsUnknown().GetAwaiter().GetResult();
                TestLostCommandResponseIsIndeterminate().GetAwaiter().GetResult();
                TestGetBotsUsesDocumentedSelectorAndDictionaryResult().GetAwaiter().GetResult();
                TestPausePollsUntilConfirmed().GetAwaiter().GetResult();
                TestPauseTimesOutWhenStateDoesNotChange().GetAwaiter().GetResult();
                TestPollingTimeoutBoundsAnInFlightRead().GetAwaiter().GetResult();
                TestSnapshotLookupIgnoresBotNameCase().GetAwaiter().GetResult();
                TestStartAndResumeConfirmationTargets().GetAwaiter().GetResult();
                TestCommandsForSameBotAreSerialized().GetAwaiter().GetResult();
                TestCoordinatorSamLeaseStopsAndRestoresAsf().GetAwaiter().GetResult();
                TestCoordinatorPreservesPausedIntent().GetAwaiter().GetResult();
                TestCoordinatorRestoresInitiallyStoppedBot().GetAwaiter().GetResult();
                TestCoordinatorDeniesUnknownAndFailedTransitions().GetAwaiter().GetResult();
                TestCoordinatorSerializesSameAccountLeases().GetAwaiter().GetResult();
                TestNamedMutexSerializesSeparateProcesses().GetAwaiter().GetResult();
                TestAbandonedMutexIsDetectedAcrossProcesses().GetAwaiter().GetResult();
                TestAbandonedMutexRequiresSuccessfulStateRead().GetAwaiter().GetResult();
                TestJournalSurvivesCoordinatorRestartAndCorruptionBlocks().GetAwaiter().GetResult();
                TestRecoveryFromInterruptedTransitionStages().GetAwaiter().GetResult();
                TestIpcLossDuringRecoveryDoesNotSendCommands().GetAwaiter().GetResult();
                Console.WriteLine("All AsfIpcProbe tests passed.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Test failed: " + ex.Message);
                return 1;
            }
        }

        private static int RunMutexChild(string[] args)
        {
            try
            {
                if (args.Length > 5 && !string.IsNullOrWhiteSpace(args[5]))
                    File.WriteAllText(args[5], "WAITING_FOR_MUTEX");
                var provider = new WindowsNamedMutexSteamSessionLockProvider(TimeSpan.FromMilliseconds(50));
                using (ISteamSessionLockLease lease = provider.AcquireAsync(args[1], CancellationToken.None).GetAwaiter().GetResult())
                {
                    string acquired = Process.GetCurrentProcess().Id + "|" + lease.OwnerThreadId + "|" +
                        WindowsNamedMutexSteamSessionLockProvider.GetMutexNameForTest(args[1]) + "|" + (lease.WasAbandoned ? "abandoned" : "acquired");
                    File.WriteAllText(args[2], acquired + "|ACQUIRED");
                    if (args.Length > 3 && !string.IsNullOrWhiteSpace(args[3]))
                        File.WriteAllText(args[3], acquired + "|READY_TO_BE_KILLED");
                    if (args.Length > 4 && args[4] == "hold")
                        using (var hold = new ManualResetEvent(false)) hold.WaitOne();
                }
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Mutex child failed: " + ex.GetType().Name); return 2; }
        }

        private static int RunJournalChild(string[] args)
        {
            try
            {
                var journal = new FileTransitionJournal(args[1]);
                var entry = new TransitionJournalEntry { AccountKey = args[2], AsfBotName = "FakeBot", OriginalConnected = true,
                    OriginalPaused = false, TargetEngine = ActivityEngine.SamEngine, Stage = TransitionStage.LeaseActive,
                    StartedAtUtc = DateTime.UtcNow, LastConfirmation = "Confirmed", RecoveryState = JournalRecoveryState.Pending };
                journal.WriteAsync(entry, CancellationToken.None).GetAwaiter().GetResult();
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Journal child failed: " + ex); return 2; }
        }

        private static int RunRawMutexChild(string[] args)
        {
            try
            {
                using (var mutex = new Mutex(false, args[1]))
                {
                    bool abandoned = false;
                    try { mutex.WaitOne(); } catch (AbandonedMutexException) { abandoned = true; }
                    File.WriteAllText(args[2], Process.GetCurrentProcess().Id + "|" + Thread.CurrentThread.ManagedThreadId + "|" + (abandoned ? "abandoned" : "acquired") + "|ACQUIRED");
                    File.WriteAllText(args[3], "READY_TO_BE_KILLED");
                    using (var hold = new ManualResetEvent(false)) hold.WaitOne();
                }
                return 0;
            }
            catch { return 2; }
        }

        private static async Task TestNamedMutexSerializesSeparateProcesses()
        {
            string dir = NewTempDirectory(), firstMarker = Path.Combine(dir, "first"), secondMarker = Path.Combine(dir, "second");
            string key = "cross-process-" + Guid.NewGuid().ToString("N");
            using (Process first = StartChild("--mutex-child", key, firstMarker, Path.Combine(dir, "first-ready"), "hold"))
            {
                await WaitForFile(firstMarker, TimeSpan.FromSeconds(5));
                string secondReady = Path.Combine(dir, "second-ready"), secondWaiting = Path.Combine(dir, "second-waiting");
                using (Process second = StartChild("--mutex-child", key, secondMarker, secondReady, "nohold", secondWaiting))
                {
                    // The child announces immediately before entering AcquireAsync.
                    // No fixed delay is used as the synchronization mechanism.
                    await WaitForFile(secondWaiting, TimeSpan.FromSeconds(5));
                    True(!File.Exists(secondMarker), "second OS process waits for same account mutex");
                    first.Kill();
                    await WaitForFile(secondMarker, TimeSpan.FromSeconds(5));
                    second.WaitForExit();
                    Equal(0, second.ExitCode, "second process acquires after owner exits");
                }
            }
            using (Process a = StartChild("--mutex-child", key + "-a", Path.Combine(dir, "a"), Path.Combine(dir, "a-ready")))
            using (Process b = StartChild("--mutex-child", key + "-b", Path.Combine(dir, "b"), Path.Combine(dir, "b-ready")))
            {
                await WaitForFile(Path.Combine(dir, "a"), TimeSpan.FromSeconds(5));
                await WaitForFile(Path.Combine(dir, "b"), TimeSpan.FromSeconds(5));
                a.WaitForExit(); b.WaitForExit();
                Equal(0, a.ExitCode, "account A independent lock"); Equal(0, b.ExitCode, "account B independent lock");
            }
            Directory.Delete(dir, true);
        }

        private static async Task TestAbandonedMutexIsDetectedAcrossProcesses()
        {
            string dir = NewTempDirectory(), marker = Path.Combine(dir, "acquired"), ready = Path.Combine(dir, "ready");
            string key = "abandoned-" + Guid.NewGuid().ToString("N");
            string expectedMutexName = WindowsNamedMutexSteamSessionLockProvider.GetMutexNameForTest(key);
            string ownerDetails;
            using (Process owner = StartChild("--mutex-child", key, marker, ready, "hold"))
            {
                await WaitForFile(marker, TimeSpan.FromSeconds(5));
                await WaitForFile(ready, TimeSpan.FromSeconds(5));
                ownerDetails = File.ReadAllText(marker);
                True(ownerDetails.Contains("|" + expectedMutexName + "|acquired"), "child reports owning the exact expected mutex: " + ownerDetails);
                Equal(owner.Id, int.Parse(ownerDetails.Split('|')[0]), "marker originates in child process");
                True(File.ReadAllText(ready).EndsWith("|READY_TO_BE_KILLED"), "parent received second child handshake");
                using (var witness = Mutex.OpenExisting(expectedMutexName))
                {
                    True(!witness.WaitOne(0), "parent witness handle sees child ownership before kill");
                    Console.WriteLine("Child PID=" + owner.Id + "; mutex owner thread=" + ownerDetails.Split('|')[1] + "; name=" + expectedMutexName + "; received ACQUIRED and READY_TO_BE_KILLED.");
                    owner.Kill();
                    owner.WaitForExit();
                    Console.WriteLine("Child process exit observed before parent reacquired mutex.");
                    var provider = new WindowsNamedMutexSteamSessionLockProvider(TimeSpan.FromMilliseconds(50));
                    using (ISteamSessionLockLease lease = await provider.AcquireAsync(key, CancellationToken.None))
                    {
                        Console.WriteLine("Parent PID=" + Process.GetCurrentProcess().Id + "; reacquired with WasAbandoned=" + lease.WasAbandoned + "; owner thread=" + lease.OwnerThreadId);
                        True(lease.WasAbandoned, "abandoned mutex is surfaced to caller; child=" + ownerDetails + "; parentPID=" + Process.GetCurrentProcess().Id);
                    }
                }
            }
            Directory.Delete(dir, true);
        }

        private static async Task TestRawAbandonedMutex()
        {
            string dir = NewTempDirectory(), acquired = Path.Combine(dir, "acquired"), ready = Path.Combine(dir, "ready");
            string key = "raw-abandoned-" + Guid.NewGuid().ToString("N");
            string name = WindowsNamedMutexSteamSessionLockProvider.GetMutexNameForTest(key);
            using (Process child = StartChild("--raw-mutex-child", name, acquired, ready))
            {
                await WaitForFile(acquired, TimeSpan.FromSeconds(5)); await WaitForFile(ready, TimeSpan.FromSeconds(5));
                Console.WriteLine("Raw child: " + File.ReadAllText(acquired));
                using (var witness = Mutex.OpenExisting(name))
                {
                    True(!witness.WaitOne(0), "parent witness handle sees raw child ownership before kill");
                    child.Kill(); child.WaitForExit();
                    Console.WriteLine("Raw child exit code=" + child.ExitCode);
                    using (var mutex = new Mutex(false, name))
                    {
                        bool abandoned = false;
                        try { mutex.WaitOne(); } catch (AbandonedMutexException) { abandoned = true; }
                        Console.WriteLine("Raw parent observed abandoned=" + abandoned);
                        True(abandoned, "raw Mutex.WaitOne detects termination of child owner");
                        mutex.ReleaseMutex();
                    }
                }
            }
            Directory.Delete(dir, true);
        }

        private static async Task TestAbandonedMutexRequiresSuccessfulStateRead()
        {
            string dir = NewTempDirectory(), marker = Path.Combine(dir, "owner");
            string key = "abandoned-reconcile-" + Guid.NewGuid().ToString("N");
            using (Process owner = StartChild("--mutex-child", key, marker, Path.Combine(dir, "ready"), "hold"))
            {
                await WaitForFile(marker, TimeSpan.FromSeconds(5)); owner.Kill(); owner.WaitForExit();
            }
            var fake = new MockAsfControl(connected: null, paused: false);
            var coordinator = new SteamActivityCoordinator(fake, new WindowsNamedMutexSteamSessionLockProvider(), new MemoryJournal());
            bool denied = false;
            try { await coordinator.AcquireAsync(Binding(key, "FakeBot"), ActivityEngine.SamEngine, CancellationToken.None); }
            catch (InvalidOperationException) { denied = true; }
            True(denied, "unknown state after abandoned mutex denies SAM lease");
            Equal(0, fake.StopCount, "no Stop sent while reconciliation state is unknown");
            Directory.Delete(dir, true);
        }

        private static async Task TestJournalSurvivesCoordinatorRestartAndCorruptionBlocks()
        {
            // The journal uses a long hashed filename plus a unique temp suffix;
            // keep this cross-process test directory short to stay below MAX_PATH.
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "j" + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(dir);
            string key = "journal-" + Guid.NewGuid().ToString("N");
            using (Process child = StartChild("--journal-child", dir, key)) { child.WaitForExit(); Equal(0, child.ExitCode, "journal child writes durable record"); }
            var journal = new FileTransitionJournal(dir);
            TransitionJournalEntry read = await journal.ReadAsync(key, "FakeBot", CancellationToken.None);
            Equal(TransitionStage.LeaseActive, read.Stage, "journal survives separate writer process");
            string path = Directory.GetFiles(dir, "transition_*.json")[0];
            File.WriteAllText(path, "{\"FormatVersion\":1}");
            bool corrupt = false;
            try { await journal.ReadAsync(key, "FakeBot", CancellationToken.None); } catch (InvalidDataException) { corrupt = true; }
            True(corrupt, "incomplete journal rejected");
            Directory.Delete(dir, true);
        }

        private static async Task TestRecoveryFromInterruptedTransitionStages()
        {
            foreach (TransitionStage stage in new[] { TransitionStage.StopSent, TransitionStage.LeaseActive, TransitionStage.LeaseReleased, TransitionStage.RestoringConnection, TransitionStage.RestoringFarmPause })
            {
                string dir = NewTempDirectory(), key = "recover-" + stage + Guid.NewGuid().ToString("N");
                var journal = new FileTransitionJournal(dir);
                await journal.WriteAsync(new TransitionJournalEntry { AccountKey = key, AsfBotName = "FakeBot", OriginalConnected = true,
                    OriginalPaused = false, TargetEngine = ActivityEngine.SamEngine, Stage = stage, StartedAtUtc = DateTime.UtcNow,
                    LastConfirmation = "Pending", RecoveryState = JournalRecoveryState.Pending }, CancellationToken.None);
                var fake = new MockAsfControl(connected: false, paused: false);
                var coordinator = new SteamActivityCoordinator(fake, new InProcessSteamSessionLockProvider(), journal);
                SteamActivityState result = await coordinator.RefreshStateAsync(Binding(key, "FakeBot"), CancellationToken.None);
                Equal(SteamActivityState.ASFActive, result, "recovery restores captured connected state from " + stage);
                Equal(1, fake.StartCount, "recovery uses one Start for " + stage);
                Directory.Delete(dir, true);
            }
        }

        private static async Task TestIpcLossDuringRecoveryDoesNotSendCommands()
        {
            string dir = NewTempDirectory(), key = "ipc-loss-" + Guid.NewGuid().ToString("N");
            var journal = new FileTransitionJournal(dir);
            await journal.WriteAsync(new TransitionJournalEntry { AccountKey = key, AsfBotName = "FakeBot", OriginalConnected = true,
                OriginalPaused = false, TargetEngine = ActivityEngine.SamEngine, Stage = TransitionStage.StopSent,
                StartedAtUtc = DateTime.UtcNow, LastConfirmation = "Pending", RecoveryState = JournalRecoveryState.Pending }, CancellationToken.None);
            var fake = new MockAsfControl(connected: null, paused: false);
            var coordinator = new SteamActivityCoordinator(fake, new InProcessSteamSessionLockProvider(), journal);
            bool denied = false;
            try { await coordinator.AcquireAsync(Binding(key, "FakeBot"), ActivityEngine.SamEngine, CancellationToken.None); } catch (InvalidOperationException) { denied = true; }
            True(denied, "IPC loss denies lease"); Equal(0, fake.StartCount + fake.StopCount + fake.ResumeCount + fake.PauseCount, "IPC loss sends no recovery commands");
            Directory.Delete(dir, true);
        }

        private static Process StartChild(params string[] args)
        {
            string exe = Environment.GetCommandLineArgs()[0];
            var psi = new ProcessStartInfo { FileName = exe, UseShellExecute = false, CreateNoWindow = true };
            psi.Arguments = string.Join(" ", args.Select(Quote));
            return Process.Start(psi);
        }
        private static string Quote(string value) => "\"" + value.Replace("\"", "\\\"") + "\"";
        private static string NewTempDirectory()
        {
            // Keep process-test paths short: the durable journal appends a 64-char
            // account hash and a unique temp suffix, which can exceed MAX_PATH in %TEMP%.
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "t" + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(path);
            return path;
        }
        private static async Task WaitForFile(string path, TimeSpan timeout)
        {
            DateTime end = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < end) { if (File.Exists(path)) return; await Task.Delay(25); }
            throw new TimeoutException("Timed out waiting for isolated test child marker.");
        }
        private sealed class MemoryJournal : ITransitionJournal
        {
            private TransitionJournalEntry _entry;
            public Task<TransitionJournalEntry> ReadAsync(string a, string b, CancellationToken t) => Task.FromResult(_entry);
            public Task WriteAsync(TransitionJournalEntry e, CancellationToken t) { _entry = e; return Task.CompletedTask; }
            public Task DeleteAsync(string a, CancellationToken t) { _entry = null; return Task.CompletedTask; }
        }

        private static async Task TestPauseRefreshesAndSeparatesFarmFromConnection()
        {
            var handler = new QueueHandler((request, _) =>
            {
                if (request.Method == HttpMethod.Post)
                {
                    Equal("/Api/Bot/TestBot/Pause", request.RequestUri.AbsolutePath, "pause endpoint");
                    return Json(HttpStatusCode.OK, "{\"Success\":true}");
                }
                Equal("/Api/Bot/TestBot", request.RequestUri.AbsolutePath, "post-pause refresh");
                return Json(HttpStatusCode.OK, BotJson(connected: true, paused: true));
            });
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(30), TimeSpan.FromMilliseconds(5)).PauseAsync("TestBot", CancellationToken.None);
                True(result.CommandAccepted, "pause accepted");
                Equal(FarmState.Paused, result.StateAfterCommand.Farm, "farm paused state");
                Equal(SteamConnectionState.Connected, result.StateAfterCommand.SteamConnection, "pause does not disconnect Steam");
                True(!result.StateAfterCommand.CanRunSamSteamOperation, "connected bot blocks future SAM Steam operation");
                string body = handler.RequestBodies[0];
                True(body.Contains("\"Permanent\":true") && body.Contains("\"ResumeInSeconds\":0"), "pause body is sticky and has no timed resume");
                Equal(2, handler.RequestCount, "command followed by state read");
            }
        }

        private static async Task TestStopRefreshesConnectionState()
        {
            var handler = new QueueHandler((request, _) =>
            {
                if (request.Method == HttpMethod.Post)
                {
                    Equal("/Api/Bot/TestBot/Stop", request.RequestUri.AbsolutePath, "stop endpoint");
                    True(request.Content == null, "stop has no request body");
                    return Json(HttpStatusCode.OK, "{\"Success\":true}");
                }
                return Json(HttpStatusCode.OK, BotJson(connected: false, paused: true));
            });
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client).StopAsync("TestBot", CancellationToken.None);
                True(result.CommandAccepted, "stop accepted: " + result.CommandError + ", HTTP=" + result.HttpStatus);
                Equal(SteamConnectionState.Disconnected, result.StateAfterCommand.SteamConnection, "stop disconnect observed");
                True(result.StateAfterCommand.CanRunSamSteamOperation, "disconnected bot permits future coordinator gate");
                Equal(ConfirmationStatus.Confirmed, result.Confirmation, "stop confirms disconnected state");
            }
        }

        private static async Task TestFailedCommandStillRefreshes()
        {
            var handler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.Forbidden, "{\"Success\":false}")
                : Json(HttpStatusCode.OK, BotJson(connected: true, paused: false)));
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(30), TimeSpan.FromMilliseconds(5)).ResumeAsync("TestBot", CancellationToken.None);
                True(!result.CommandAccepted, "403 is not accepted");
                Equal(HttpStatusCode.Forbidden, result.HttpStatus.Value, "HTTP status returned");
                True(result.StateAfterCommand != null, "state refreshed despite rejected command");
                Equal(ConfirmationStatus.Failed, result.Confirmation, "rejected command reports Failed");
                Equal(CommandDisposition.Rejected, result.CommandDisposition, "4xx command response is definitively rejected");
            }
        }

        private static async Task TestStartUsesConfirmedRouteAndRefreshes()
        {
            var handler = new QueueHandler((request, _) =>
            {
                if (request.Method == HttpMethod.Post)
                {
                    Equal("/Api/Bot/TestBot/Start", request.RequestUri.AbsolutePath, "start endpoint");
                    True(request.Content == null, "start has no request body");
                    return Json(HttpStatusCode.OK, "{\"Success\":true}");
                }
                return Json(HttpStatusCode.OK, BotJson(connected: true, paused: false));
            });
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client).StartAsync("TestBot", CancellationToken.None);
                True(result.CommandAccepted && result.StateAfterCommand != null, "start accepted and state refreshed");
            }
        }

        private static async Task TestSuccessFalseIsRejected()
        {
            var handler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.OK, "{\"Success\":false,\"Message\":\"no\"}")
                : Json(HttpStatusCode.OK, BotJson(connected: false, paused: true)));
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(30), TimeSpan.FromMilliseconds(5)).ResumeAsync("TestBot", CancellationToken.None);
                True(!result.CommandAccepted, "Success=false is rejected despite HTTP 200");
                Equal(CommandDisposition.Rejected, result.CommandDisposition, "ASF Success=false is definitive rejection");
                True(result.StateAfterCommand != null, "state refreshed after Success=false");
            }
        }

        private static async Task TestUnavailableRefreshIsUnknown()
        {
            var handler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.OK, "{\"Success\":true}")
                : Json(HttpStatusCode.ServiceUnavailable, "{}"));
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(30), TimeSpan.FromMilliseconds(5)).PauseAsync("TestBot", CancellationToken.None);
                True(result.CommandAccepted, "command response accepted");
                True(result.StateAfterCommand == null, "unavailable post-command state is not guessed");
                True(!string.IsNullOrEmpty(result.StateReadError), "unknown state has diagnostic");
                Equal(ConfirmationStatus.Unknown, result.Confirmation, "unavailable state yields Unknown confirmation");
            }
        }

        private static async Task TestLostCommandResponseIsIndeterminate()
        {
            var handler = new QueueHandler((request, _) =>
            {
                if (request.Method == HttpMethod.Post) throw new HttpRequestException("synthetic lost response");
                return Json(HttpStatusCode.OK, BotJson(connected: true, paused: false));
            });
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(5))
                    .ResumeAsync("TestBot", CancellationToken.None);
                True(!result.CommandAccepted, "lost response is not reported as accepted");
                Equal(CommandDisposition.Unknown, result.CommandDisposition, "lost response is not mislabeled as rejection");
                Equal(ConfirmationStatus.Confirmed, result.Confirmation, "observed desired state can be confirmed after lost response");
            }
        }

        private static async Task TestPausePollsUntilConfirmed()
        {
            int reads = 0;
            var handler = new QueueHandler((request, _) =>
            {
                if (request.Method == HttpMethod.Post) return Json(HttpStatusCode.OK, "{\"Success\":true}");
                int read = Interlocked.Increment(ref reads);
                return Json(HttpStatusCode.OK, BotJson(connected: true, paused: read >= 3));
            });
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(5))
                    .PauseAsync("TestBot", CancellationToken.None);
                Equal(ConfirmationStatus.Confirmed, result.Confirmation, "pause eventually confirmed");
                True(reads >= 3, "polling rereads state until pause is visible");
            }
        }

        private static async Task TestGetBotsUsesDocumentedSelectorAndDictionaryResult()
        {
            const string responseBody = "{\"Success\":true,\"Result\":{\"MainAccount\":{\"BotName\":\"MainAccount\",\"IsConnectedAndLoggedOn\":true,\"KeepRunning\":true,\"CardsFarmer\":{\"NowFarming\":true,\"Paused\":false,\"CurrentGamesFarming\":[{\"AppID\":480,\"GameName\":\"Example\",\"CardsRemaining\":2}],\"GamesToFarm\":[],\"TimeRemaining\":\"00:10:00\"}}}}";
            var handler = new QueueHandler((request, _) =>
            {
                Equal(HttpMethod.Get, request.Method, "bot listing uses GET");
                Equal("/Api/Bot/ASF", request.RequestUri.AbsolutePath, "wildcard is normalized to documented all-bots selector");
                return Json(HttpStatusCode.OK, responseBody);
            });
            using (var client = Client(handler))
            {
                ProbeResult<Dictionary<string, BotStatus>> result = await client.GetBotsAsync("*", CancellationToken.None);
                True(result.ApiSuccess, "bot dictionary response succeeds: " + result.Error);
                Equal(1, result.Value.Count, "bot dictionary entry count");
                True(result.Value.ContainsKey("MainAccount"), "dictionary bot-name key is preserved");
                Equal("MainAccount", result.Value["MainAccount"].BotName, "Bot DTO deserializes");
                Equal(true, result.Value["MainAccount"].IsConnectedAndLoggedOn.Value, "connection state deserializes");
                Equal(true, result.Value["MainAccount"].CardsFarmer.NowFarming.Value, "farmer state deserializes");
                Equal((uint)480, result.Value["MainAccount"].CardsFarmer.CurrentGamesFarming[0].AppID.Value, "farming game deserializes");
            }
        }

        private static async Task TestPauseTimesOutWhenStateDoesNotChange()
        {
            var handler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.OK, "{\"Success\":true}")
                : Json(HttpStatusCode.OK, BotJson(connected: true, paused: false)));
            using (var client = Client(handler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(35), TimeSpan.FromMilliseconds(5))
                    .PauseAsync("TestBot", CancellationToken.None);
                Equal(ConfirmationStatus.Timeout, result.Confirmation, "known stale state yields Timeout");
                True(result.StateAfterCommand != null, "timeout retains last observed state");
            }
        }

        private static async Task TestPollingTimeoutBoundsAnInFlightRead()
        {
            var handler = new QueueHandler(async (request, token) =>
            {
                if (request.Method == HttpMethod.Post) return Json(HttpStatusCode.OK, "{\"Success\":true}");
                await Task.Delay(TimeSpan.FromSeconds(2), token);
                return Json(HttpStatusCode.OK, BotJson(connected: true, paused: false));
            });
            using (var client = Client(handler))
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(5))
                    .PauseAsync("TestBot", CancellationToken.None);
                watch.Stop();
                True(watch.Elapsed < TimeSpan.FromMilliseconds(500), "overall confirmation deadline cancels in-flight GET");
                Equal(ConfirmationStatus.Unknown, result.Confirmation, "no readable state by deadline yields Unknown");
            }
        }

        private static async Task TestSnapshotLookupIgnoresBotNameCase()
        {
            var handler = new QueueHandler((request, _) => Json(HttpStatusCode.OK,
                "{\"Success\":true,\"Result\":{\"mainaccount\":{\"BotName\":\"MainAccount\",\"IsConnectedAndLoggedOn\":false,\"KeepRunning\":true,\"CardsFarmer\":{\"NowFarming\":false,\"Paused\":false,\"CurrentGamesFarming\":[],\"GamesToFarm\":[],\"TimeRemaining\":\"00:00:00\"}}}}"));
            using (var client = Client(handler))
            {
                IAsfBotControl control = new AsfBotController(client, TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(5));
                BotSnapshot snapshot = await control.GetSnapshotAsync("MainAccount", CancellationToken.None);
                True(snapshot != null, "snapshot resolves result key regardless of casing");
                Equal(SteamConnectionState.Disconnected, snapshot.SteamConnection, "connection state returned via interface");
            }
        }

        private static async Task TestStartAndResumeConfirmationTargets()
        {
            var startHandler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.OK, "{\"Success\":true}")
                : Json(HttpStatusCode.OK, BotJson(connected: true, paused: false)));
            using (var client = Client(startHandler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(5))
                    .StartAsync("TestBot", CancellationToken.None);
                Equal(ConfirmationStatus.Confirmed, result.Confirmation, "start confirms IsConnectedAndLoggedOn=true");
            }

            var resumeHandler = new QueueHandler((request, _) => request.Method == HttpMethod.Post
                ? Json(HttpStatusCode.OK, "{\"Success\":true}")
                : Json(HttpStatusCode.OK, BotJson(connected: true, paused: false)));
            using (var client = Client(resumeHandler))
            {
                BotActionResult result = await new AsfBotController(client, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(5))
                    .ResumeAsync("TestBot", CancellationToken.None);
                Equal(ConfirmationStatus.Confirmed, result.Confirmation, "resume confirms CardsFarmer.Paused=false");
            }
        }

        private static async Task TestCommandsForSameBotAreSerialized()
        {
            var handler = new QueueHandler(async (request, _) =>
            {
                if (request.Method == HttpMethod.Post) await Task.Delay(60);
                return Json(HttpStatusCode.OK, request.Method == HttpMethod.Post
                    ? "{\"Success\":true}" : BotJson(connected: false, paused: true));
            });
            using (var client = Client(handler))
            {
                var controller = new AsfBotController(client, TimeSpan.FromMilliseconds(30), TimeSpan.FromMilliseconds(5));
                await Task.WhenAll(controller.PauseAsync("TestBot", CancellationToken.None), controller.ResumeAsync("TestBot", CancellationToken.None));
                Equal(1, handler.MaxConcurrentPosts, "same-bot controls are serialized");
            }
        }

        private static async Task TestCoordinatorSamLeaseStopsAndRestoresAsf()
        {
            var bot = new MockAsfControl(connected: true, paused: false);
            var coordinator = Coordinator(bot);
            SteamAccountBinding binding = Binding("account-a", "TestBot");
            SteamActivityLease lease = await coordinator.AcquireAsync(binding, ActivityEngine.SamEngine, CancellationToken.None);
            Equal(SteamActivityState.SAMActive, coordinator.GetState(binding.AccountKey), "SAM owns session after ASF disconnect confirmation");
            Equal(1, bot.StopCount, "ASF stopped before SAM is granted lease");
            Equal(SteamConnectionState.Disconnected, bot.Snapshot.SteamConnection, "ASF disconnected during SAM lease");
            await lease.ReleaseAsync();
            Equal(1, bot.StartCount, "previously connected ASF bot is restored");
            Equal(SteamActivityState.ASFActive, coordinator.GetState(binding.AccountKey), "prior ASF ownership restored");
        }

        private static async Task TestCoordinatorPreservesPausedIntent()
        {
            var bot = new MockAsfControl(connected: true, paused: true);
            var coordinator = Coordinator(bot);
            SteamActivityLease lease = await coordinator.AcquireAsync(Binding("account-paused", "PausedBot"), ActivityEngine.SamEngine, CancellationToken.None);
            await lease.ReleaseAsync();
            Equal(0, bot.ResumeCount, "pre-paused ASF is never automatically resumed");
            True(bot.Snapshot.Farm == FarmState.Paused, "paused preference remains in force after restoration");
        }

        private static async Task TestCoordinatorRestoresInitiallyStoppedBot()
        {
            var bot = new MockAsfControl(connected: false, paused: true);
            var coordinator = Coordinator(bot);
            SteamAccountBinding binding = Binding("account-stopped", "StoppedBot");
            SteamActivityLease lease = await coordinator.AcquireAsync(binding, ActivityEngine.AsfEngine, CancellationToken.None);
            Equal(SteamActivityState.ASFActive, coordinator.GetState(binding.AccountKey), "ASF gets explicit temporary lease");
            await lease.ReleaseAsync();
            Equal(1, bot.StartCount, "ASF starts only for explicitly requested ASF lease");
            Equal(1, bot.StopCount, "originally stopped bot returns to stopped state");
            Equal(0, bot.ResumeCount, "originally stopped bot is never automatically resumed");
            Equal(SteamActivityState.Idle, coordinator.GetState(binding.AccountKey), "stopped baseline restored");
        }

        private static async Task TestCoordinatorDeniesUnknownAndFailedTransitions()
        {
            var unknownBot = new MockAsfControl(connected: null, paused: false);
            var unknownCoordinator = Coordinator(unknownBot);
            bool deniedUnknown = false;
            try { await unknownCoordinator.AcquireAsync(Binding("account-unknown", "UnknownBot"), ActivityEngine.SamEngine, CancellationToken.None); }
            catch (InvalidOperationException) { deniedUnknown = true; }
            True(deniedUnknown, "unknown connection state denies lease");
            Equal(0, unknownBot.StopCount, "unknown state does not trigger a command");
            Equal(SteamActivityState.Unknown, unknownCoordinator.GetState("account-unknown"), "unknown state stays Unknown");

            var failedBot = new MockAsfControl(connected: true, paused: false) { FailAction = BotAction.Stop };
            var failedCoordinator = Coordinator(failedBot);
            bool deniedFailed = false;
            try { await failedCoordinator.AcquireAsync(Binding("account-conflict", "FailedBot"), ActivityEngine.SamEngine, CancellationToken.None); }
            catch (InvalidOperationException) { deniedFailed = true; }
            True(deniedFailed, "unconfirmed stop denies SAM access");
            Equal(SteamActivityState.Conflict, failedCoordinator.GetState("account-conflict"), "known state after failed switch is Conflict");
            Equal(1, failedBot.StopCount, "failure handling does not issue a duplicate Stop");
            failedBot.FailAction = null;
            SteamActivityState reconciled = await failedCoordinator.RefreshStateAsync(Binding("account-conflict", "FailedBot"), CancellationToken.None);
            Equal(SteamActivityState.ASFActive, reconciled, "fresh snapshot reconciles to actual ASF state");
            SteamActivityLease recovered = await failedCoordinator.AcquireAsync(Binding("account-conflict", "FailedBot"), ActivityEngine.SamEngine, CancellationToken.None);
            await recovered.ReleaseAsync();
        }

        private static async Task TestCoordinatorSerializesSameAccountLeases()
        {
            var bot = new MockAsfControl(connected: true, paused: false);
            var coordinator = Coordinator(bot);
            SteamAccountBinding binding = Binding("account-serialized", "SerialBot");
            SteamActivityLease first = await coordinator.AcquireAsync(binding, ActivityEngine.SamEngine, CancellationToken.None);
            Task<SteamActivityLease> secondTask = coordinator.AcquireAsync(binding, ActivityEngine.AsfEngine, CancellationToken.None);
            await Task.Delay(20);
            True(!secondTask.IsCompleted, "second engine waits while first lease holds account lock");
            await first.ReleaseAsync();
            SteamActivityLease second = await secondTask;
            Equal(SteamActivityState.ASFActive, coordinator.GetState(binding.AccountKey), "waiting engine acquires only after restoration");
            await second.ReleaseAsync();
        }

        private static SteamActivityCoordinator Coordinator(IAsfBotControl bot) =>
            new SteamActivityCoordinator(bot, new InProcessSteamSessionLockProvider(), new MemoryJournal());
        private static SteamAccountBinding Binding(string accountKey, string botName) =>
            new SteamAccountBinding { AccountKey = accountKey, AsfBotName = botName };

        private sealed class MockAsfControl : IAsfBotControl
        {
            public BotSnapshot Snapshot { get; private set; }
            public BotAction? FailAction { get; set; }
            public int PauseCount { get; private set; }
            public int ResumeCount { get; private set; }
            public int StartCount { get; private set; }
            public int StopCount { get; private set; }

            public MockAsfControl(bool? connected, bool paused)
            {
                Snapshot = new BotSnapshot { BotName = "Mock", Farm = paused ? FarmState.Paused : FarmState.Farming,
                    SteamConnection = !connected.HasValue ? SteamConnectionState.Unknown : connected.Value ? SteamConnectionState.Connected : SteamConnectionState.Disconnected };
            }

            public Task<BotSnapshot> GetSnapshotAsync(string botName, CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                return Task.FromResult(new BotSnapshot { BotName = botName, Farm = Snapshot.Farm, SteamConnection = Snapshot.SteamConnection });
            }
            public Task<BotActionResult> PauseAsync(string botName, CancellationToken token) => Act(BotAction.Pause, botName, token);
            public Task<BotActionResult> ResumeAsync(string botName, CancellationToken token) => Act(BotAction.Resume, botName, token);
            public Task<BotActionResult> StartAsync(string botName, CancellationToken token) => Act(BotAction.Start, botName, token);
            public Task<BotActionResult> StopAsync(string botName, CancellationToken token) => Act(BotAction.Stop, botName, token);

            private Task<BotActionResult> Act(BotAction action, string botName, CancellationToken token)
            {
                token.ThrowIfCancellationRequested();
                if (action == BotAction.Pause) PauseCount++;
                if (action == BotAction.Resume) ResumeCount++;
                if (action == BotAction.Start) StartCount++;
                if (action == BotAction.Stop) StopCount++;
                if (FailAction == action)
                    return Task.FromResult(new BotActionResult { Action = action, Confirmation = ConfirmationStatus.Failed,
                        CommandDisposition = CommandDisposition.Rejected, StateAfterCommand = Snapshot });

                switch (action)
                {
                    case BotAction.Pause: Snapshot.Farm = FarmState.Paused; break;
                    case BotAction.Resume: Snapshot.Farm = FarmState.Farming; break;
                    case BotAction.Start: Snapshot.SteamConnection = SteamConnectionState.Connected; break;
                    case BotAction.Stop: Snapshot.SteamConnection = SteamConnectionState.Disconnected; break;
                }
                return Task.FromResult(new BotActionResult { Action = action, CommandAccepted = true,
                    CommandDisposition = CommandDisposition.Accepted, Confirmation = ConfirmationStatus.Confirmed,
                    StateAfterCommand = new BotSnapshot { BotName = botName, Farm = Snapshot.Farm, SteamConnection = Snapshot.SteamConnection } });
            }
        }

        private static AsfIpcClient Client(HttpMessageHandler handler) => new AsfIpcClient(new Uri("http://localhost:1242/"), null, TimeSpan.FromSeconds(2), handler);
        private static HttpResponseMessage Json(HttpStatusCode status, string body) => new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        private static string BotJson(bool connected, bool paused) => "{\"Success\":true,\"Result\":{\"TestBot\":{\"BotName\":\"TestBot\",\"IsConnectedAndLoggedOn\":" + (connected ? "true" : "false") + ",\"KeepRunning\":true,\"CardsFarmer\":{\"NowFarming\":false,\"Paused\":" + (paused ? "true" : "false") + ",\"CurrentGamesFarming\":[],\"GamesToFarm\":[],\"TimeRemaining\":\"00:00:00\"}}}}";

        private static void True(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        private static void Equal<T>(T expected, T actual, string message) { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new InvalidOperationException(message + ": expected " + expected + ", got " + actual); }

        private sealed class QueueHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;
            private int _activePosts;
            private int _maxConcurrentPosts;
            private int _requestCount;
            public readonly List<string> RequestBodies = new List<string>();
            public int RequestCount => _requestCount;
            public int MaxConcurrentPosts => _maxConcurrentPosts;

            public QueueHandler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> responder)
                : this((request, token) => Task.FromResult(responder(request, token))) { }

            public QueueHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
            { _responder = responder; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref _requestCount);
                bool post = request.Method == HttpMethod.Post;
                if (post)
                {
                    int active = Interlocked.Increment(ref _activePosts);
                    UpdateMax(active);
                    RequestBodies.Add(request.Content == null ? null : await request.Content.ReadAsStringAsync());
                }
                try { return await _responder(request, cancellationToken); }
                finally { if (post) Interlocked.Decrement(ref _activePosts); }
            }

            private void UpdateMax(int value)
            {
                int current;
                do { current = _maxConcurrentPosts; if (current >= value) return; }
                while (Interlocked.CompareExchange(ref _maxConcurrentPosts, value, current) != current);
            }
        }
    }
}

