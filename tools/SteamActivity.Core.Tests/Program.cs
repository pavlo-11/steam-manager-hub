using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Sam.SteamActivity;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length == 5 && args[0] == "--no-restart" &&
                System.IO.Path.GetFileName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName) == "ArchiSteamFarm.exe")
            {
                return SpinWait.SpinUntil(() => System.IO.File.Exists(System.IO.Path.Combine(args[4], "mock-exit")), 12000) ? 23 : 24;
            }
            if (args.Length == 1 && args[0] == "--integration")
            {
                SamIntegrationTests();
                return _failed == 0 ? 0 : 1;
            }
            if (args.Length == 1 && args[0] == "--game-time")
            {
                GameTimePreparationTests();
                return _failed == 0 ? 0 : 1;
            }
            if (args.Length == 1 && args[0] == "--session-manager")
            {
                SessionManagerTests();
                return _failed == 0 ? 0 : 1;
            }
            if (args.Length == 2) return Child(args);
            ProcessTests();
            if (args.Length == 1) return _failed;
            CoreTests();
            GameTimePreparationTests();
            SessionManagerTests();
            SamIntegrationTests();
            Run("game-time to ASF asks for confirmation before acquiring Steam", () =>
            {
                bool started = false;
                bool confirmation = SteamSwitchPreflight.RequiresConfirmation(
                    startsFarming: true, gameTimeActive: true, samOperationActive: false,
                    hasUnapprovedGameProcess: false, confirmationApproved: false);
                Assert(confirmation, "active game-time session did not request confirmation");
                if (!confirmation) started = true;
                Assert(!started, "ASF began before confirmation");
            });
            Run("cancelled game-time to ASF switch leaves session running", () =>
            {
                bool timeSessionRunning = true;
                bool approved = false;
                bool confirmation = SteamSwitchPreflight.RequiresConfirmation(true, timeSessionRunning,
                    false, false, approved);
                if (confirmation && approved) timeSessionRunning = false;
                Assert(confirmation && timeSessionRunning, "cancel altered the active game-time session");
            });
            Run("confirmed game-time to ASF switch proceeds after confirmation", () =>
            {
                bool confirmation = SteamSwitchPreflight.RequiresConfirmation(true, true, false, false, false);
                bool allowed = confirmation && !SteamSwitchPreflight.RequiresConfirmation(true, true, false, false, true);
                Assert(allowed, "confirmed switch remained blocked by the game-time conflict");
            });
            Run("valid binding and lookup", () => { var r = new AccountBindingRegistry(); r.Add("acct-A", "BotA"); SteamAccountBinding b; Assert(r.TryGet("acct-A", out b) && b.BotName == "BotA", "lookup failed"); });
            Run("empty account key rejected", () => Throws<ArgumentException>(() => new AccountBindingRegistry().Add("  ", "BotA")));
            Run("empty bot name rejected", () => Throws<ArgumentException>(() => new AccountBindingRegistry().Add("acct-A", " ")));
            Run("same account duplicate rejected", () => { var r = new AccountBindingRegistry(); r.Add("acct-A", "BotA"); Throws<InvalidOperationException>(() => r.Add("acct-A", "BotB")); });
            Run("same account whitespace duplicate rejected", () => { var r = new AccountBindingRegistry(); r.Add("acct-A", "BotA"); Throws<InvalidOperationException>(() => r.Add(" acct-A ", "BotB")); });
            Run("bot mapped to multiple accounts rejected", () => { var r = new AccountBindingRegistry(); r.Add("acct-A", "BotA"); Throws<InvalidOperationException>(() => r.Add("acct-B", "bota")); });
            Run("independent accounts supported", () => { var r = new AccountBindingRegistry(); r.Add("acct-A", "BotA"); r.Add("acct-B", "BotB"); SteamAccountBinding a, b; Assert(r.TryGet("acct-A", out a) && r.TryGet("acct-B", out b) && a.BotName != b.BotName, "independent lookup failed"); });
            Run("invalid bot selectors rejected", () => { Throws<ArgumentException>(() => new AccountBindingRegistry().Add("acct", "*")); Throws<ArgumentException>(() => new AccountBindingRegistry().Add("acct", "a,b")); });
            RunRead("ASF connected/farming state parsed", Read("{\"Success\":true,\"Result\":{\"BotA\":{\"IsConnectedAndLoggedOn\":true,\"CardsFarmer\":{\"NowFarming\":true,\"Paused\":false,\"CurrentGamesFarming\":[]}}}}", HttpStatusCode.OK, "BotA"), r => Assert(r.Status == BotReadStatus.Success && r.Snapshot.SteamConnection == SteamConnectionState.Connected && r.Snapshot.Farm == FarmState.Farming, "state mapping failed"));
            RunRead("missing state fields remain Unknown", Read("{\"Success\":true,\"Result\":{\"BotA\":{}}}", HttpStatusCode.OK, "BotA"), r => Assert(r.Status == BotReadStatus.Success && r.Snapshot.SteamConnection == SteamConnectionState.Unknown && r.Snapshot.Farm == FarmState.Unknown, "Unknown collapsed"));
            RunRead("bot absent", Read("{\"Success\":true,\"Result\":{}}", HttpStatusCode.OK, "BotA"), r => Assert(r.Status == BotReadStatus.NotFound, "expected not found"));
            RunRead("bad JSON", Read("not-json", HttpStatusCode.OK, "BotA"), r => Assert(r.Status == BotReadStatus.InvalidResponse, "expected invalid response"));
            RunRead("unsuccessful envelope", Read("{\"Success\":false,\"Result\":{}}", HttpStatusCode.OK, "BotA"), r => Assert(r.Status == BotReadStatus.InvalidResponse, "expected invalid envelope"));
            RunRead("HTTP error", Read("{}", HttpStatusCode.ServiceUnavailable, "BotA"), r => Assert(r.Status == BotReadStatus.HttpError && r.HttpStatusCode == 503, "expected HTTP error"));
            RunRead("HTTP 404", Read("{}", HttpStatusCode.NotFound, "BotA"), r => Assert(r.Status == BotReadStatus.NotFound, "expected 404"));
            RunRead("IPC unavailable", Read(null, HttpStatusCode.OK, "BotA", new HttpRequestException()), r => Assert(r.Status == BotReadStatus.Unavailable, "expected unavailable"));
            Run("caller cancellation propagates", () => { var cts = new CancellationTokenSource(); cts.Cancel(); try { Read("{}", HttpStatusCode.OK, "BotA", null, cts.Token).GetAwaiter().GetResult(); throw new Exception("cancellation swallowed"); } catch (OperationCanceledException) { } });
            RunRead("timeout maps to Timeout", Read(null, HttpStatusCode.OK, "BotA", null, default(CancellationToken), true), r => Assert(r.Status == BotReadStatus.Timeout, "expected timeout"));
            Run("invalid bot name rejected", () => Throws<ArgumentException>(() => Read("{}", HttpStatusCode.OK, "*").GetAwaiter().GetResult()));
            Run("HTTP handler disposed", () => { var h = new FakeHandler { Body = "{}" }; using (var c = new AsfIpcReadClient(new Uri("http://localhost:1242"), null, TimeSpan.FromSeconds(1), h)) { } Assert(h.Disposed, "handler was not disposed"); });
            Run("ASF login diagnosis ignores older and unrelated log records", () =>
            {
                var start = new DateTimeOffset(2026, 12, 19, 16, 11, 25, TimeSpan.Zero);
                var observed = start.AddSeconds(5);
                Func<DateTimeOffset, string, string, string> line = (time, bot, message) =>
                    time.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
                    + "|ArchiSteamFarm-16820|WARN|" + bot + "|HandleLoginResult() " + message;
                var stale = new[]
                {
                    line(start.AddSeconds(-1), "BotA", "RateLimitExceeded"),
                    line(start, "BotA", "RateLimitExceeded"),
                    line(start.AddSeconds(2), "BotB", "InvalidPassword"),
                    line(observed.AddSeconds(1), "BotA", "RateLimitExceeded")
                };
                Assert(AsfIpcReadClient.FindRecentLoginError(stale, "BotA", start, observed) == null,
                    "stale or foreign error was attributed to this attempt");
                var matched = new[] { line(start.AddSeconds(1), "BotA", "RateLimitExceeded with private details") };
                Assert(AsfIpcReadClient.FindRecentLoginError(matched, "BotA", start, observed) == "RateLimitExceeded",
                    "expected only the allowlisted error code");
                var processLines = new[]
                {
                    line(start.AddSeconds(1), "BotA", "twoFactorCode is invalid"),
                    line(start.AddSeconds(2), "BotA", "RateLimitExceeded").Replace("-16820|", "-12345|")
                };
                Assert(AsfIpcReadClient.FindRecentLoginError(processLines, "BotA", start, observed, 16820)
                    == "TwoFactorCodeMissingOrInvalid", "exit diagnostic attributed the wrong process");
            });
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try { test(); Console.WriteLine("PASS " + name); }
            catch (Exception ex) { Console.Error.WriteLine("FAIL " + name + ": " + ex.Message); _failed++; }
        }
        private static int _failed;
        private static void RunRead(string name, Task<BotReadResult> result, Action<BotReadResult> assert) { Run(name, () => assert(result.GetAwaiter().GetResult())); }
        private static Task<BotReadResult> Read(string body, HttpStatusCode status, string bot, Exception fail = null, CancellationToken token = default(CancellationToken), bool hang = false)
        {
            var h = new FakeHandler { Body = body, Status = status, Failure = fail, Hang = hang };
            var client = new AsfIpcReadClient(new Uri("http://localhost:1242"), null, TimeSpan.FromMilliseconds(20), h);
            return DisposeAfter(client, client.GetBotSnapshotAsync(bot, token));
        }
        private static async Task<BotReadResult> DisposeAfter(AsfIpcReadClient client, Task<BotReadResult> task) { using (client) return await task; }
        private sealed class FakeHandler : HttpMessageHandler
        {
            public string Body; public HttpStatusCode Status; public Exception Failure; public bool Hang; public bool Disposed;
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
            {
                if (!request.RequestUri.AbsolutePath.EndsWith("/Api/Bot/BotA", StringComparison.Ordinal)) throw new Exception("wrong API path");
                if (Failure != null) throw Failure;
                if (Hang) await Task.Delay(Timeout.Infinite, token);
                return new HttpResponseMessage(Status) { Content = new StringContent(Body ?? "") };
            }
            protected override void Dispose(bool disposing) { Disposed = true; base.Dispose(disposing); }
        }
        private static void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }
        private static void Throws<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("Expected " + typeof(T).Name); }
    }
}
