using System;
using System.Text.RegularExpressions;

namespace AsfIpcProbe
{
    internal static class ProbeLogSanitizer
    {
        private static readonly Regex SensitiveAssignments = new Regex(
            @"(?i)([""']?\b(?:IPCPassword|SteamPassword|SteamLogin|SteamParentalCode|WebProxyPassword|Authentication|Authorization|TwoFactorAuthentication|SteamGuard|Password|Token)\b[""']?\s*[=:]\s*)(?:""[^""]*""|'[^']*'|[^\s,;}\]]+)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex BearerValues = new Regex(@"(?i)\bBearer\s+[^\s,;]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            string clean = SensitiveAssignments.Replace(value, "$1[REDACTED]");
            clean = BearerValues.Replace(clean, "Bearer [REDACTED]");
            return clean.Length > 2000 ? clean.Substring(0, 2000) + " …[truncated]" : clean;
        }
    }
}
