namespace Sam.SteamActivity
{
    /// <summary>Evaluates a SAM-to-ASF switch before the ASF coordinator can wait for Steam reservations.</summary>
    public static class SteamSwitchPreflight
    {
        public static bool RequiresConfirmation(bool startsFarming, bool gameTimeActive, bool samOperationActive,
            bool hasUnapprovedGameProcess, bool confirmationApproved)
        {
            if (!startsFarming) return false;
            if (hasUnapprovedGameProcess) return true;
            if (confirmationApproved) return false;
            var current = gameTimeActive ? SteamActivityKind.GameTime :
                samOperationActive ? SteamActivityKind.Scheduler : SteamActivityKind.None;
            return SteamSessionPolicy.Evaluate(current, SteamActivityKind.Asf) == SteamAdmission.ConfirmRelease;
        }
    }
}
