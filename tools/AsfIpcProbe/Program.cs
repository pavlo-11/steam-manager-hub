using System;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            try { return MainAsync(args).GetAwaiter().GetResult(); }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Probe failed (" + ex.GetType().Name + ").");
                return 10;
            }
        }

        private static async Task<int> MainAsync(string[] args)
        {
            string baseUrl = GetOption(args, "--base-url") ?? "http://127.0.0.1:1242/";
            // ASF's documented all-bots selector is "ASF" (or @all), not a shell-style wildcard.
            string botNames = GetOption(args, "--bot") ?? "ASF";
            string launchPath = GetOption(args, "--launch-asf");
            bool promptPassword = HasFlag(args, "--ipc-password-prompt");
            bool integrationMode = HasFlag(args, "--integration-test");
            if (integrationMode && (string.IsNullOrWhiteSpace(GetOption(args, "--bot")) || botNames == "*" || botNames.IndexOf(',') >= 0 || botNames.IndexOf(';') >= 0))
            {
                Console.Error.WriteLine("Integration mode requires an explicit single bot name via --bot.");
                return 13;
            }
            if (integrationMode && !string.IsNullOrWhiteSpace(launchPath))
            {
                Console.Error.WriteLine("Integration mode never launches ASF; start the intended V7.0.0.12 instance manually first.");
                return 14;
            }
            string password = promptPassword ? ReadHidden("IPC password (empty if not configured): ") : null;

            Uri baseAddress;
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out baseAddress) || (baseAddress.Scheme != Uri.UriSchemeHttp && baseAddress.Scheme != Uri.UriSchemeHttps))
            {
                Console.Error.WriteLine("Invalid base URL; use a local HTTP(S) URL.");
                return 11;
            }

            using (var processHost = new AsfProcessHost())
            using (var cancellation = new CancellationTokenSource())
            {
                Console.CancelKeyPress += (s, e) => { e.Cancel = true; cancellation.Cancel(); };
                processHost.Exited += (s, e) => Console.Error.WriteLine("ASF process exited.");
                if (!string.IsNullOrWhiteSpace(launchPath))
                {
                    string startMessage;
                    bool started = processHost.TryStart(launchPath, out startMessage);
                    Console.WriteLine(ProbeLogSanitizer.Sanitize(startMessage));
                    if (!started && !processHost.AlreadyRunning) return 12;
                }
                else Console.WriteLine("Process launch disabled; probing the configured IPC endpoint only.");

                using (var client = new AsfIpcClient(baseAddress, password, TimeSpan.FromSeconds(5)))
                {
                    password = null;
                    if (integrationMode)
                    {
                        ProbeResult<AsfStatus> version = await client.GetAsfStatusAsync(cancellation.Token).ConfigureAwait(false);
                        if (!version.ApiSuccess || !string.Equals(version.Value.Version, "7.0.0.12", StringComparison.Ordinal))
                        {
                            Console.Error.WriteLine("Refusing integration mode: ASF version is unavailable or is not V7.0.0.12.");
                            return 15;
                        }
                        Console.WriteLine("Confirmed ASF version: " + version.Value.Version + ". No bot command has been sent.");
                        return await RunIntegrationSessionAsync(new AsfBotController(client), botNames, cancellation.Token).ConfigureAwait(false);
                    }
                    var runner = new AsfProbeRunner(client, TimeSpan.FromSeconds(20));
                    return await runner.RunAsync(botNames, cancellation.Token).ConfigureAwait(false);
                }
            }
        }

        private static string GetOption(string[] args, string name)
        {
            for (int i = 0; i + 1 < args.Length; i++)
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
            return null;
        }

        private static bool HasFlag(string[] args, string name)
        {
            foreach (string arg in args)
                if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static async Task<int> RunIntegrationSessionAsync(AsfBotController controller, string botName, CancellationToken token)
        {
            Console.WriteLine("Manual integration test for bot: " + ProbeLogSanitizer.Sanitize(botName));
            Console.WriteLine("No action runs until selected and separately confirmed by typing its exact confirmation phrase.");
            while (!token.IsCancellationRequested)
            {
                BotSnapshot current = await controller.GetSnapshotAsync(botName, token).ConfigureAwait(false);
                PrintSnapshot(current);
                Console.WriteLine("Choose one operation: [P]ause, [R]esume, s[T]op, [S]tart, [Q]uit");
                string choice = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(choice) || choice.Equals("Q", StringComparison.OrdinalIgnoreCase)) return 0;

                BotAction action;
                if (choice.Equals("P", StringComparison.OrdinalIgnoreCase)) action = BotAction.Pause;
                else if (choice.Equals("R", StringComparison.OrdinalIgnoreCase)) action = BotAction.Resume;
                else if (choice.Equals("T", StringComparison.OrdinalIgnoreCase)) action = BotAction.Stop;
                else if (choice.Equals("S", StringComparison.OrdinalIgnoreCase)) action = BotAction.Start;
                else { Console.WriteLine("Unknown choice; no command sent."); continue; }

                if (!IsValidStartingState(action, current))
                {
                    Console.WriteLine("Starting state is not safe/known for this scenario; no command sent.");
                    continue;
                }

                string phrase = action.ToString().ToUpperInvariant() + " " + botName;
                Console.Write("To send this one command, type exactly '" + ProbeLogSanitizer.Sanitize(phrase) + "': ");
                string confirmation = Console.ReadLine();
                if (!string.Equals(confirmation, phrase, StringComparison.Ordinal))
                {
                    Console.WriteLine("Confirmation did not match; no command sent.");
                    continue;
                }

                BotActionResult result;
                switch (action)
                {
                    case BotAction.Pause: result = await controller.PauseAsync(botName, token).ConfigureAwait(false); break;
                    case BotAction.Resume: result = await controller.ResumeAsync(botName, token).ConfigureAwait(false); break;
                    case BotAction.Stop: result = await controller.StopAsync(botName, token).ConfigureAwait(false); break;
                    default: result = await controller.StartAsync(botName, token).ConfigureAwait(false); break;
                }

                Console.WriteLine("Command accepted: " + result.CommandAccepted + "; confirmation: " + result.Confirmation +
                    (result.HttpStatus.HasValue ? "; HTTP " + (int)result.HttpStatus.Value : "") +
                    (string.IsNullOrEmpty(result.CommandError) ? "" : "; " + ProbeLogSanitizer.Sanitize(result.CommandError)));
                if (!string.IsNullOrEmpty(result.StateReadError)) Console.WriteLine(ProbeLogSanitizer.Sanitize(result.StateReadError));
                PrintSnapshot(result.StateAfterCommand);
            }
            return 0;
        }

        private static bool IsValidStartingState(BotAction action, BotSnapshot state)
        {
            if (state == null) return false;
            switch (action)
            {
                case BotAction.Pause: return state.Farm != FarmState.Unknown && state.Farm != FarmState.Paused;
                case BotAction.Resume: return state.Farm == FarmState.Paused;
                case BotAction.Stop: return state.SteamConnection == SteamConnectionState.Connected;
                case BotAction.Start: return state.SteamConnection == SteamConnectionState.Disconnected;
                default: return false;
            }
        }

        private static void PrintSnapshot(BotSnapshot snapshot)
        {
            if (snapshot == null) { Console.WriteLine("Current state: Unknown (IPC unavailable or bot missing)."); return; }
            Console.WriteLine("Current state: farm=" + snapshot.Farm + "; Steam connection=" + snapshot.SteamConnection +
                "; SAM Steam operation gate=" + (snapshot.CanRunSamSteamOperation ? "eligible" : "blocked/unknown"));
        }

        private static string ReadHidden(string prompt)
        {
            Console.Write(prompt);
            var chars = new System.Collections.Generic.List<char>();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (chars.Count > 0) chars.RemoveAt(chars.Count - 1);
                }
                else if (!char.IsControl(key.KeyChar)) chars.Add(key.KeyChar);
            }
            Console.WriteLine();
            char[] buffer = chars.ToArray();
            string value = new string(buffer);
            Array.Clear(buffer, 0, buffer.Length);
            chars.Clear();
            return value;
        }
    }
}
