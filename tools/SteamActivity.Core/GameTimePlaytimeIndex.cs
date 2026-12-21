using System.Collections.Generic;

namespace Sam.SteamActivity
{
    public static class GameTimePlaytimeIndex
    {
        public static void Rebuild(Dictionary<uint, int?> index, IEnumerable<(uint AppId, int? Minutes)> games)
        {
            index.Clear();
            foreach (var game in games)
                if (game.AppId != 0 && (!index.TryGetValue(game.AppId, out var previous) || !previous.HasValue))
                    index[game.AppId] = game.Minutes;
        }
    }
}
