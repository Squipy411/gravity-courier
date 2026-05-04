namespace GravityCourier
{
    public enum GameMode
    {
        Campaign,
        CourierRush
    }

    public enum GamePhase
    {
        Boot,
        Menu,
        Playing,
        Paused,
        Complete,
        Failed,
        Ending
    }

    public enum AbilityUnlock
    {
        None,
        DoubleJump,
        RechargeRings,
        StrongBoost
    }

    public static class GameState
    {
        public static GameMode SelectedMode = GameMode.Campaign;
        public static GamePhase Phase = GamePhase.Boot;
        public static int SelectedLevelIndex = 0;
        public static bool StartedFromContinue;
        public static bool AssistExtraTime;
        public static bool AssistReducedHazards;
        public static bool AssistSlowLasers;
    }
}
