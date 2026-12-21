namespace Sam.SteamActivity
{
    public enum SteamActivityKind { None, PassiveRead, Achievements, Scheduler, GameTime, Asf }
    public enum SteamAdmission { Allow, ConfirmRelease, CheckBot, Busy }

    public static class SteamSessionPolicy
    {
        public static SteamAdmission Evaluate(SteamActivityKind current, SteamActivityKind next, bool sameGameTimeGroup = false)
        {
            if (next == SteamActivityKind.PassiveRead || current == SteamActivityKind.None ||
                current == SteamActivityKind.PassiveRead) return SteamAdmission.Allow;
            if (current == SteamActivityKind.Asf)
                return next == SteamActivityKind.Asf ? SteamAdmission.Allow : SteamAdmission.CheckBot;
            if (current == SteamActivityKind.GameTime && next == SteamActivityKind.GameTime)
                return sameGameTimeGroup ? SteamAdmission.Allow : SteamAdmission.Busy;
            if (next == SteamActivityKind.Asf || next == SteamActivityKind.GameTime || current == SteamActivityKind.GameTime)
                return SteamAdmission.ConfirmRelease;
            return SteamAdmission.Busy;
        }
    }
}
