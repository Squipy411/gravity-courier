using UnityEngine;

namespace GravityCourier
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
            {
                return;
            }

            var manager = new GameObject("GameManager");
            manager.AddComponent<GameManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SaveManager.Load();
            AudioManager.Ensure();
            AchievementManager.Initialize();
        }

        public void StartNewGame()
        {
            SaveManager.ResetProgress();
            GameState.StartedFromContinue = false;
            SceneLoader.LoadCampaignLevel(0);
        }

        public void ContinueCampaign()
        {
            SaveManager.Load();
            GameState.StartedFromContinue = true;
            int next = Mathf.Clamp(SaveManager.Data.highestUnlockedLevel - 1, 0, LevelDatabase.CampaignCount - 1);
            SceneLoader.LoadCampaignLevel(next);
        }

        public void StartLevel(int levelIndex)
        {
            SceneLoader.LoadCampaignLevel(levelIndex);
        }

        public void StartCourierRush()
        {
            SceneLoader.LoadCourierRush();
        }

        public void ReturnToMenu()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}
