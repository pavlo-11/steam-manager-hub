using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Sam.SteamActivity
{
    /// <summary>Read-only ASF V7.0.0.12 IPC client. It never issues bot control requests.</summary>
    public sealed class AsfIpcReadClient : IAsfBotStateReader, IDisposable
    {
        private readonly HttpClient _http;
        internal HttpClient Transport => _http;
        public static AsfIpcReadClient Create(Uri address, IAsfAuthentication source, TimeSpan timeout)
        {
            string secret;
            try { secret = source.GetPassword(); }
            catch { throw new InvalidOperationException("ASF authentication unavailable."); }
            if (string.IsNullOrEmpty(secret)) throw new InvalidOperationException("Missing ASF authentication.");
            return new AsfIpcReadClient(address, secret, timeout);
        }
        private bool _disposed;

        public AsfIpcReadClient(Uri baseAddress, string ipcPassword, TimeSpan timeout)
            : this(baseAddress, ipcPassword, timeout, new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false, UseCookies = false }) { }

        public AsfIpcReadClient(Uri baseAddress, string ipcPassword, TimeSpan timeout, HttpMessageHandler handler)
        {
            if (baseAddress == null || !baseAddress.IsAbsoluteUri) throw new ArgumentException("Absolute ASF IPC base address is required.", nameof(baseAddress));
            if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (!baseAddress.IsLoopback || (baseAddress.Scheme != "http" && baseAddress.Scheme != "https")
                || baseAddress.UserInfo.Length + baseAddress.Query.Length + baseAddress.Fragment.Length != 0)
                throw new ArgumentException("Local IPC address required.");
            var builder = new UriBuilder(baseAddress);
            if (!builder.Path.EndsWith("/", StringComparison.Ordinal)) builder.Path += "/";
            _http = new HttpClient(handler, true) { BaseAddress = builder.Uri, Timeout = timeout, MaxResponseContentBufferSize = 8388608 };
            try { if (!string.IsNullOrEmpty(ipcPassword)) _http.DefaultRequestHeaders.Add("Authentication", ipcPassword); }
            catch { _http.Dispose(); throw new ArgumentException("Invalid ASF authentication."); }
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<HttpStatusCode?> CheckHealthAsync(CancellationToken token)
        {
            try
            {
                using (var response = await _http.GetAsync("HealthCheck", token).ConfigureAwait(false))
                    return response.StatusCode;
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested) { return null; }
            catch (HttpRequestException)
            {
                token.ThrowIfCancellationRequested();
                return null;
            }
        }

        public async Task<BotReadResult> GetBotSnapshotAsync(string botName, CancellationToken token)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(AsfIpcReadClient));
            botName = AccountBindingRegistry.SingleBot(botName);
            token.ThrowIfCancellationRequested();
            HttpResponseMessage response;
            try
            {
                response = await _http.GetAsync("Api/Bot/" + Uri.EscapeDataString(botName.Trim()), HttpCompletionOption.ResponseContentRead, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested)
            { return Result(BotReadStatus.Timeout, "ASF IPC request timed out."); }
            catch (HttpRequestException)
            { return Result(BotReadStatus.Unavailable, "ASF IPC is unavailable."); }
            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    int code = (int)response.StatusCode;
                    return new BotReadResult { Status = code == 404 ? BotReadStatus.NotFound : BotReadStatus.HttpError, HttpStatusCode = code, SafeError = "ASF IPC returned HTTP " + code + "." };
                }
                string body;
                try { body = await response.Content.ReadAsStringAsync().ConfigureAwait(false); }
                catch (HttpRequestException) { return new BotReadResult { Status = BotReadStatus.Unavailable, HttpStatusCode = (int)response.StatusCode, SafeError = "ASF IPC response could not be read." }; }
                ApiEnvelope envelope;
                try { envelope = new JavaScriptSerializer { MaxJsonLength = 8388608 }.Deserialize<ApiEnvelope>(body); }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is System.FormatException)
                { return new BotReadResult { Status = BotReadStatus.InvalidResponse, HttpStatusCode = (int)response.StatusCode, SafeError = "ASF IPC returned invalid JSON." }; }
                if (!(envelope?.Success is bool ok) || !ok || envelope.Result == null || envelope.Result.Count > 1)
                    return new BotReadResult { Status = BotReadStatus.InvalidResponse, HttpStatusCode = (int)response.StatusCode, SafeError = "ASF IPC response envelope is invalid or unsuccessful." };
                BotDto bot;
                if (!envelope.Result.TryGetValue(botName.Trim(), out bot))
                    foreach (KeyValuePair<string, BotDto> pair in envelope.Result)
                        if (string.Equals(pair.Key, botName.Trim(), StringComparison.OrdinalIgnoreCase)) { bot = pair.Value; break; }
                if (bot == null) return new BotReadResult { Status = BotReadStatus.NotFound, HttpStatusCode = (int)response.StatusCode, SafeError = "Requested ASF bot was not present in the response." };
                return new BotReadResult { Status = BotReadStatus.Success, HttpStatusCode = (int)response.StatusCode, Snapshot = Map(bot, botName.Trim()) };
            }
        }

        public async Task<Version> GetVersionAsync(CancellationToken token)
        {
            var info = await ReadDiagnosticsAsync<RuntimeInfo>("Api/ASF", token).ConfigureAwait(false);
            return Version.TryParse(info?.Version, out Version version) ? version : null;
        }

        public async Task<string> GetRecentLoginErrorAsync(string botName, DateTimeOffset attemptStartedUtc,
            CancellationToken token)
        {
            botName = AccountBindingRegistry.SingleBot(botName);
            var log = await ReadDiagnosticsAsync<LogTail>("Api/NLog/File?count=80", token).ConfigureAwait(false);
            return FindRecentLoginError(log?.Content, botName, attemptStartedUtc, DateTimeOffset.UtcNow);
        }

        private static readonly Regex LoginResultPattern = new Regex(
            @"\b(RateLimitExceeded|InvalidPassword|AccountLoginDenied|InvalidLoginAuthCode|TwoFactorCodeMismatch|AccountDisabled|ServiceUnavailable)\b",
            RegexOptions.CultureInvariant);

        public static string FindRecentLoginError(IList<string> lines, string botName,
            DateTimeOffset attemptStartedUtc, DateTimeOffset observedUtc, int? processId = null)
        {
            if (lines == null) return null;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                var fields = lines[i]?.Split(new[] { '|' }, 5);
                if (fields == null || fields.Length != 5 ||
                    (processId.HasValue && !string.Equals(fields[1], "ArchiSteamFarm-" +
                        processId.Value.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)) ||
                    (botName != null && !string.Equals(fields[3], botName, StringComparison.OrdinalIgnoreCase)) ||
                    (fields[2] != "WARN" && fields[2] != "ERROR") ||
                    !fields[4].StartsWith("HandleLoginResult()", StringComparison.Ordinal) ||
                    !DateTimeOffset.TryParseExact(fields[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeLocal, out DateTimeOffset eventTime) ||
                    eventTime <= attemptStartedUtc || eventTime > observedUtc)
                    continue;

                var error = LoginResultPattern.Match(fields[4]);
                if (error.Success) return error.Value;
                if (Regex.IsMatch(fields[4], @"\btwoFactorCode\b", RegexOptions.CultureInvariant))
                    return "TwoFactorCodeMissingOrInvalid";
                if (Regex.IsMatch(fields[4], @"\bauthCode\b", RegexOptions.CultureInvariant))
                    return "SteamGuardCodeMissingOrInvalid";
            }
            return null;
        }

        private async Task<T> ReadDiagnosticsAsync<T>(string path, CancellationToken token) where T : class
        {
            token.ThrowIfCancellationRequested();
            try
            {
                using (var response = await _http.GetAsync(path, token).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) return null;
                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var result = new JavaScriptSerializer { MaxJsonLength = 8388608 }
                        .Deserialize<DiagnosticEnvelope<T>>(body);
                    return result?.Success == true ? result.Result : null;
                }
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested) { return null; }
            catch (Exception ex) when (ex is HttpRequestException || ex is ArgumentException ||
                ex is InvalidOperationException || ex is FormatException) { return null; }
        }

        private sealed class DiagnosticEnvelope<T> { public bool Success { get; set; } public T Result { get; set; } }
        private sealed class RuntimeInfo { public string Version { get; set; } }
        private sealed class LogTail { public List<string> Content { get; set; } }

        private static BotSnapshot Map(BotDto bot, string name)
        {
            var connection = !(bot.IsConnectedAndLoggedOn is bool online) ? SteamConnectionState.Unknown :
                online ? SteamConnectionState.Connected : SteamConnectionState.Disconnected;
            var f = bot.CardsFarmer;
            var farm = f?.NowFarming is bool active && active ? FarmState.Farming
                : !(f?.Paused is bool paused) || !(f.NowFarming is bool) ? FarmState.Unknown
                : paused ? FarmState.Paused : f.CurrentGamesFarming?.Count > 0 ? FarmState.Farming : FarmState.Idle;
            ulong steamId;
            ulong? parsedSteamId = TryUInt64(bot.SteamID, out steamId) && steamId != 0 ? (ulong?)steamId : null;
            int requiredInput;
            int? parsedRequiredInput = TryInt32(bot.RequiredInput, out requiredInput) ? (int?)requiredInput : null;
            long? estimatedSeconds = TimeSpan.TryParseExact(f?.TimeRemaining as string, "c", CultureInfo.InvariantCulture,
                out TimeSpan remaining) && remaining >= TimeSpan.Zero ? (long?)remaining.TotalSeconds : null;
            return new BotSnapshot { BotName = name, SteamId = parsedSteamId, RequiredInput = parsedRequiredInput,
                SteamConnection = connection, Farm = farm, KeepRunning = bot.KeepRunning as bool?,
                IsPlayingPossible = bot.IsPlayingPossible as bool?, GamesToFarmCount = f?.GamesToFarm?.Count,
                GamesToFarm = MapGames(f?.GamesToFarm), CurrentGamesFarming = MapGames(f?.CurrentGamesFarming),
                EstimatedFarmSeconds = estimatedSeconds };
        }

        private static List<FarmingGameSnapshot> MapGames(List<object> games)
        {
            if (games == null) return null;
            var result = new List<FarmingGameSnapshot>(games.Count);
            foreach (object entry in games)
            {
                if (!(entry is Dictionary<string, object> game) ||
                    !game.TryGetValue("AppID", out object appId) || !TryUInt64(appId, out ulong id) ||
                    id == 0 || id > uint.MaxValue)
                {
                    // Retain the gap so a partial response is never presented as a complete count.
                    result.Add(null);
                    continue;
                }
                game.TryGetValue("GameName", out object name);
                game.TryGetValue("CardsRemaining", out object cards);
                game.TryGetValue("HoursPlayed", out object hours);
                result.Add(new FarmingGameSnapshot
                {
                    AppID = (uint)id,
                    GameName = name as string,
                    CardsRemaining = cards != null && ushort.TryParse(Convert.ToString(cards, CultureInfo.InvariantCulture),
                        NumberStyles.None, CultureInfo.InvariantCulture, out ushort count) ? count : (ushort?)null,
                    HoursPlayed = float.TryParse(Convert.ToString(hours, CultureInfo.InvariantCulture),
                        NumberStyles.Float, CultureInfo.InvariantCulture, out float played) &&
                        played >= 0 && !float.IsInfinity(played) ? played : (float?)null
                });
            }
            return result;
        }
        private static bool TryUInt64(object value, out ulong result)
        {
            if (value is string text) return ulong.TryParse(text, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out result);
            try { result = Convert.ToUInt64(value, System.Globalization.CultureInfo.InvariantCulture); return true; }
            catch { result = 0; return false; }
        }
        private static bool TryInt32(object value, out int result)
        {
            if (value is string text) return int.TryParse(text, System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out result);
            try { result = Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture); return true; }
            catch { result = 0; return false; }
        }
        private static BotReadResult Result(BotReadStatus status, string error) => new BotReadResult { Status = status, SafeError = error };
        public void Dispose() { if (!_disposed) { _disposed = true; _http.Dispose(); } }

        private sealed class ApiEnvelope { public object Success { get; set; } public Dictionary<string, BotDto> Result { get; set; } }
        private sealed class BotDto { public object SteamID { get; set; } public object RequiredInput { get; set; } public object KeepRunning { get; set; } public object IsPlayingPossible { get; set; } public object IsConnectedAndLoggedOn { get; set; } public FarmerDto CardsFarmer { get; set; } }
        private sealed class FarmerDto
        {
            public object NowFarming { get; set; }
            public object Paused { get; set; }
            public List<object> CurrentGamesFarming { get; set; }
            public List<object> GamesToFarm { get; set; }
            public object TimeRemaining { get; set; }
        }
    }
}
