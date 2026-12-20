using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        sealed class Mock : HttpMessageHandler
        {
            public bool Online = true, Paused, Lost, Reject, Ignore, Missing, Block, StopClearsPaused, PlayingPossible = true;
            public int Reads, Posts, RequiredInput;
            public bool? KeepRunning;
            public bool HasQueuedGames;
            public string Command, Body;
            public readonly TaskCompletionSource<bool> Sent = new TaskCompletionSource<bool>();
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken t)
            {
                string path = req.RequestUri.AbsolutePath;
                if (req.Method == HttpMethod.Post)
                {
                    Posts++;
                    Command = path;
                    Body = req.Content == null ? null : await req.Content.ReadAsStringAsync();
                    Sent.TrySetResult(true);
                    if (Block) await Task.Delay(-1, t);
                    if (!Ignore)
                    {
                        if (path.EndsWith("/Stop")) { Online = false; if (KeepRunning.HasValue) KeepRunning = false; if (StopClearsPaused) Paused = false; }
                        if (path.EndsWith("/Start")) Online = true;
                        if (path.EndsWith("/Pause")) Paused = true;
                        if (path.EndsWith("/Resume")) Paused = false;
                    }
                    return new HttpResponseMessage(Reject ? HttpStatusCode.Forbidden : HttpStatusCode.OK)
                        { Content = new StringContent("{\"Success\":true}") };
                }
                Assert(path == "/Api/Bot/BotA", "GET path");
                Reads++;
                if (Lost) throw new HttpRequestException();
                string json = "{\"Success\":true,\"Result\":{\"BotA\":{\"IsConnectedAndLoggedOn\":" +
                    (Missing ? "null" : Online ? "true" : "false") +
                    ",\"SteamID\":\"123456\",\"IsPlayingPossible\":" + (PlayingPossible ? "true" : "false") +
                    ",\"KeepRunning\":" + (KeepRunning.HasValue ? (KeepRunning.Value ? "true" : "false") : "null") +
                    ",\"RequiredInput\":" + RequiredInput + ",\"CardsFarmer\":{\"Paused\":" + (Paused ? "true" : "false") + ",\"NowFarming\":false,\"GamesToFarm\":" + (HasQueuedGames ? "[{}]" : "[]") + "}}}}";
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
            }
        }

        static void Check(string title, Func<Mock, AsfBotControl, Task> test)
        {
            Run(title, () =>
            {
                var mock = new Mock();
                using (var client = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock))
                    test(mock, new AsfBotControl(client, 200, 10)).GetAwaiter().GetResult();
            });
        }

        static void CoreTests()
        {
            var none = CancellationToken.None;
            foreach (var action in new[] { "Pause", "Resume", "Start", "Stop" })
                Check(action, async (m,c) =>
                {
                    m.Paused = action == "Resume";
                    m.Online = action != "Start";
                    var r = await (action == "Pause" ? c.PauseAsync("BotA", none) :
                        action == "Resume" ? c.ResumeAsync("BotA", none) :
                        action == "Start" ? c.StartAsync("BotA", none) : c.StopAsync("BotA", none));
                    Assert(m.Command == "/Api/Bot/BotA/" + action && m.Posts == 1 && m.Reads == 1, "route");
                    Assert(m.Body == (action == "Pause" ? "{\"Permanent\":true,\"ResumeInSeconds\":0}" : null), "body");
                    Assert(r.Confirmation == ConfirmationStatus.Confirmed, "confirmation");
                });
            Run("interactive Start captures Steam Guard and suppresses duplicate requests", () =>
            {
                var mock = new Mock { Online = false, KeepRunning = false, RequiredInput = 7, Ignore = true };
                using (var client = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock))
                {
                    var control = new AsfBotControl(client, 1000, 10, startDeadline: 2000);
                    var required = control.StartAsync("BotA", none).GetAwaiter().GetResult();
                    Assert(required.StateAfterCommand?.RequiredInput == 7 && mock.Posts == 1, "challenge not retained");
                    mock.KeepRunning = true;
                    control.StartAsync("BotA", none).GetAwaiter().GetResult();
                    Assert(mock.Posts == 1, "sent Start while bot was running");
                }
            });
            Check("SAM requires consent before touching an active ASF bot", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry();
                registry.Add("123456", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, new FileTransitionJournal(dir));
                bool entered = false;
                Func<Func<CancellationToken, Task>, CancellationToken, Task> work = (_, ct) =>
                {
                    Assert(!m.Online, "SAM entered while ASF was connected");
                    entered = true;
                    return Task.CompletedTask;
                };
                try
                {
                    Assert(await coordinator.RunSamAuthorizedAsync("123456", work, false, none, allowStopAsf: false)
                        == ActivityResult.ConfirmationRequired, "active ASF did not require consent");
                    Assert(m.Posts == 0 && !entered && m.Online, "cancel or preflight changed the existing operation");
                    Assert(await coordinator.RunSamAuthorizedAsync("123456", work, true, none)
                        == ActivityResult.Completed && entered && !m.Online, "approved switch did not stop ASF first");
                }
                finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
            });

            Check("farm handoff resumes a paused connected bot without reporting Farming", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var journal = new FileTransitionJournal(dir);
                m.Paused = true;
                m.PlayingPossible = false;
                try
                {
                    var r = await c.StartFarmingAsync("BotA", "123456", journal, false, none);
                    Assert(m.Posts == 1 && m.Command.EndsWith("/Resume"), "unexpected reconnect");
                    Assert(r.StateAfterCommand.IsPlayingPossible == false && r.StateAfterCommand.Farm == FarmState.Idle,
                        "connected or occupied was presented as farming");
                    await c.StartFarmingAsync("BotA", "123456", journal, false, none);
                    Assert(m.Posts == 1, "idempotent start sent another command");
                }
                finally
                {
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            });

            Check("farm switch waits for SAM cleanup and refuses duplicate handoff", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var journal = new FileTransitionJournal(dir);
                var registry = new AccountBindingRegistry();
                registry.Add("123456", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, journal);
                var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var cleaning = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (var limit = new CancellationTokenSource(10000))
                try
                {
                    var sam = coordinator.RunSamAsync("123456", async ct =>
                    {
                        entered.SetResult(true);
                        try { await Task.Delay(-1, ct); }
                        finally { cleaning.SetResult(true); await release.Task; }
                    }, limit.Token);
                    await entered.Task;
                    var denied = await c.StartFarmingAsync("BotA", "123456", journal, false, limit.Token);
                    Assert(denied.SafeError == "Bot busy." && !cleaning.Task.IsCompleted && m.Posts == 1,
                        "unapproved switch interrupted SAM");
                    m.KeepRunning = false;
                    var farm = c.StartFarmingAsync("BotA", "123456", journal, true, limit.Token);
                    await cleaning.Task;
                    var duplicate = await c.StartFarmingAsync("BotA", "123456", journal, true, limit.Token);
                    Assert(duplicate.SafeError == "Bot busy." && m.Posts == 1, "duplicate or premature Start");
                    release.SetResult(true);
                    Throws<OperationCanceledException>(() => sam.GetAwaiter().GetResult());
                    Assert((await farm).Confirmation == ConfirmationStatus.Confirmed && m.Posts == 2 &&
                        m.Command.EndsWith("/Start"), "ASF did not start after cleanup");
                }
                finally
                {
                    release.TrySetResult(true);
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            });

            Check("failed SAM cleanup blocks ASF until journal recovery", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var journal = new FileTransitionJournal(dir);
                var registry = new AccountBindingRegistry();
                registry.Add("123456", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, journal);
                try
                {
                    Assert(await coordinator.RunSamAsync("123456", _ => throw new SteamSessionReleaseException(), none)
                        == ActivityResult.RecoveryRequired, "cleanup error hidden");
                    m.KeepRunning = false;
                    Assert((await c.StartFarmingAsync("BotA", "123456", journal, false, none)).SafeError
                        == "Steam handoff needs recovery." && m.Posts == 1, "ASF started despite uncertainty");
                    Assert(await coordinator.ReconcileAsync("123456", none) == ActivityResult.Completed,
                        "recovery did not settle disconnected bot");
                    Assert((await c.StartFarmingAsync("BotA", "123456", journal, false, none)).Confirmation
                        == ConfirmationStatus.Confirmed, "recovered account did not start");
                }
                finally
                {
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            });

            Check("farm cannot start before all approved game processes exit", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var journal = new FileTransitionJournal(dir);
                var firstExited = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var secondExited = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var releasing = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                m.Online = false;
                m.KeepRunning = false;
                try
                {
                    var r = await c.StartFarmingAsync("BotA", "123456", journal, false, none,
                        _ => Task.FromResult("Game process release needs consent."));
                    Assert(r.SafeError == "Game process release needs consent." && m.Posts == 0,
                        "unapproved release sent ASF Start");

                    var farm = c.StartFarmingAsync("BotA", "123456", journal, true, none, async _ =>
                    {
                        releasing.SetResult(true);
                        await Task.WhenAll(firstExited.Task, secondExited.Task);
                        return null;
                    });
                    await releasing.Task;
                    firstExited.SetResult(true);
                    Assert(m.Posts == 0 && !farm.IsCompleted, "ASF started while another game process was still tracked");
                    var repeat = await c.StartFarmingAsync("BotA", "123456", journal, true, none);
                    Assert(repeat.SafeError == "Bot busy." && m.Posts == 0, "duplicate start during resource release");
                    secondExited.SetResult(true);
                    Assert((await farm).Confirmation == ConfirmationStatus.Confirmed && m.Posts == 1,
                        "ASF did not start automatically following process exit");
                }
                finally
                {
                    firstExited.TrySetResult(true);
                    secondExited.TrySetResult(true);
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            });

            Check("unconfirmed game process exit withholds ASF and leaves handoff reusable", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var journal = new FileTransitionJournal(dir);
                m.Online = false;
                m.KeepRunning = false;
                try
                {
                    var blocked = await c.StartFarmingAsync("BotA", "123456", journal, true, none,
                        _ => Task.FromResult("Game process release not confirmed."));
                    Assert(blocked.SafeError == "Game process release not confirmed." && m.Posts == 0 &&
                        !SteamActivitySwitchSignal.IsFarmModeSelected("BotA"), "failed process exit granted farming");
                    Assert((await c.StartFarmingAsync("BotA", "123456", journal, false, none,
                        _ => Task.FromResult<string>(null))).Confirmation == ConfirmationStatus.Confirmed &&
                        m.Posts == 1, "confirmed exit did not allow a fresh start");

                    var bindings = new AccountBindingRegistry();
                    bindings.Add("123456", "BotA");
                    var sam = new SteamActivityCoordinator(bindings, c, journal);
                    bool action = false;
                    Func<Func<CancellationToken, Task>, CancellationToken, Task> work = (_, ct) =>
                    {
                        Assert(!m.Online, "achievement work preceded release from ASF");
                        action = true;
                        return Task.CompletedTask;
                    };
                    Assert(await sam.RunSamAuthorizedAsync("123456", work, false, none, allowStopAsf: false) ==
                        ActivityResult.ConfirmationRequired && !action, "a later achievement missed new consent");
                    m.KeepRunning = null;
                    Assert(await sam.RunSamAuthorizedAsync("123456", work, true, none) == ActivityResult.Completed && action,
                        "a later achievement could not acquire Steam after confirmed handoff");
                }
                finally
                {
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            });

            Run("game lifetime witnesses only address the chosen account and process", () =>
            {
                string account = Guid.NewGuid().ToString("N");
                Assert(!SteamActivitySwitchSignal.HasGameProcess(account, 1, 10), "an untouched window was marked");
                using (var first = SteamActivitySwitchSignal.TrackGameProcess(account, 1, 10))
                using (var second = SteamActivitySwitchSignal.TrackGameProcess(account, 2, 20))
                {
                    Assert(!SteamActivitySwitchSignal.RequestGameProcessExit(account, 1, 11), "a reused PID was signaled");
                    Assert(!SteamActivitySwitchSignal.RequestGameProcessExit("other-account", 1, 10), "another account was signaled");
                    Assert(!first.WaitOne(0) && !second.WaitOne(0), "unconfirmed windows were asked to exit");
                    Assert(SteamActivitySwitchSignal.RequestGameProcessExit(account, 1, 10) &&
                        first.WaitOne(0) && !second.WaitOne(0), "signal affected an unapproved window");
                }
                Assert(!SteamActivitySwitchSignal.HasGameProcess(account, 1, 10), "exited process still appeared active");
            });

            Check("poll timeout", async (m,c) => {
                m.Ignore = true;
                Assert((await c.StopAsync("BotA", none)).Confirmation == ConfirmationStatus.Timeout && m.Reads > 1, "poll");
            });
            Check("POST shares the confirmation deadline", async (m,c) => {
                m.Block = true;
                Assert((await c.StopAsync("BotA", none)).Confirmation == ConfirmationStatus.Timeout, "POST deadline");
                Assert(m.Posts == 1 && m.Reads == 0, "deadline restarted");
            });
            Check("HTTP failure even if target observed", async (m,c) => {
                m.Reject = true;
                Assert((await c.StopAsync("BotA", none)).Confirmation == ConfirmationStatus.Failed && m.Reads == 1, "HTTP");
            });
            Check("cancel during POST", async (m,c) => {
                using (var cancel = new CancellationTokenSource(2000))
                {
                    m.Block = true;
                    var task = c.StopAsync("BotA", cancel.Token);
                    await m.Sent.Task;
                    cancel.Cancel();
                    Throws<OperationCanceledException>(() => task.GetAwaiter().GetResult());
                }
            });
            foreach (bool lost in new[] { true, false })
                Check(lost ? "IPC loss" : "unknown connection", async (m,c) => {
                    m.Lost = lost;
                    m.Missing = !lost;
                    Assert((await c.StopAsync("BotA", none)).Confirmation == ConfirmationStatus.Unknown, "unknown");
                });
            Check("fresh write check rejects disconnected IPC before mutation", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry();
                registry.Add("write-check", "BotA");
                var journal = new FileTransitionJournal(dir);
                var coordinator = new SteamActivityCoordinator(registry, c, journal);
                bool write = false;
                try
                {
                    var run = coordinator.RunSamAuthorizedAsync("write-check", async (verify, ct) =>
                    {
                        m.Lost = true;
                        await verify(ct);
                        write = true;
                    }, none);
                    Assert(await run == ActivityResult.RecoveryRequired, "unknown restoration must require review");
                    Assert(!write && (await journal.ReadAsync("write-check", none)).Stage == "Active", "unsafe write");
                }
                finally { Directory.Delete(dir, true); }
            });
            Check("SAM lease restores connection and original pause without resuming paused bot", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry(); registry.Add("pause-restore", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, new FileTransitionJournal(dir));
                m.Paused = true; m.StopClearsPaused = true;
                try
                {
                    Assert(await coordinator.RunSamAsync("pause-restore", t => Task.CompletedTask, none) == ActivityResult.Completed, "operation result");
                    Assert(m.Online && m.Paused, "original connected and paused state must be restored");
                    Assert(m.Posts == 3 && m.Command.EndsWith("/Pause"), "expected Stop, Start, Pause restoration");
                }
                finally { Directory.Delete(dir, true); }
            });
            Check("confirmed ASF switch cancels SAM lease and leaves farming stopped", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry(); registry.Add("farm-switch", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, new FileTransitionJournal(dir));
                var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                try
                {
                    var run = coordinator.RunSamAuthorizedAsync("farm-switch", async (verify, ct) =>
                    {
                        entered.TrySetResult(true);
                        await Task.Delay(Timeout.Infinite, ct);
                    }, true, none);
                    await entered.Task;
                    SteamActivitySwitchSignal.SetFarmModeSelected("BotA");
                    Assert(SteamActivitySwitchSignal.Request("BotA"), "switch request reaches active SAM lease");
                    try { await run; throw new Exception("Expected the in-flight SAM operation to be canceled."); }
                    catch (OperationCanceledException) { }
                    Assert(!m.Online && m.Posts == 1 && m.Command.EndsWith("/Stop"), "farm must remain stopped after the confirmed switch");
                    Assert((await new FileTransitionJournal(dir).ReadAsync("farm-switch", none)).Stage == "Completed", "transition journal completed");
                }
                finally
                {
                    SteamActivitySwitchSignal.ClearFarmModeSelected("BotA");
                    Directory.Delete(dir, true);
                }
            });
            Check("SAM lease does not start ASF that was initially disconnected", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry(); registry.Add("offline-restore", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, new FileTransitionJournal(dir));
                m.Online = false;
                try
                {
                    Assert(await coordinator.RunSamAsync("offline-restore", t => Task.CompletedTask, none) == ActivityResult.Completed, "operation result");
                    Assert(!m.Online && m.Posts == 0, "offline bot must remain offline");
                }
                finally { Directory.Delete(dir, true); }
            });
            Check("SAM lease withholds Stop if an initially offline bot reconnects externally", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry(); registry.Add("offline-conflict", "BotA");
                var coordinator = new SteamActivityCoordinator(registry, c, new FileTransitionJournal(dir));
                m.Online = false;
                try
                {
                    Assert(await coordinator.RunSamAsync("offline-conflict", t => { m.Online = true; return Task.CompletedTask; }, none) == ActivityResult.RecoveryRequired, "external reconnection requires review");
                    Assert(m.Posts == 0 && m.Online, "do not stop externally reconnected bot");
                }
                finally { Directory.Delete(dir, true); }
            });
            Check("journal resumes a confirmed pause restoration after restart", async (m,c) =>
            {
                string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                var registry = new AccountBindingRegistry(); registry.Add("pause-recovery", "BotA");
                var journal = new FileTransitionJournal(dir);
                var coordinator = new SteamActivityCoordinator(registry, c, journal);
                m.Online = true; m.Paused = false;
                try
                {
                    await journal.WriteAsync(new TransitionRecord
                    {
                        AccountKey = "pause-recovery", BotName = "BotA", OriginalConnected = true,
                        OriginalPaused = true, Target = ActivityEngine.Sam, StartedUtc = DateTime.UtcNow,
                        Stage = "RestoringFarmPause", RecoveryState = "Restoring"
                    }, none);
                    Assert(await coordinator.ReconcileAsync("pause-recovery", none) == ActivityResult.Completed, "reconcile result");
                    Assert(m.Online && m.Paused && m.Posts == 1 && m.Command.EndsWith("/Pause"), "pause restoration");
                }
                finally { Directory.Delete(dir, true); }
            });

            foreach (var scenario in new[] { "stop and nested conflict", "unknown", "timeout", "cancel", "exception",
                "corrupt", "restart", "journal conflict", "unbound", "paused" })
                Check("session " + scenario, async (m,c) =>
                {
                    string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                    string key = Guid.NewGuid().ToString("N");
                    var registry = new AccountBindingRegistry();
                    registry.Add(key, "BotA");
                    var journal = new FileTransitionJournal(dir);
                    var coordinator = new SteamActivityCoordinator(registry,c,journal);
                    Func<CancellationToken,Task> forbidden = t => throw new Exception("unexpected lease");
                    try
                    {
                        if (scenario == "unbound")
                            Assert(await coordinator.RunSamAsync("missing", forbidden, none) == ActivityResult.Unbound, scenario);
                        else if (scenario == "unknown" || scenario == "timeout")
                        {
                            m.Missing = scenario == "unknown";
                            m.Ignore = !m.Missing;
                            Assert(await coordinator.RunSamAsync(key, forbidden, none) == ActivityResult.Unknown, scenario);
                        }
                        else if (scenario == "corrupt")
                        {
                            File.WriteAllText(journal.Location(key), "partial");
                            Assert(await coordinator.RunSamAsync(key, forbidden, none) == ActivityResult.RecoveryRequired, scenario);
                        }
                        else
                        {
                            m.Paused = scenario == "paused";
                            using (var cancel = new CancellationTokenSource())
                            {
                                var run = coordinator.RunSamAsync(key, async t =>
                                {
                                    Assert(!m.Online && m.Command.EndsWith("/Stop") && m.Reads >= 3, "Stop before lease");
                                    Assert((await journal.ReadAsync(key,t)).Stage == "Active", "journal");
                                    Assert((await c.StartAsync("BotA",t)).Confirmation == ConfirmationStatus.Failed, "concurrent Start");
                                    Assert(await coordinator.RunSamAsync(key, forbidden,t) == ActivityResult.Busy, "nested");
                                    if (scenario == "cancel") { cancel.Cancel(); t.ThrowIfCancellationRequested(); }
                                    if (scenario == "journal conflict") m.Reject = true;
                                    if (scenario == "exception" || scenario == "restart" || scenario == "journal conflict")
                                        throw new ApplicationException();
                                },cancel.Token);
                                if (scenario == "cancel") Throws<OperationCanceledException>(() => run.GetAwaiter().GetResult());
                                else if (scenario == "journal conflict")
                                    Assert(run.GetAwaiter().GetResult() == ActivityResult.RecoveryRequired, scenario);
                                else if (scenario == "exception" || scenario == "restart")
                                    Throws<ApplicationException>(() => run.GetAwaiter().GetResult());
                                else Assert(await run == ActivityResult.Completed, "complete");
                            }
                            var next = new SteamActivityCoordinator(registry,c,new FileTransitionJournal(dir));
                            if (scenario == "journal conflict")
                            {
                                m.Reject = false;
                                Assert(await next.ReconcileAsync(key, none) == ActivityResult.Completed, "restore after confirmed IPC returns");
                                Assert(m.Online, "original connection restored");
                            }
                            else if (scenario == "cancel" || scenario == "exception" || scenario == "restart")
                            {
                                Assert((await journal.ReadAsync(key, none)).Stage == "Completed", "restoration journal");
                                Assert(m.Online, "original connection restored");
                            }
                            else
                            {
                                Assert(await next.RunSamAsync(key,t => Task.CompletedTask,none) == ActivityResult.Completed, "released");
                            }
                            Assert(m.Posts == (scenario == "journal conflict" ? 2 :
                                scenario == "cancel" || scenario == "exception" || scenario == "restart" ? 2 : 4), "unexpected restore command count " + m.Posts);
                        }
                    }
                    finally { Directory.Delete(dir,true); }
                });
            foreach (bool reconnect in new[] { false, true })
                Check(reconnect ? "active lease cancels on external reconnect" : "active lease cancels on IPC loss", async (m,c) =>
                {
                    string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                    var bindings = new AccountBindingRegistry();
                    bindings.Add("monitor", "BotA");
                    var journal = new FileTransitionJournal(dir);
                    var coordinator = new SteamActivityCoordinator(bindings, c, journal);
                    try
                    {
                        using (var limit = new CancellationTokenSource(8000))
                        {
                            var run = coordinator.RunSamAuthorizedAsync("monitor", async (verify, ct) =>
                            {
                                await verify(ct);
                                if (reconnect) m.Online = true; else m.Lost = true;
                                await Task.Delay(-1, ct);
                            }, limit.Token);
                            if (reconnect) Throws<OperationCanceledException>(() => run.GetAwaiter().GetResult());
                            else Assert(run.GetAwaiter().GetResult() == ActivityResult.RecoveryRequired, "lost IPC must require recovery");
                            Assert(!limit.IsCancellationRequested, "monitor timeout");
                        }
                        Assert((await journal.ReadAsync("monitor", none)).Stage == (reconnect ? "Completed" : "Active"), "recovery journal stage");
                        Assert(await coordinator.ReconcileAsync("monitor", none) ==
                            (reconnect ? ActivityResult.Completed : ActivityResult.Unknown), "reconcile result");
                    }
                    finally { Directory.Delete(dir, true); }
                });
        }
    }
}
