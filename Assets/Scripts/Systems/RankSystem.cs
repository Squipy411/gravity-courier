using UnityEngine;

namespace GravityCourier
{
    public class LevelRunStats
    {
        public LevelDefinition level;
        public float completionTime;
        public float bestTime;
        public int deaths;
        public int damageTaken;
        public int chipsCollected;
        public int totalChips;
        public bool memoryFound;
        public string rank;
        public bool newBestTime;
        public bool isCourierRush;
        public int rushRoomsCleared;
        public int rushScore;
        public string endingMessage;
    }

    public static class RankSystem
    {
        public static string Calculate(LevelDefinition level, float completionTime, int deaths, int damageTaken, int chipsCollected, int totalChips, bool memoryFound)
        {
            float adjusted = completionTime + deaths * 6f + damageTaken * 2.5f;
            int chipBonus = totalChips == 0 ? 1 : chipsCollected * 100 / Mathf.Max(1, totalChips);

            if (adjusted <= level.sRankTime && deaths == 0 && damageTaken == 0 && chipBonus >= 75)
            {
                return "S";
            }

            if (adjusted <= level.aRankTime && deaths <= 1 && chipBonus >= 50)
            {
                return "A";
            }

            if (adjusted <= level.bRankTime)
            {
                return "B";
            }

            return "C";
        }

        public static string Estimate(LevelDefinition level, float elapsed, int deaths, int damage)
        {
            if (level == null)
            {
                return "";
            }

            float adjusted = elapsed + deaths * 6f + damage * 2.5f;
            if (adjusted <= level.sRankTime) return "S";
            if (adjusted <= level.aRankTime) return "A";
            if (adjusted <= level.bRankTime) return "B";
            return "C";
        }
    }
}
