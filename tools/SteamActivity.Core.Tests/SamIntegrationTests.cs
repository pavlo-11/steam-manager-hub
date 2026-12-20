using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SamModernScheduler1111;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        private static void SamIntegrationTests()
        {
            Run("farm dashboard shows live queue only for the matching Steam account", () => WithSettings((service, directory) =>
            {
                var settings = new AsfIntegration.Settings { Enabled = true };
                settings.Bindings.Add("12345", "BotA");
                const string body = "{\"Success\":true,\"Result\":{\"BotA\":{\"SteamID\":\"12345\",\"IsConnectedAndLoggedOn\":true," +
                    "\"CardsFarmer\":{\"NowFarming\":true,\"Paused\":false,\"CurrentGamesFarming\":[{\"AppID\":10,\"CardsRemaining\":2}]," +
                    "\"GamesToFarm\":[{\"AppID\":10,\"CardsRemaining\":2,\"HoursPlayed\":1.5},{}],\"TimeRemaining\":\"00:25:00\"}}}}";
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(new Uri(settings.Address), null,
                    TimeSpan.FromSeconds(1), new StopHandler(request => new HttpResponseMessage(HttpStatusCode.OK)
                    { Content = new StringContent(body) }))))
                {
                    var matching = bridge.GetAuthPromptAsync(settings, "12345", CancellationToken.None).GetAwaiter().GetResult();
                    Assert(matching.Farm == "Farming" && matching.CurrentGamesFarming.Single().CardsRemaining == 2 &&
                        matching.GamesToFarm[0].HoursPlayed == 1.5f && matching.GamesToFarm[1] == null &&
                        matching.EstimatedFarmSeconds == 1500, "queue data or unknown value was lost");
                    settings.Bindings.Clear();
                    settings.Bindings.Add("99999", "BotA");
                    var foreign = bridge.GetAuthPromptAsync(settings, "99999", CancellationToken.None).GetAwaiter().GetResult();
                    Assert(foreign.Available && foreign.GamesToFarm == null && foreign.CurrentGamesFarming == null &&
                        foreign.EstimatedFarmSeconds == null, "foreign queue leaked or IPC status changed");
                }
            }));

            Run("managed ASF refuses enabled configs without changing them", () => WithSettings((service, directory) =>
            {
                string path = Path.Combine(directory, "BotA.json");
                const string config = "{\"Enabled\":true,\"OtherSetting\":42}";
                File.WriteAllText(path, config);
                Throws<InvalidOperationException>(() => AsfIntegration.RequireManualBots(directory));
                Assert(File.ReadAllText(path) == config, "configuration changed");
                File.WriteAllText(path, config.Replace("true", "false"));
                AsfIntegration.RequireManualBots(directory);
            }));

            Run("bundled ASF receives a one-time five-second farming delay without replacing user settings", () => WithSettings((service, directory) =>
            {
                string configDirectory = Path.Combine(directory, "bundled-config");
                Directory.CreateDirectory(configDirectory);
                string configPath = Path.Combine(configDirectory, "ASF.json");
                File.WriteAllText(configPath, "{\"IPCPassword\":\"preserve-me\",\"OtherSetting\":42,\"MinFarmingDelayAfterBlock\":60}");
                AsfIntegration.InitializeBundledConfig(configDirectory);
                string configured = File.ReadAllText(configPath);
                Assert(configured.Contains("\"IPCPassword\":\"preserve-me\"") && configured.Contains("\"OtherSetting\":42") &&
                    configured.Contains("\"MinFarmingDelayAfterBlock\":5"), "first managed launch did not apply 5 while preserving existing fields");
                File.WriteAllText(configPath, configured.Replace("\"MinFarmingDelayAfterBlock\":5", "\"MinFarmingDelayAfterBlock\":60"));
                AsfIntegration.InitializeBundledConfig(configDirectory);
                Assert(File.ReadAllText(configPath).Contains("\"MinFarmingDelayAfterBlock\":60"),
                    "manual return to standard delay was overwritten after initialization");
                Assert(AsfIntegration.IsBundledAsfExecutable(AsfIntegration.BundledExecutablePath), "bundled executable was not recognized");
                Assert(!AsfIntegration.IsBundledAsfExecutable(Path.Combine(directory, "external", "ArchiSteamFarm.exe")),
                    "external ASF was recognized as bundled");
            }));

            Run("background ASF launch tracks delayed IPC, loss and process exit", () => WithSettings((service, directory) =>
            {
                string child = Path.Combine(directory, "ArchiSteamFarm.exe");
                File.Copy(typeof(Program).Assembly.Location, child);
                File.Copy(typeof(AsfIpcReadClient).Assembly.Location, Path.Combine(directory, "Sam.SteamActivity.Core.dll"));
                var settings = new AsfIntegration.Settings { ExecutablePath = child };
                int ipcUp = 0;
                using (var lifetime = new CancellationTokenSource())
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri(settings.Address), null, TimeSpan.FromSeconds(1),
                    new StopHandler(request => Volatile.Read(ref ipcUp) == 1
                        ? new HttpResponseMessage(HttpStatusCode.OK) : throw new HttpRequestException()))))
                {
                    try
                    {
                        Assert(bridge.QueueLaunch(settings, lifetime.Token).Contains("принята"), "missing acknowledgement");
                        Assert(bridge.QueueLaunch(settings, lifetime.Token).Contains("отслеживается"), "duplicate launch queued");
                        Assert(SpinWait.SpinUntil(() => bridge.GetLaunchStatus(settings)?.Contains("инициализация процесса") == true,
                            4500), "initialization was not observable: " + bridge.GetLaunchStatus(settings));
                        Volatile.Write(ref ipcUp, 1);
                        Assert(SpinWait.SpinUntil(() => bridge.GetLaunchStatus(settings)?.Contains("IPC доступен") == true, 2500),
                            "IPC recovery not observed");
                        Volatile.Write(ref ipcUp, 0);
                        Assert(SpinWait.SpinUntil(() => bridge.GetLaunchStatus(settings)?.Contains("IPC потеряна") == true, 4000),
                            "IPC loss not observed");
                        File.WriteAllText(Path.Combine(directory, "mock-exit"), "");
                        Assert(SpinWait.SpinUntil(() => bridge.GetAsfProcessStatus().Contains("код 23"), 3500), "process exit not retained");
                    }
                    finally
                    {
                        File.WriteAllText(Path.Combine(directory, "mock-exit"), "");
                        SpinWait.SpinUntil(() => bridge.GetAsfProcessStatus().Contains("ASF завершён"), 5000);
                        lifetime.Cancel();
                    }
                }
                var report = Directory.GetFiles(Path.Combine(directory, "asf-launch"), "*.json").Single();
                string contents = File.ReadAllText(report);
                Assert(contents.Contains("\"ExitCode\":23") && contents.Contains("IpcVerified") &&
                    contents.Contains("NoConfirmedCause"), "missing durable exit details");
            }));

            Run("Steam Guard requests survive stopped snapshots and IPC gaps", () => WithSettings((service, directory) =>
            {
                foreach (int type in new[] { 3, 5, 7 })
                {
                    var settings = new AsfIntegration.Settings { Enabled = true };
                    settings.Bindings.Add("1", "BotA");
                    int sample = type;
                    using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                        new Uri(settings.Address), null, TimeSpan.FromSeconds(1), new StopHandler(request =>
                        {
                            if (sample < 0) throw new HttpRequestException();
                            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(
                                "{\"Success\":true,\"Result\":{\"BotA\":{\"IsConnectedAndLoggedOn\":false,\"KeepRunning\":false,\"RequiredInput\":" +
                                sample + "}}}") };
                        }))))
                    {
                        Func<AsfIntegration.AuthPrompt> read = () => bridge.GetAuthPromptAsync(settings, "1", CancellationToken.None).GetAwaiter().GetResult();
                        Assert(read().Type == type, "request was not detected");
                        sample = -1;
                        var unavailable = read();
                        Assert(!unavailable.Available && unavailable.Type == type, "IPC gap lost prompt");
                        sample = 0;
                        Assert(read().Type == type, "stopped bot lost prompt");
                    }
                }
            }));

            Run("ASF snapshots serialize reads and discard a stale Steam Guard result", () => WithSettings((service, directory) =>
            {
                var settings = new AsfIntegration.Settings { Enabled = true };
                settings.Bindings.Add("1", "BotA");
                var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int reads = 0, current = 1;
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri(settings.Address), null, TimeSpan.FromSeconds(5), new SnapshotHandler(async () =>
                    {
                        if (Interlocked.Increment(ref reads) == 1)
                        {
                            await release.Task.ConfigureAwait(false);
                            return "{\"Success\":true,\"Result\":{\"BotA\":{\"IsConnectedAndLoggedOn\":false,\"KeepRunning\":true,\"RequiredInput\":7}}}";
                        }
                        return "{\"Success\":true,\"Result\":{\"BotA\":{\"IsConnectedAndLoggedOn\":true,\"KeepRunning\":true," +
                            "\"CardsFarmer\":{\"Paused\":false,\"NowFarming\":true}}}}";
                    }))))
                {
                    var first = bridge.GetAuthPromptAsync(settings, "1", CancellationToken.None, () => Volatile.Read(ref current) == 1);
                    var next = bridge.GetAuthPromptAsync(settings, "1", CancellationToken.None);
                    Assert(Volatile.Read(ref reads) == 1, "overlapping IPC requests");
                    Volatile.Write(ref current, 0);
                    release.SetResult(true);
                    Assert(first.GetAwaiter().GetResult() == null, "stale snapshot published");
                    var snapshot = next.GetAwaiter().GetResult();
                    Assert(snapshot.Ipc == "Success" && snapshot.Steam == "Connected" && snapshot.Farm == "Farming" &&
                        snapshot.Available && snapshot.Type == 0, "missing coherent farming status");
                }
            }));

            Run("DeviceConfirmation can be submitted only during the active request", () =>
            {
                var prompt = new AsfIntegration.AuthPrompt { Available = true, Type = 7, CanConfirmDevice = true };
                Assert(AsfIntegration.CanSubmitPrompt(prompt, 7), "active confirmation rejected");
                Assert(!AsfIntegration.CanSubmitPrompt(prompt, 5), "active confirmation accepted an unsolicited code");
                prompt.CanConfirmDevice = false;
                prompt.Stopped = true;
                Assert(!AsfIntegration.CanSubmitPrompt(prompt, 7) && AsfIntegration.CanSubmitPrompt(prompt, 5),
                    "stopped confirmation did not switch to code fallback");
                prompt.Available = false;
                Assert(!AsfIntegration.CanSubmitPrompt(prompt, 5), "input accepted without a fresh snapshot");
            });

            Run("SAM conflict probe does not request handoff", () =>
            {
                string bot = "Test" + Guid.NewGuid().ToString("N");
                Assert(!SteamActivitySwitchSignal.HasActiveSam(bot), "idle account reported a conflict");
                using (var signal = SteamActivitySwitchSignal.BeginSam(bot))
                {
                    Assert(SteamActivitySwitchSignal.HasActiveSam(bot), "active SAM operation not detected");
                    Assert(!signal.IsRequested, "status probe requested a handoff without consent");
                }
                Assert(!SteamActivitySwitchSignal.HasActiveSam(bot), "ended SAM operation still reported");
            });
            Run("parallel game-time process markers stop independently and release with their AppID witnesses", () =>
            {
                using (var process = System.Diagnostics.Process.GetCurrentProcess())
                {
                    string account = "76561198000000000";
                    int pid = process.Id;
                    long started = process.StartTime.ToUniversalTime().Ticks;
                    int secondPid = pid + 100000;
                    long secondStarted = started + 1;
                    using (var firstGame = SteamActivitySwitchSignal.TrackGameProcess(account, pid, started))
                    using (var firstTime = SteamActivitySwitchSignal.TrackGameTimeProcess(account, pid, started))
                    using (var secondGame = SteamActivitySwitchSignal.TrackGameProcess(account, secondPid, secondStarted))
                    using (var secondTime = SteamActivitySwitchSignal.TrackGameTimeProcess(account, secondPid, secondStarted))
                    {
                        Assert(SteamActivitySwitchSignal.HasGameProcess(account, pid, started), "ordinary process witness missing");
                        Assert(SteamActivitySwitchSignal.HasGameTimeProcess(account, pid, started), "typed time-session marker missing");
                        Assert(SteamActivitySwitchSignal.HasGameProcess(account, secondPid, secondStarted), "second process witness missing");
                        Assert(SteamActivitySwitchSignal.HasGameTimeProcess(account, secondPid, secondStarted), "second typed marker missing");
                        Assert(SteamActivitySwitchSignal.RequestGameProcessExit(account, pid, started), "individual stop signal was not delivered");
                        Assert(firstGame.WaitOne(0) && !firstTime.WaitOne(0), "first session did not receive its process stop signal");
                        Assert(!secondGame.WaitOne(0) && !secondTime.WaitOne(0), "stopping one session signaled another session");
                    }
                    Assert(!SteamActivitySwitchSignal.HasGameProcess(account, pid, started), "ordinary process witness leaked");
                    Assert(!SteamActivitySwitchSignal.HasGameTimeProcess(account, pid, started), "typed time-session marker leaked");
                    Assert(!SteamActivitySwitchSignal.HasGameProcess(account, secondPid, secondStarted), "second process witness leaked");
                    Assert(!SteamActivitySwitchSignal.HasGameTimeProcess(account, secondPid, secondStarted), "second typed marker leaked");
                }
            });

            Run("Steam activity projection ends occupied wait from current ASF state", () => WithSettings((service, directory) =>
            {
                var bot = new AsfIntegration.AuthPrompt { Available = true, Ipc = "Success",
                    Steam = "Connected", Farm = "Idle", KeepRunning = true, IsPlayingPossible = false };
                AsfIntegration.ActivityView Project(long now, AsfIntegration.ActivityView prior = null,
                    bool? internet = true, bool active = false, string switching = null) =>
                    AsfIntegration.BuildActivity("123456", bot, true, true, internet, active, switching, now, prior);

                var waiting = Project(1000);
                Assert(waiting.Kind == "occupied" && waiting.Since == 1000, "missing wait start");
                waiting = Project(70000, waiting);
                Assert(waiting.Kind == "occupied" && waiting.Since == 1000, "long wait reset or expired");
                service.PublishActivity(waiting);
                using (var otherWindow = new AsfIntegration(directory))
                {
                    Assert(otherWindow.ReadActivity("123456", 71000)?.Since == 1000, "child reset the shared clock");
                    Assert(otherWindow.ReadActivity("123456", 83000) == null, "stale farm view allowed");
                    Assert(otherWindow.ReadActivity("234567", 71000) == null, "foreign account view allowed");
                }
                bot.IsPlayingPossible = true;
                var free = Project(72000, waiting);
                Assert(free.Kind == "connected" && free.Since == null, "release did not end wait");
                bot.IsPlayingPossible = false;
                bot.Farm = "Farming";
                var farm = Project(73000, free);
                Assert(farm.Kind == "farm" && !farm.Since.HasValue, "current farming did not override occupied flag");
                Assert(Project(74000, farm, false).Kind == "offline", "local IPC hid internet loss");
                bot.Steam = "Disconnected";
                var lost = Project(75000, farm);
                Assert(lost.Kind == "lost" && lost.Since == null, "confirmed Steam loss retained farm");
                Assert(Project(76000, lost).Kind == "reconnecting", "missing reconnection state");
                bot.Steam = "Connected";
                bot.Farm = "Paused";
                Assert(Project(77000, lost).Kind == "paused", "paused bot displayed as waiting");
                Assert(Project(78000, lost, active: true).Kind == "sam", "local activity state lost");
                Assert(Project(79000, lost, switching: "toSam").Since == 79000 &&
                    Project(80000, lost, switching: "toAsf").Kind == "toAsf", "switching directions collapsed");
                bot.Available = false;
                Assert(Project(81000, farm).Kind == "error", "failed IPC kept the old farm state");
            }));

            Run("ASF preparation starts a separate clock and preserves cancellation across phases", () => WithSettings((service, directory) =>
            {
                var bot = new AsfIntegration.AuthPrompt { Available = true, Ipc = "Success", Steam = "Connected", Farm = "Idle",
                    IsPlayingPossible = false, KeepRunning = true };
                AsfIntegration.ActivityView Project(long now, AsfIntegration.ActivityView previous) =>
                    AsfIntegration.BuildActivity("12345", bot, true, true, true, false, null, now, previous);
                var occupied = Project(1000, null);
                bot.IsPlayingPossible = true;
                var freeWithoutQueue = Project(2000, occupied);
                Assert(freeWithoutQueue.Kind == "connected" && !freeWithoutQueue.Since.HasValue, "invented preparation for an empty queue");
                bot.PreparingFarm = true;
                var preparing = Project(3000, occupied);
                Assert(preparing.Kind == "preparing" && preparing.Since == 3000 && preparing.FarmWaitSince == occupied.FarmWaitSince,
                    "phase and cancellation clocks were not separated");
                Assert(!preparing.AfterSamHandoff, "ordinary preparation was marked as a session handoff");
                preparing = Project(78000, preparing);
                Assert(preparing.Since == 3000, "preparation reset or timed out");
                service.PublishActivity(preparing);
                using (var child = new AsfIntegration(directory))
                    Assert(child.ReadActivity("12345", 78001)?.Since == 3000, "shared profile lost the preparation clock");
                bot.Farm = "Farming";
                var active = Project(79000, preparing);
                Assert(active.Kind == "farm" && !active.Since.HasValue && !active.FarmWaitSince.HasValue,
                    "confirmed farming did not clear pending state");
                bot.Available = false;
                Assert(Project(80000, preparing).Kind == "error", "IPC loss retained preparation");
            }));

            Run("ASF preparation identifies the post-SAM Steam cooldown", () => WithSettings((service, directory) =>
            {
                var bot = new AsfIntegration.AuthPrompt { Available = true, Ipc = "Success", Steam = "Connected",
                    Farm = "Idle", KeepRunning = true, PreparingFarm = true, IsPlayingPossible = true };
                var handoff = AsfIntegration.BuildActivity("12345", bot, true, true, true, false,
                    "toAsf", 1000, null);
                var preparing = AsfIntegration.BuildActivity("12345", bot, true, true, true, false,
                    null, 2000, handoff);
                Assert(preparing.Kind == "toAsf" && preparing.Phase == "preparing" && preparing.AfterSamHandoff &&
                    preparing.FarmWaitSince == handoff.Since, "SAM-to-ASF preparation did not retain a unified switch status and cancellation clock");
                bot.PreparingFarm = false;
                bot.IsPlayingPossible = false;
                var occupied = AsfIntegration.BuildActivity("12345", bot, true, true, true, false,
                    null, 3000, preparing);
                Assert(occupied.Kind == "toAsf" && occupied.Phase == "occupied" && occupied.FarmWaitSince == handoff.Since,
                    "Steam account release was shown as a separate state during the handoff");
                bot.IsPlayingPossible = true;
                bot.Farm = "Farming";
                var farm = AsfIntegration.BuildActivity("12345", bot, true, true, true, false,
                    null, 4000, occupied);
                Assert(farm.Kind == "farm" && farm.FarmWaitSince == null && !farm.AfterSamHandoff,
                    "confirmed farming did not immediately finish the switch status");
                Assert(!AsfIntegration.BuildActivity("12345", bot, true, true, true, false,
                    null, 3000, null).AfterSamHandoff, "normal ASF preparation received the cooldown label");
            }));

            Run("achievement stats remain independent when ASF is absent or not bound", () => WithSettings((service, directory) =>
            {
                var settings = service.Load();
                Assert(AsfIntegration.ResolveGameSteamRoute(false, false, null) == AsfIntegration.GameSteamRoute.Independent,
                    "missing ASF was treated as a Steam conflict");
                Assert(AsfIntegration.ResolveGameSteamRoute(true, false, false) == AsfIntegration.GameSteamRoute.Independent,
                    "disconnected unconfigured ASF blocked the SAM session");
                Assert(AsfIntegration.ResolveGameSteamRoute(true, false, true) == AsfIntegration.GameSteamRoute.HandoffRequired,
                    "confirmed active ASF session did not require handoff");
                Assert(AsfIntegration.ResolveGameSteamRoute(true, true, false) == AsfIntegration.GameSteamRoute.HandoffRequired,
                    "enabled ASF handoff lost its existing coordinator protection");
                Assert(AsfIntegration.ResolveGameSteamRoute(true, false, null) == AsfIntegration.GameSteamRoute.HandoffUnknown,
                    "unknown active ASF session was treated as free");
                Assert(!AsfIntegration.RequiresAsfHandoff(settings, "12345"), "fresh installation unexpectedly requires ASF");
            }));

            Run("Preparing ASF suppresses Start twice and the existing cancel stops the bot", () => WithSettings((service, directory) =>
            {
                var mock = new Mock { Online = true, KeepRunning = true, HasQueuedGames = true, PlayingPossible = true };
                var settings = service.Load();
                settings.Enabled = true;
                settings.Bindings.Add("12345", "BotA");
                service.Save(settings);
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri(settings.Address), null, TimeSpan.FromSeconds(2), mock)))
                {
                    Assert(bridge.GetAuthPromptAsync(settings, "12345", CancellationToken.None).GetAwaiter().GetResult().PreparingFarm,
                        "the ASF queue was not mapped to preparation");
                    foreach (string command in new[] { "start", "resume" })
                        Assert(bridge.ControlAsync("12345", command, CancellationToken.None).GetAwaiter().GetResult().Contains("готовит фарм"),
                            "pending start was not recognized");
                    Assert(mock.Posts == 0, "duplicate command reached ASF");
                    Assert(bridge.ControlAsync("12345", "stop", CancellationToken.None).GetAwaiter().GetResult().StartsWith("Команда подтверждена."),
                        "preparation could not be cancelled");
                    Assert(mock.Posts == 1 && mock.Command.EndsWith("/Stop") && mock.KeepRunning == false,
                        "cancel did not prevent automatic start");
                }
            }));

            Run("Cancelling occupied farm uses Stop and confirms it cannot resume unattended", () => WithSettings((service, directory) =>
            {
                var mock = new Mock { Online = true, KeepRunning = false };
                var settings = service.Load();
                settings.Enabled = true;
                settings.Bindings.Add("12345", "BotA");
                service.Save(settings);
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri(settings.Address), null, TimeSpan.FromSeconds(2), mock)))
                {
                    string result = bridge.ControlAsync("12345", "stop", CancellationToken.None).GetAwaiter().GetResult();
                    Assert(result.StartsWith("Команда подтверждена.", StringComparison.Ordinal) &&
                        mock.Posts == 1 && mock.Command.EndsWith("/Stop") && !mock.Online,
                        "cancel did not confirm bot stop");
                }
            }));

            Run("SAM settings default to disabled without ASF", () => WithSettings((service, directory) =>
                Assert(!service.Load().Enabled, "default mode")));
            Run("SAM repairs an empty ASF path and saves without a bot binding", () => WithSettings((service, directory) =>
            {
                File.WriteAllText(Path.Combine(directory, "asf-settings.json"), "{\"ExecutablePath\":\"\"}");
                var previous = service.Load();
                var next = service.Load();
                Assert(next.ExecutablePath == Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "ASF", "ArchiSteamFarm.exe"), "bundled executable path");
                next.Enabled = true;
                service.Save(next, previous);
                Assert(service.Load().Enabled && service.Load().Bindings.Count == 0, "persisted setup before bot creation");
            }));
            Run("SAM settings round trip and binding removal", () => WithSettings((service, directory) =>
            {
                var settings = service.Load();
                settings.Enabled = true;
                settings.ExecutablePath = @"C:\ASF\ArchiSteamFarm.exe";
                settings.LeaveRunningOnSamClose = true;
                settings.Bindings.Add("12345", "SandboxBot");
                service.Save(settings);
                settings = service.Load();
                Assert(settings.Enabled && settings.Bindings["12345"] == "SandboxBot" &&
                    settings.ExecutablePath == @"C:\ASF\ArchiSteamFarm.exe" && settings.LeaveRunningOnSamClose, "persisted ASF preferences");
                settings.Bindings.Remove("12345");
                service.Save(settings);
                Assert(service.Load().Bindings.Count == 0, "persisted removal");
            }));
            Run("SAM settings cannot change during game session", () => WithSettings((service, directory) =>
            {
                using (service.OpenSession())
                using (service.OpenSession())
                    Throws<IOException>(() => service.Save(new AsfIntegration.Settings()));
                service.Save(new AsfIntegration.Settings());
            }));
            Run("SAM settings retain distinct bots and reject duplicate bot bindings", () => WithSettings((service, directory) =>
            {
                var settings = service.Load();
                settings.Bindings.Add("12345", "SandboxBot");
                settings.Bindings.Add("54321", "OtherBot");
                service.Save(settings);
                var saved = service.Load();
                Assert(saved.Bindings.Count == 2 && saved.Bindings["54321"] == "OtherBot", "keeps distinct bot bindings");
                saved.Bindings["54321"] = "sandboxbot";
                Throws<InvalidOperationException>(() => service.Save(saved));
            }));
            Run("SAM rejects stale settings edits and malformed JSON", () => WithSettings((service, directory) =>
            {
                var original = service.Load();
                var next = service.Load();
                next.Enabled = true;
                service.Save(next, original);
                Throws<IOException>(() => service.Save(original, original));
                Assert(service.Load().Enabled, "stale overwrite");
                File.WriteAllText(Path.Combine(directory, "asf-settings.json"), "null");
                Throws<InvalidDataException>(() => service.Load());
            }));
            Run("SAM cancellation retains ownership until operation cleanup finishes", () => WithSettings((service, directory) =>
            {
                var mock = new Mock();
                var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                var cleanup = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock)))
                using (var cancel = new CancellationTokenSource())
                {
                    var settings = service.Load();
                    settings.Bindings.Add("12345", "BotA");
                    var running = bridge.RunAuthorizedAsync(settings, "12345", async (verify, ct) =>
                    {
                        entered.SetResult(true);
                        await cleanup.Task;
                        ct.ThrowIfCancellationRequested();
                    }, cancel.Token);
                    try
                    {
                        Assert(entered.Task.Wait(3000), "lease entry");
                        cancel.Cancel();
                        Assert(!running.IsCompleted, "operation still cleaning up");
                        using (var probe = new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock))
                            Assert(new AsfBotControl(probe).StartAsync("BotA", CancellationToken.None).Result.Confirmation ==
                                ConfirmationStatus.Failed, "lease released early");
                    }
                    finally
                    {
                        cleanup.TrySetResult(true);
                        Throws<OperationCanceledException>(() => running.GetAwaiter().GetResult());
                    }
                    Assert(mock.Posts == 2, "expected stop and state restoration");
                }
            }));
            Run("DPAPI round trip keeps test secret out of settings JSON", () => WithSettings((service, directory) =>
            {
                const string testSecret = "synthetic_asf_secret";
                var settings = service.Load();
                settings.SetPassword(testSecret);
                service.Save(settings);
                Assert(!File.ReadAllText(Path.Combine(directory, "asf-settings.json")).Contains(testSecret), "plaintext");
                Assert(service.Load().GetPassword() == testSecret, "DPAPI round trip");
            }));
            Run("SAM IPC adapter blocks unavailable and unknown bot", () => WithSettings((service, directory) =>
            {
                var mock = new Mock { Lost = true };
                using (var bridge = new AsfIntegration(directory, _ => new AsfIpcReadClient(
                    new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock)))
                {
                    var settings = service.Load();
                    settings.Bindings.Add("12345", "BotA");
                    Assert(bridge.RunAsync(settings, "12345", _ => throw new Exception("lease granted"), CancellationToken.None)
                        .GetAwaiter().GetResult() == ActivityResult.Unknown, "unavailable");
                    mock.Lost = false;
                    mock.Missing = true;
                    Assert(bridge.RunAsync(settings, "12345", _ => throw new Exception("lease granted"), CancellationToken.None)
                        .GetAwaiter().GetResult() == ActivityResult.Unknown, "unknown");
                    Assert(mock.Posts == 0, "unexpected command");
                }
            }));
            Run("SAM IPC adapter holds lease and reuses client", () => WithSettings((service, directory) =>
            {
                var mock = new Mock();
                int clients = 0;
                using (var bridge = new AsfIntegration(directory, _ =>
                {
                    clients++;
                    return new AsfIpcReadClient(new Uri("http://localhost"), null, TimeSpan.FromSeconds(2), mock);
                }))
                {
                    var settings = service.Load();
                    settings.Bindings.Add("12345", "BotA");
                    for (int i = 0; i < 2; i++)
                        Assert(bridge.RunAsync(settings, "12345", _ =>
                        {
                            Assert(!mock.Online && mock.Posts % 2 == 1, "disconnection before lease");
                            return Task.CompletedTask;
                        }, CancellationToken.None).GetAwaiter().GetResult() == ActivityResult.Completed, "operation");
                    Assert(clients == 1, "client recreated");
                }
            }));
            Run("ASF process shutdown uses local authenticated Exit IPC", () => WithSettings((service, directory) =>
            {
                string method = null, uri = null, authentication = null;
                using (var bridge = new AsfIntegration(directory, null, () => new StopHandler(request =>
                {
                    method = request.Method.Method;
                    uri = request.RequestUri.AbsoluteUri;
                    request.Headers.TryGetValues("Authentication", out var values);
                    authentication = values?.FirstOrDefault();
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"Success\":true}") };
                })))
                {
                    var settings = service.Load();
                    settings.SetPassword("synthetic_asf_secret");
                    string result = bridge.StopAsfProcessAsync(settings, CancellationToken.None).GetAwaiter().GetResult();
                    Assert(method == "POST", "HTTP method");
                    Assert(uri == "http://localhost:1242/Api/ASF/Exit", "route");
                    Assert(authentication == "synthetic_asf_secret", "auth header");
                    Assert(result.Contains("подтвердил"), "Success envelope confirmation");
                }
            }));
            Run("ASF process shutdown rejects Success=false", () => WithSettings((service, directory) =>
            {
                using (var bridge = new AsfIntegration(directory, null, () => new StopHandler(_ =>
                    new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"Success\":false}") })))
                {
                    var settings = service.Load();
                    settings.SetPassword("synthetic_asf_secret");
                    Assert(bridge.StopAsfProcessAsync(settings, CancellationToken.None).GetAwaiter().GetResult().Contains("не подтвердил"), "Success false accepted");
                }
            }));
            Run("ASF process shutdown refuses non-loopback IPC", () => WithSettings((service, directory) =>
            {
                bool sent = false;
                using (var bridge = new AsfIntegration(directory, null, () => new StopHandler(_ =>
                {
                    sent = true;
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"Success\":true}") };
                })))
                {
                    var settings = service.Load();
                    settings.Address = "http://example.com:1242/";
                    settings.SetPassword("synthetic_asf_secret");
                    Assert(bridge.StopAsfProcessAsync(settings, CancellationToken.None).GetAwaiter().GetResult().Contains("Неверный"), "remote host accepted");
                    Assert(!sent, "request sent to non-loopback host");
                }
            }));
        }

        private static void WithSettings(Action<AsfIntegration, string> action)
        {
            var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try { using (var service = new AsfIntegration(directory)) action(service, directory); }
            finally { Directory.Delete(directory, true); }
        }

        private sealed class SnapshotHandler : HttpMessageHandler
        {
            private readonly Func<Task<string>> respond;
            internal SnapshotHandler(Func<Task<string>> respond) { this.respond = respond; }
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
                new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(await respond().ConfigureAwait(false)) };
        }

        private sealed class StopHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> respond;
            internal StopHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) { this.respond = respond; }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(respond(request));
        }
    }
}
