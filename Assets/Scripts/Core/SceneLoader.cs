using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravityCourier
{
    public class SceneLoader : MonoBehaviour
    {
        private IEnumerator Start()
        {
            if (SceneManager.GetActiveScene().name != "Boot")
            {
                yield break;
            }

            GameState.Phase = GamePhase.Boot;
            SaveManager.Load();
            AudioManager.Ensure();
            AchievementManager.Initialize();
            yield return null;
            LoadMainMenu();
        }

        public static void LoadBoot()
        {
            SceneManager.LoadScene("Boot");
        }

        public static void LoadMainMenu()
        {
            GameState.Phase = GamePhase.Menu;
            SceneManager.LoadScene("MainMenu");
        }

        public static void LoadCampaignLevel(int levelIndex)
        {
            GameState.SelectedMode = GameMode.Campaign;
            GameState.SelectedLevelIndex = Mathf.Clamp(levelIndex, 0, LevelDatabase.CampaignCount - 1);
            GameState.Phase = GamePhase.Playing;
            SceneManager.LoadScene("Game");
        }

        public static void LoadCourierRush()
        {
            GameState.SelectedMode = GameMode.CourierRush;
            GameState.SelectedLevelIndex = 0;
            GameState.Phase = GamePhase.Playing;
            SceneManager.LoadScene("Game");
        }
    }
}
