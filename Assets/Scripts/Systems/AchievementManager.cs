namespace GravityCourier
{
    public static class AchievementManager
    {
        public static readonly string[] AllAchievements =
        {
            "First Delivery",
            "Clean Run",
            "S Rank Courier",
            "Chip Hunter",
            "District Complete",
            "Memory Found",
            "Storm Runner",
            "Core Stabilized",
            "Rush Rookie",
            "Rush Master",
            "Perfect Delivery"
        };

        public static void Initialize()
        {
            SaveManager.Load();
        }

        public static void EvaluateLevel(LevelRunStats stats)
        {
            if (stats == null || stats.level == null)
            {
                return;
            }

            if (stats.level.levelNumber == 1) Unlock("First Delivery");
            if (stats.deaths == 0) Unlock("Clean Run");
            if (stats.rank == "S") Unlock("S Rank Courier");
            if (stats.totalChips > 0 && stats.chipsCollected >= stats.totalChips) Unlock("Chip Hunter");
            if (stats.level.levelNumber == 5 || stats.level.levelNumber == 10 || stats.level.levelNumber == 14 || stats.level.levelNumber == 18) Unlock("District Complete");
            if (stats.memoryFound) Unlock("Memory Found");
            if (stats.level.levelNumber == 14) Unlock("Storm Runner");
            if (stats.level.levelNumber == 18) Unlock("Core Stabilized");
            if (stats.rank == "S" && stats.totalChips > 0 && stats.chipsCollected >= stats.totalChips && stats.damageTaken == 0) Unlock("Perfect Delivery");
        }

        public static void EvaluateRush(int roomsCleared)
        {
            if (roomsCleared >= 5) Unlock("Rush Rookie");
            if (roomsCleared >= 20) Unlock("Rush Master");
        }

        public static void Unlock(string achievementName)
        {
            SaveManager.SaveAchievement(achievementName);
        }
    }
}
