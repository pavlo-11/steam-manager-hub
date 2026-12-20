using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AsfIpcProbe
{
    internal sealed class AsfIpcClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        public AsfIpcClient(Uri baseAddress, string ipcPassword, TimeSpan timeout)
            : this(baseAddress, ipcPassword, timeout, new HttpClientHandler { UseProxy = false })
        {
        }

        internal AsfIpcClient(Uri baseAddress, string ipcPassword, TimeSpan timeout, HttpMessageHandler handler)
        {
            if (baseAddress == null) throw new ArgumentNullException(nameof(baseAddress));
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            _http = new HttpClient(handler)
            { BaseAddress = EnsureTrailingSlash(baseAddress), Timeout = timeout };
            if (!string.IsNullOrEmpty(ipcPassword))
                _http.DefaultRequestHeaders.Add("Authentication", ipcPassword);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<ProbeResult<HealthStatus>> GetHealthAsync(CancellationToken token)
        {
            HttpResponseMessage response;
            try { response = await GetAsync("HealthCheck", token).ConfigureAwait(false); }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            { return ProbeResult<HealthStatus>.Fail(0, ex is TaskCanceledException ? "Request timed out." : "IPC is unavailable."); }
            using (response)
            {
                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                HealthStatus data;
                try { data = ParseHealth(body); }
                catch { data = null; }
                if (!response.IsSuccessStatusCode) return ProbeResult<HealthStatus>.Fail(response.StatusCode, SafeFailure(response.StatusCode));
                return data == null
                    ? ProbeResult<HealthStatus>.Fail(response.StatusCode, "Health response has an unexpected shape.", true)
                    : ProbeResult<HealthStatus>.Ok(response.StatusCode, data);
            }
        }

        public async Task<ProbeResult<AsfStatus>> GetAsfStatusAsync(CancellationToken token)
        {
            return await GetEnvelopeAsync<AsfStatus>("Api/ASF", token).ConfigureAwait(false);
        }

        public async Task<ProbeResult<Dictionary<string, BotStatus>>> GetBotsAsync(string botNames, CancellationToken token)
        {
            // Keep compatibility with the earlier Probe default/CLI usage, but translate
            // shell-style wildcard to ASF's documented all-bots selector.
            string selector = string.IsNullOrWhiteSpace(botNames) || botNames == "*" ? "ASF" : botNames;
            string safeName = Uri.EscapeDataString(selector);
            return await GetEnvelopeAsync<Dictionary<string, BotStatus>>("Api/Bot/" + safeName, token).ConfigureAwait(false);
        }

        public async Task<ProbeResult<LogFile>> GetLogFileAsync(int count, int lastAt, CancellationToken token)
        {
            count = Math.Max(1, Math.Min(count, 100));
            lastAt = Math.Max(0, lastAt);
            ProbeResult<LogFile> result = await GetEnvelopeAsync<LogFile>(
                "Api/NLog/File?count=" + count.ToString(CultureInfo.InvariantCulture) + "&lastAt=" + lastAt.ToString(CultureInfo.InvariantCulture), token).ConfigureAwait(false);
            if (result.Value?.Content != null)
            {
                for (int i = 0; i < result.Value.Content.Count; i++)
                    result.Value.Content[i] = ProbeLogSanitizer.Sanitize(result.Value.Content[i]);
            }
            return result;
        }

        public Task<ProbeResult<bool>> PauseBotAsync(string botName, bool permanent, ushort resumeInSeconds, CancellationToken token)
        {
            string body = "{\"Permanent\":" + (permanent ? "true" : "false") + ",\"ResumeInSeconds\":" + resumeInSeconds.ToString(CultureInfo.InvariantCulture) + "}";
            return PostBotActionAsync(botName, "Pause", body, token);
        }

        public Task<ProbeResult<bool>> ResumeBotAsync(string botName, CancellationToken token)
        { return PostBotActionAsync(botName, "Resume", null, token); }

        public Task<ProbeResult<bool>> StartBotAsync(string botName, CancellationToken token)
        { return PostBotActionAsync(botName, "Start", null, token); }

        public Task<ProbeResult<bool>> StopBotAsync(string botName, CancellationToken token)
        { return PostBotActionAsync(botName, "Stop", null, token); }

        private async Task<ProbeResult<bool>> PostBotActionAsync(string botName, string action, string body, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(botName) || botName == "*")
                return ProbeResult<bool>.Fail(0, "A single named bot is required for control operations.");

            using (var request = new HttpRequestMessage(HttpMethod.Post, "Api/Bot/" + Uri.EscapeDataString(botName) + "/" + action))
            {
                if (body != null) request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                HttpResponseMessage response;
                try { response = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, token).ConfigureAwait(false); }
                catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                { return ProbeResult<bool>.Fail(0, ex is TaskCanceledException ? "Request timed out." : "IPC is unavailable."); }

                using (response)
                {
                    string responseBody;
                    try { responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false); }
                    catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                    { return ProbeResult<bool>.Fail(response.StatusCode, ex is TaskCanceledException ? "Request timed out." : "IPC response could not be read."); }

                    if (!response.IsSuccessStatusCode)
                        return ProbeResult<bool>.Fail(response.StatusCode, SafeFailure(response.StatusCode), definitiveRejection: (int) response.StatusCode >= 400 && (int) response.StatusCode < 500);

                    try
                    {
                        ApiCommandEnvelope envelope = _serializer.Deserialize<ApiCommandEnvelope>(responseBody);
                        if (envelope == null || !envelope.Success)
                            return ProbeResult<bool>.Fail(response.StatusCode, "ASF returned Success=false or omitted Success.", true, definitiveRejection: envelope != null && !envelope.Success);
                        return ProbeResult<bool>.Ok(response.StatusCode, true);
                    }
                    catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is FormatException)
                    { return ProbeResult<bool>.Fail(response.StatusCode, "Command response JSON could not be parsed.", true); }
                }
            }
        }

        private async Task<ProbeResult<T>> GetEnvelopeAsync<T>(string relativeUri, CancellationToken token)
        {
            HttpResponseMessage response;
            try { response = await GetAsync(relativeUri, token).ConfigureAwait(false); }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                return ProbeResult<T>.Fail(0, ex is TaskCanceledException ? "Request timed out." : "IPC is unavailable.");
            }

            using (response)
            {
                string body;
                try { body = await response.Content.ReadAsStringAsync().ConfigureAwait(false); }
                catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                {
                    return ProbeResult<T>.Fail(response.StatusCode, ex is TaskCanceledException ? "Request timed out." : "IPC response could not be read.");
                }

                if (!response.IsSuccessStatusCode)
                    return ProbeResult<T>.Fail(response.StatusCode, SafeFailure(response.StatusCode));

                try
                {
                    ApiEnvelope<T> envelope = _serializer.Deserialize<ApiEnvelope<T>>(body);
                    if (envelope == null) return ProbeResult<T>.Fail(response.StatusCode, "Response JSON is not an object.", true);
                    if (!envelope.Success)
                        return ProbeResult<T>.Fail(response.StatusCode, "ASF returned Success=false or omitted Success.", true);
                    if (envelope.Result == null)
                        return ProbeResult<T>.Fail(response.StatusCode, "ASF response has no Result.", true);
                    return ProbeResult<T>.Ok(response.StatusCode, envelope.Result);
                }
                catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is FormatException || ex is OverflowException)
                {
                    return ProbeResult<T>.Fail(response.StatusCode, "Response JSON could not be parsed.", true);
                }
            }
        }

        private async Task<HttpResponseMessage> GetAsync(string relativeUri, CancellationToken token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, relativeUri))
                return await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, token).ConfigureAwait(false);
        }

        private HealthStatus ParseHealth(string body)
        {
            Dictionary<string, object> value = _serializer.DeserializeObject(body) as Dictionary<string, object>;
            if (value == null) return null;
            int status;
            if (!TryInteger(value, "Status", out status)) return null;
            return new HealthStatus { Status = status, StatusText = GetString(value, "StatusText") };
        }

        private static bool TryInteger(Dictionary<string, object> value, string key, out int result)
        {
            object raw;
            if (value.TryGetValue(key, out raw) && int.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out result)) return true;
            result = 0;
            return false;
        }

        private static string GetString(Dictionary<string, object> value, string key)
        {
            object raw;
            return value.TryGetValue(key, out raw) && raw != null ? Convert.ToString(raw, CultureInfo.InvariantCulture) : null;
        }

        private static string SafeFailure(HttpStatusCode code)
        {
            if (code == HttpStatusCode.Unauthorized) return "IPC authorization failed (401).";
            if (code == HttpStatusCode.Forbidden) return "IPC denied the request (403).";
            return "ASF returned HTTP " + (int)code + ".";
        }

        private static Uri EnsureTrailingSlash(Uri uri)
        {
            string text = uri.ToString();
            return text.EndsWith("/", StringComparison.Ordinal) ? uri : new Uri(text + "/", UriKind.Absolute);
        }

        public void Dispose() { _http.Dispose(); }
    }

    internal sealed class ProbeResult<T>
    {
        public HttpStatusCode StatusCode { get; private set; }
        public T Value { get; private set; }
        public string Error { get; private set; }
        public bool HttpSuccess { get; private set; }
        public bool ApiSuccess { get; private set; }
        public bool DefinitiveRejection { get; private set; }

        private ProbeResult(HttpStatusCode status, T value, string error, bool httpSuccess, bool apiSuccess, bool definitiveRejection)
        { StatusCode = status; Value = value; Error = error; HttpSuccess = httpSuccess; ApiSuccess = apiSuccess; DefinitiveRejection = definitiveRejection; }

        public static ProbeResult<T> Ok(HttpStatusCode status, T value) => new ProbeResult<T>(status, value, null, true, true, false);
        public static ProbeResult<T> Fail(HttpStatusCode status, string error, bool httpSuccess = false, bool definitiveRejection = false) => new ProbeResult<T>(status, default(T), error, httpSuccess, false, definitiveRejection);
    }
}
