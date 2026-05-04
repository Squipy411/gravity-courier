using UnityEngine;

namespace GravityCourier
{
    public class AchievementsUI : MonoBehaviour
    {
        private RectTransform panel;

        public void Build(Transform parent)
        {
            panel = UIFactory.Panel(parent, "Achievements Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.86f), Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Title", "ACHIEVEMENTS", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.86f), Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.Button(panel, "Close", new Vector2(0.42f, 0.06f), new Vector2(0.58f, 0.13f), Vector2.zero, Vector2.zero, () => Show(false));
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
                if (panel.GetChild(i).name.StartsWith("Achievement"))
                {
                    Destroy(panel.GetChild(i).gameObject);
                }
            }

            for (int i = 0; i < AchievementManager.AllAchievements.Length; i++)
            {
                string achievement = AchievementManager.AllAchievements[i];
                bool unlocked = SaveManager.Data.achievements.Contains(achievement);
                float y = 0.76f - i * 0.055f;
                UIFactory.Text(panel, "Achievement " + i, (unlocked ? "[OK] " : "[--] ") + achievement, 19, TextAnchor.MiddleLeft, unlocked ? new Color(0.05f, 0.9f, 0.7f) : new Color(0.58f, 0.68f, 0.72f), new Vector2(0.18f, y), new Vector2(0.82f, y + 0.045f), Vector2.zero, Vector2.zero);
            }
        }
    }
}
