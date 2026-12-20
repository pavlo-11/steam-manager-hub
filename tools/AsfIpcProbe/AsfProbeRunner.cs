using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe
{
    internal sealed class AsfProbeRunner
    {
        private readonly AsfIpcClient _client;
        private readonly TimeSpan _readyTimeout;

        public AsfProbeRunner(AsfIpcClient client, TimeSpan readyTimeout)
        { _client = client; _readyTimeout = readyTimeout; }

        public async Task<int> RunAsync(string botNames, CancellationToken token)
        {
            Console.WriteLine("ASF IPC probe");
            bool ready = await WaitForReadyAsync(token).ConfigureAwait(false);
            if (!ready)
            {
                Console.WriteLine("IPC readiness check failed or timed out.");
                return 2;
            }

            ProbeResult<AsfStatus> asf = await _client.GetAsfStatusAsync(token).ConfigureAwait(false);
            PrintResult("GET /Api/ASF", asf);
            if (!asf.ApiSuccess) return 3;
            Console.WriteLine("Version: " + ProbeLogSanitizer.Sanitize(asf.Value.Version));
            Console.WriteLine("Build variant: " + ProbeLogSanitizer.Sanitize(asf.Value.BuildVariant));
            Console.WriteLine("Can update: " + asf.Value.CanUpdate);

            ProbeResult<Dictionary<string, BotStatus>> bots = await _client.GetBotsAsync(botNames, token).ConfigureAwait(false);
            PrintResult("GET /Api/Bot/{botNames}", bots);
            if (!bots.ApiSuccess) return 4;
            Console.WriteLine("Bots returned: " + bots.Value.Count);
            foreach (KeyValuePair<string, BotStatus> pair in bots.Value.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
                PrintBot(pair.Key, pair.Value);

            ProbeResult<LogFile> log = await _client.GetLogFileAsync(30, 0, token).ConfigureAwait(false);
            PrintResult("GET /Api/NLog/File", log);
            if (!log.ApiSuccess) return 5;
            Console.WriteLine("Log lines returned: " + log.Value.Content.Count + " / total " + log.Value.TotalLines);
            foreach (string line in log.Value.Content) Console.WriteLine("  " + ProbeLogSanitizer.Sanitize(line));
            return 0;
        }

        private async Task<bool> WaitForReadyAsync(CancellationToken token)
        {
            DateTime deadline = DateTime.UtcNow + _readyTimeout;
            do
            {
                ProbeResult<HealthStatus> health = await _client.GetHealthAsync(token).ConfigureAwait(false);
                if (health.HttpSuccess && health.Value != null)
                {
                    PrintResult("GET /HealthCheck", health);
                    Console.WriteLine("Status: " + health.Value.Status + (string.IsNullOrWhiteSpace(health.Value.StatusText) ? "" : " — " + ProbeLogSanitizer.Sanitize(health.Value.StatusText)));
                    return true;
                }
                if (DateTime.UtcNow >= deadline)
                {
                    PrintResult("GET /HealthCheck", health);
                    return false;
                }
                await Task.Delay(TimeSpan.FromMilliseconds(500), token).ConfigureAwait(false);
            } while (true);
        }

        private static void PrintBot(string name, BotStatus bot)
        {
            Console.WriteLine("Bot: " + ProbeLogSanitizer.Sanitize(name));
            Console.WriteLine("  Connected/logged on: " + Show(bot.IsConnectedAndLoggedOn));
            Console.WriteLine("  Keep running: " + Show(bot.KeepRunning));
            Console.WriteLine("  Farm paused: " + Show(bot.CardsFarmer?.Paused));
            Console.WriteLine("  Now farming: " + Show(bot.CardsFarmer?.NowFarming));
            Console.WriteLine("  Time remaining: " + ProbeLogSanitizer.Sanitize(bot.CardsFarmer?.TimeRemaining));
            PrintGames("  Current", bot.CardsFarmer?.CurrentGamesFarming);
            PrintGames("  Queued", bot.CardsFarmer?.GamesToFarm);
        }

        private static void PrintGames(string label, IEnumerable<FarmingGame> games)
        {
            if (games == null) return;
            foreach (FarmingGame game in games)
                Console.WriteLine(label + " game: " + ProbeLogSanitizer.Sanitize(game.GameName) +
                    " (AppID " + game.AppID + ", cards left " + game.CardsRemaining + ", hours " + game.HoursPlayed + ")");
        }

        private static string Show(bool? value) => value.HasValue ? value.Value.ToString() : "unknown";
        private static void PrintResult<T>(string operation, ProbeResult<T> result)
        {
            string status = result.StatusCode == 0 ? "no HTTP response" : "HTTP " + (int)result.StatusCode;
            Console.WriteLine(operation + ": " + status + (result.ApiSuccess ? ", Success=true" : ", failed: " + ProbeLogSanitizer.Sanitize(result.Error)));
        }
    }
}
