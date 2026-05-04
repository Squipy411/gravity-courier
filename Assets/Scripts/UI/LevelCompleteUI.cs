using UnityEngine;
using UnityEngine.UI;

namespace GravityCourier
{
    public class LevelCompleteUI : MonoBehaviour
    {
        private RectTransform root;
        private Text title;
        private Text statsText;
        private Text story;

        public static LevelCompleteUI Create()
        {
            var canvas = UIFactory.CreateCanvas("Level Complete");
            var ui = canvas.gameObject.AddComponent<LevelCompleteUI>();
            ui.Build();
            ui.root.gameObject.SetActive(false);
            return ui;
        }

        private void Build()
        {
            root = UIFactory.Panel(transform, "Complete Root", new Color(0f, 0.04f, 0.06f, 0.9f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            title = UIFactory.Text(root, "Title", "", 42, TextAnchor.MiddleCenter, Color.white, new Vector2(0.18f, 0.74f), new Vector2(0.82f, 0.9f), Vector2.zero, Vector2.zero);
            statsText = UIFactory.Text(root, "Stats", "", 24, TextAnchor.UpperCenter, new Color(0.84f, 0.94f, 1f), new Vector2(0.22f, 0.38f), new Vector2(0.78f, 0.72f), Vector2.zero, Vector2.zero);
            story = UIFactory.Text(root, "Story", "", 21, TextAnchor.UpperCenter, new Color(0.05f, 0.9f, 0.7f), new Vector2(0.18f, 0.22f), new Vector2(0.82f, 0.38f), Vector2.zero, Vector2.zero);
        }

        public void Show(LevelRunStats stats)
        {
            root.gameObject.SetActive(true);
            title.text = stats.isCourierRush ? "COURIER RUSH COMPLETE" : stats.level.levelName + " COMPLETE";
            if (stats.isCourierRush)
            {
                statsText.text =
                    "Score: " + stats.rushScore + "\n" +
                    "Rooms Cleared: " + stats.rushRoomsCleared + "\n" +
                    "Time: " + stats.completionTime.ToString("0.00") + "\n" +
                    "Data Chips: " + stats.chipsCollected + "/" + stats.totalChips + "\n" +
                    "Best Score: " + SaveManager.Data.rushBestScore;
            }
            else
            {
                string best = stats.bestTime < 0f ? "NEW" : stats.bestTime.ToString("0.00");
                statsText.text =
                    "District: " + stats.level.districtName + "\n" +
                    "Time: " + stats.completionTime.ToString("0.00") + "  Best: " + best + (stats.newBestTime ? "  NEW BEST" : "") + "\n" +
                    "Deaths: " + stats.deaths + "  Damage: " + stats.damageTaken + "\n" +
                    "Data Chips: " + stats.chipsCollected + "/" + stats.totalChips + "  Memory: " + (stats.memoryFound ? "FOUND" : "MISSING") + "\n" +
                    "Rank: " + stats.rank;
            }

            story.text = stats.endingMessage;
            AddButtons(stats);
        }

        private void AddButtons(LevelRunStats stats)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                if (root.GetChild(i).name.Contains(" Button"))
                {
                    Destroy(root.GetChild(i).gameObject);
                }
            }

            UIFactory.Button(root, "Replay", new Vector2(0.24f, 0.09f), new Vector2(0.38f, 0.16f), Vector2.zero, Vector2.zero, () =>
            {
                if (stats.isCourierRush) SceneLoader.LoadCourierRush();
                else SceneLoader.LoadCampaignLevel(GameState.SelectedLevelIndex);
            });

            UIFactory.Button(root, stats.isCourierRush ? "Rush Again" : "Next Level", new Vector2(0.43f, 0.09f), new Vector2(0.57f, 0.16f), Vector2.zero, Vector2.zero, () =>
            {
                if (stats.isCourierRush)
                {
                    SceneLoader.LoadCourierRush();
                    return;
                }

                int next = Mathf.Min(GameState.SelectedLevelIndex + 1, LevelDatabase.CampaignCount - 1);
                SceneLoader.LoadCampaignLevel(next);
            });

            UIFactory.Button(root, "Main Menu", new Vector2(0.62f, 0.09f), new Vector2(0.76f, 0.16f), Vector2.zero, Vector2.zero, SceneLoader.LoadMainMenu);
        }
    }
}
