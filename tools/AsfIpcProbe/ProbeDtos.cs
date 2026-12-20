using System.Collections.Generic;

namespace AsfIpcProbe
{
    internal sealed class ApiEnvelope<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Result { get; set; }
    }

    internal sealed class ApiCommandEnvelope
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    internal sealed class HealthStatus
    {
        public int Status { get; set; }
        public string StatusText { get; set; }
    }

    internal sealed class AsfStatus
    {
        public string Version { get; set; }
        public string BuildVariant { get; set; }
        public bool CanUpdate { get; set; }
        public string ProcessStartTime { get; set; }
    }

    internal sealed class BotStatus
    {
        public string BotName { get; set; }
        public bool? KeepRunning { get; set; }
        public bool? IsConnectedAndLoggedOn { get; set; }
        public int? RequiredInput { get; set; }
        public CardsFarmerStatus CardsFarmer { get; set; }
    }

    internal sealed class CardsFarmerStatus
    {
        public bool? NowFarming { get; set; }
        public bool? Paused { get; set; }
        public string TimeRemaining { get; set; }
        public List<FarmingGame> CurrentGamesFarming { get; set; } = new List<FarmingGame>();
        public List<FarmingGame> GamesToFarm { get; set; } = new List<FarmingGame>();
    }

    internal sealed class FarmingGame
    {
        public uint? AppID { get; set; }
        public string GameName { get; set; }
        public ushort? CardsRemaining { get; set; }
        public float? HoursPlayed { get; set; }
    }

    internal sealed class LogFile
    {
        public int TotalLines { get; set; }
        public List<string> Content { get; set; } = new List<string>();
    }
}
