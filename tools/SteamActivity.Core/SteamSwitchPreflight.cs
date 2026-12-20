namespace Sam.SteamActivity
{
    /// <summary>Evaluates a SAM-to-ASF switch before the ASF coordinator can wait for Steam reservations.</summary>
    public static class SteamSwitchPreflight
    {
        public static bool RequiresConfirmation(bool startsFarming, bool gameTimeActive, bool samOperationActive,
            bool hasUnapprovedGameProcess, bool confirmationApproved)
        {
            if (!startsFarming || confirmationApproved) return false;
            return gameTimeActive || samOperationActive || hasUnapprovedGameProcess;
        }
    }
}
