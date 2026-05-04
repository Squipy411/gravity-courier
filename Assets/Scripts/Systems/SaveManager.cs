using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    [Serializable]
    public class LevelSaveEntry
    {
        public int levelNumber;
        public bool completed;
        public float bestTime = -1f;
        public string bestRank = "";
        public int bestChips;
        public int bestDeaths;
        public int bestDamage;
    }

    [Serializable]
    public class SaveData
    {
        public int highestUnlockedLevel = 1;
        public bool doubleJumpUnlocked;
        public bool rechargeRingsUnlocked;
        public bool strongBoostUnlocked;
        public bool hardModeUnlocked;
        public int rushBestScore;
        public float masterVolume = 0.8f;
        public bool muted;
        public float cameraSensitivity = 1f;
        public bool screenShake = true;
        public bool assistExtraTime;
        public bool assistReducedHazards;
        public bool assistSlowLasers;
        public List<LevelSaveEntry> levels = new List<LevelSaveEntry>();
        public List<string> memoryLogs = new List<string>();
        public List<string> achievements = new List<string>();
    }

    public static class SaveManager
    {
        private const string SaveKey = "GravityCourier.Save.v1";

        public static SaveData Data { get; private set; }

        public static void Load()
        {
            if (Data != null)
            {
                ApplySettingsToState();
                return;
            }

            string json = PlayerPrefs.GetString(SaveKey, "");
            if (string.IsNullOrEmpty(json))
            {
                Data = CreateDefaultData();
                Save();
                return;
            }

            try
            {
                Data = JsonUtility.FromJson<SaveData>(json) ?? CreateDefaultData();
            }
            catch
            {
                Data = CreateDefaultData();
            }

            EnsureLevelEntries();
            ApplySettingsToState();
        }

        public static void Save()
        {
            if (Data == null)
            {
                Data = CreateDefaultData();
            }

            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            float volume = Data != null ? Data.masterVolume : 0.8f;
            bool muted = Data != null && Data.muted;
            float sensitivity = Data != null ? Data.cameraSensitivity : 1f;
            bool shake = Data == null || Data.screenShake;
            bool extraTime = Data != null && Data.assistExtraTime;
            bool reducedHazards = Data != null && Data.assistReducedHazards;
            bool slowLasers = Data != null && Data.assistSlowLasers;

            Data = CreateDefaultData();
            Data.masterVolume = volume;
            Data.muted = muted;
            Data.cameraSensitivity = sensitivity;
            Data.screenShake = shake;
            Data.assistExtraTime = extraTime;
            Data.assistReducedHazards = reducedHazards;
            Data.assistSlowLasers = slowLasers;
            Save();
            ApplySettingsToState();
        }

        public static void CompleteLevel(int levelNumber, float time, string rank, int chips, int deaths, int damage, bool memoryFound)
        {
            Load();
            LevelSaveEntry entry = GetLevel(levelNumber);
            entry.completed = true;
            if (entry.bestTime < 0f || time < entry.bestTime)
            {
                entry.bestTime = time;
            }

            entry.bestRank = BetterRank(entry.bestRank, rank);
            entry.bestChips = Mathf.Max(entry.bestChips, chips);
            entry.bestDeaths = entry.bestDeaths == 0 ? deaths : Mathf.Min(entry.bestDeaths, deaths);
            entry.bestDamage = entry.bestDamage == 0 ? damage : Mathf.Min(entry.bestDamage, damage);

            if (memoryFound)
            {
                UnlockMemory("level-" + levelNumber);
            }

            UnlockLevel(levelNumber + 1);
            if (levelNumber >= 5)
            {
                Data.doubleJumpUnlocked = true;
            }

            if (levelNumber >= 10)
            {
                Data.rechargeRingsUnlocked = true;
            }

            if (levelNumber >= 14)
            {
                Data.strongBoostUnlocked = true;
            }

            if (levelNumber >= LevelDatabase.CampaignCount)
            {
                Data.hardModeUnlocked = true;
            }

            Save();
        }

        public static void UnlockLevel(int levelNumber)
        {
            Load();
            Data.highestUnlockedLevel = Mathf.Max(Data.highestUnlockedLevel, Mathf.Clamp(levelNumber, 1, LevelDatabase.CampaignCount));
            EnsureLevelEntries();
            Save();
        }

        public static void SetBestTime(int levelNumber, float time)
        {
            Load();
            LevelSaveEntry entry = GetLevel(levelNumber);
            if (entry.bestTime < 0f || time < entry.bestTime)
            {
                entry.bestTime = time;
                Save();
            }
        }

        public static void SetBestRank(int levelNumber, string rank)
        {
            Load();
            LevelSaveEntry entry = GetLevel(levelNumber);
            entry.bestRank = BetterRank(entry.bestRank, rank);
            Save();
        }

        public static void SaveSettings(float volume, bool muted, float cameraSensitivity, bool screenShake, bool extraTime, bool reducedHazards, bool slowLasers)
        {
            Load();
            Data.masterVolume = Mathf.Clamp01(volume);
            Data.muted = muted;
            Data.cameraSensitivity = Mathf.Clamp(cameraSensitivity, 0.35f, 2.5f);
            Data.screenShake = screenShake;
            Data.assistExtraTime = extraTime;
            Data.assistReducedHazards = reducedHazards;
            Data.assistSlowLasers = slowLasers;
            Save();
            ApplySettingsToState();
            AudioManager.ApplySettings();
        }

        public static void LoadSettings()
        {
            Load();
            ApplySettingsToState();
            AudioManager.ApplySettings();
        }

        public static void SaveAchievement(string achievementId)
        {
            Load();
            if (!Data.achievements.Contains(achievementId))
            {
                Data.achievements.Add(achievementId);
                Save();
            }
        }

        public static void UnlockMemory(string memoryId)
        {
            Load();
            if (!Data.memoryLogs.Contains(memoryId))
            {
                Data.memoryLogs.Add(memoryId);
                Save();
            }
        }

        public static void SetRushBestScore(int score)
        {
            Load();
            if (score > Data.rushBestScore)
            {
                Data.rushBestScore = score;
                Save();
            }
        }

        public static LevelSaveEntry GetLevel(int levelNumber)
        {
            Load();
            EnsureLevelEntries();
            return Data.levels[Mathf.Clamp(levelNumber - 1, 0, Data.levels.Count - 1)];
        }

        private static SaveData CreateDefaultData()
        {
            var data = new SaveData();
            Data = data;
            EnsureLevelEntries();
            return data;
        }

        private static void EnsureLevelEntries()
        {
            if (Data == null)
            {
                return;
            }

            while (Data.levels.Count < LevelDatabase.CampaignCount)
            {
                Data.levels.Add(new LevelSaveEntry { levelNumber = Data.levels.Count + 1 });
            }
        }

        private static void ApplySettingsToState()
        {
            if (Data == null)
            {
                return;
            }

            GameState.AssistExtraTime = Data.assistExtraTime;
            GameState.AssistReducedHazards = Data.assistReducedHazards;
            GameState.AssistSlowLasers = Data.assistSlowLasers;
        }

        private static string BetterRank(string current, string candidate)
        {
            return RankValue(candidate) > RankValue(current) ? candidate : current;
        }

        private static int RankValue(string rank)
        {
            switch (rank)
            {
                case "S": return 4;
                case "A": return 3;
                case "B": return 2;
                case "C": return 1;
                default: return 0;
            }
        }
    }
}
