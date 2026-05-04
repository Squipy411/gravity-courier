using UnityEngine;

namespace GravityCourier
{
    public class LevelSelectUI : MonoBehaviour
    {
        private RectTransform panel;

        public void Build(Transform parent)
        {
            panel = UIFactory.Panel(parent, "Level Select Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.12f, 0.09f), new Vector2(0.88f, 0.9f), Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Title", "LEVEL SELECT", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.87f), Vector2.one, Vector2.zero, Vector2.zero);
            Refresh();
            Show(false);
        }

        public void Show(bool show)
        {
            if (show)
            {
                Refresh();
            }

            panel.gameObject.SetActive(show);
        }

        private void Refresh()
        {
            SaveManager.Load();
            for (int i = panel.childCount - 1; i >= 0; i--)
            {
                if (panel.GetChild(i).name.Contains("Level "))
                {
                    Destroy(panel.GetChild(i).gameObject);
                }
            }

            int unlocked = SaveManager.Data.highestUnlockedLevel;
            for (int i = 0; i < LevelDatabase.CampaignCount; i++)
            {
                LevelDefinition level = LevelDatabase.GetCampaignLevel(i);
                int row = i / 3;
                int col = i % 3;
                float x0 = 0.08f + col * 0.3f;
                float y0 = 0.72f - row * 0.105f;
                bool available = i < unlocked;
                string label = available ? level.levelNumber + ". " + level.levelName : level.levelNumber + ". LOCKED";
                var button = UIFactory.Button(panel, label, new Vector2(x0, y0), new Vector2(x0 + 0.26f, y0 + 0.065f), Vector2.zero, Vector2.zero, () => { });
                int index = i;
                button.interactable = available;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    AudioManager.Play(AudioCue.MenuSelect, 0.65f);
                    SceneLoader.LoadCampaignLevel(index);
                });
            }

            UIFactory.Button(panel, "Close", new Vector2(0.42f, 0.04f), new Vector2(0.58f, 0.105f), Vector2.zero, Vector2.zero, () => Show(false));
        }
    }
}
