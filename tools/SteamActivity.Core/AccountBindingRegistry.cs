using System;
using System.Collections.Generic;

namespace Sam.SteamActivity
{
    /// <summary>Explicit mapping only; no inference from Steam display names or process state.</summary>
    public sealed class AccountBindingRegistry
    {
        private readonly Dictionary<string, SteamAccountBinding> _byAccount =
            new Dictionary<string, SteamAccountBinding>(StringComparer.OrdinalIgnoreCase);

        public void Add(string accountKey, string botName)
        {
            if (string.IsNullOrWhiteSpace(accountKey)) throw new ArgumentException("Stable account key is required.", nameof(accountKey));
            SingleBot(botName);
            string normalizedKey = accountKey.Trim();
            string normalizedBot = botName.Trim();
            if (_byAccount.ContainsKey(normalizedKey)) throw new InvalidOperationException("Account key is already mapped.");
            foreach (SteamAccountBinding existing in _byAccount.Values)
                if (string.Equals(existing.BotName, normalizedBot, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("ASF bot is already mapped to another account key.");
            _byAccount.Add(normalizedKey, new SteamAccountBinding { AccountKey = normalizedKey, BotName = normalizedBot });
        }

        internal static string SingleBot(string value)
        {
            string name = value?.Trim();
            if (string.IsNullOrEmpty(name) || name.Equals("ASF", StringComparison.OrdinalIgnoreCase)
                || !System.Text.RegularExpressions.Regex.IsMatch(name, @"\A[\p{L}\p{N}_-]+\z"))
                throw new ArgumentException("One explicit bot name required.");
            return name;
        }

        public static string ValidateBotName(string value) => SingleBot(value);

        public bool TryGet(string accountKey, out SteamAccountBinding binding) =>
            _byAccount.TryGetValue(string.IsNullOrWhiteSpace(accountKey) ? "" : accountKey.Trim(), out binding);
    }
}
