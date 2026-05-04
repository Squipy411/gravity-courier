using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public class CourierRushManager : MonoBehaviour
    {
        private readonly HashSet<string> clearedRooms = new HashSet<string>();
        private int chips;
        private int damage;
        private int deaths;

        public int RoomsCleared => clearedRooms.Count;

        public LevelDefinition CreateRun()
        {
            int seed = System.DateTime.Now.DayOfYear * 1000 + System.DateTime.Now.Second;
            return CourierRushDatabase.BuildRun(seed);
        }

        public void MarkRoomCleared(string checkpointId, float elapsed, int totalChips)
        {
            if (checkpointId != null && checkpointId.StartsWith("rush_room_"))
            {
                clearedRooms.Add(checkpointId);
            }
        }

        public void RegisterChip()
        {
            chips++;
        }

        public void RegisterDamage(int amount)
        {
            damage += amount;
        }

        public void RegisterDeath()
        {
            deaths++;
        }

        public int CalculateFinalScore(float elapsed, int finalDeaths, int finalDamage)
        {
            int score = RoomsCleared * 1000 + chips * 150;
            score += Mathf.Max(0, Mathf.RoundToInt(180f - elapsed) * 12);
            score -= (deaths + finalDeaths) * 250;
            score -= (damage + finalDamage) * 80;
            return Mathf.Max(0, score);
        }
    }
}
