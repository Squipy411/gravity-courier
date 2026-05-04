using UnityEngine;

namespace GravityCourier
{
    public class MainMenuUI : MonoBehaviour
    {
        private Canvas canvas;
        private SettingsUI settings;
        private LevelSelectUI levelSelect;
        private AchievementsUI achievements;
        private CreditsUI credits;
        private CourierRushUI rush;
        private RectTransform controlsPanel;

        private void Awake()
        {
            SaveManager.Load();
            AudioManager.Ensure();
            Build();
        }

        private void Build()
        {
            canvas = UIFactory.CreateCanvas("Main Menu Canvas");
            canvas.sortingOrder = 20;
            BuildBackground(canvas.transform);
            UIFactory.Text(canvas.transform, "Title", "GRAVITY COURIER", 58, TextAnchor.MiddleLeft, Color.white, new Vector2(0.08f, 0.72f), new Vector2(0.74f, 0.92f), Vector2.zero, Vector2.zero);
            UIFactory.Text(canvas.transform, "Subtitle", "Bolt-9 delivery route active / unstable gravity cores / sky-city ruins", 22, TextAnchor.UpperLeft, new Color(0.75f, 0.95f, 1f), new Vector2(0.085f, 0.66f), new Vector2(0.75f, 0.74f), Vector2.zero, Vector2.zero);

            AddMenuButton("New Game", 0, () => GameManager.Instance.StartNewGame());
            AddMenuButton("Continue", 1, () => GameManager.Instance.ContinueCampaign());
            AddMenuButton("Level Select", 2, () => levelSelect.Show(true));
            AddMenuButton("Courier Rush", 3, () => rush.Show(true));
            AddMenuButton("Settings", 4, () => settings.Show(true));
            AddMenuButton("Controls", 5, () => controlsPanel.gameObject.SetActive(true));
            AddMenuButton("Achievements", 6, () => achievements.Show(true));
            AddMenuButton("Credits", 7, () => credits.Show(true));

            UIFactory.Text(canvas.transform, "Version", "v" + BuildInfo.Version + " / WebGL build target", 16, TextAnchor.LowerRight, new Color(0.72f, 0.82f, 0.88f), new Vector2(0.65f, 0.02f), new Vector2(0.98f, 0.08f), Vector2.zero, Vector2.zero);

            settings = canvas.gameObject.AddComponent<SettingsUI>();
            settings.Build(canvas.transform);
            levelSelect = canvas.gameObject.AddComponent<LevelSelectUI>();
            levelSelect.Build(canvas.transform);
            achievements = canvas.gameObject.AddComponent<AchievementsUI>();
            achievements.Build(canvas.transform);
            credits = canvas.gameObject.AddComponent<CreditsUI>();
            credits.Build(canvas.transform);
            rush = canvas.gameObject.AddComponent<CourierRushUI>();
            rush.Build(canvas.transform);
            BuildControls(canvas.transform);
        }

        private void AddMenuButton(string text, int index, UnityEngine.Events.UnityAction action)
        {
            float top = 0.58f - index * 0.061f;
            UIFactory.Button(canvas.transform, text, new Vector2(0.085f, top), new Vector2(0.31f, top + 0.045f), Vector2.zero, Vector2.zero, action);
        }

        private static void BuildBackground(Transform parent)
        {
            UIFactory.Panel(parent, "Sky Gradient", new Color(0.05f, 0.11f, 0.16f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            for (int i = 0; i < 9; i++)
            {
                RectTransform band = UIFactory.Panel(parent, "Cloud Band", new Color(0.08f + i * 0.012f, 0.16f + i * 0.012f, 0.22f + i * 0.012f, 0.78f), new Vector2(0f, i * 0.075f), new Vector2(1f, i * 0.075f + 0.04f), Vector2.zero, Vector2.zero);
                band.localRotation = Quaternion.Euler(0f, 0f, -2f + i * 0.4f);
            }
            UIFactory.Panel(parent, "Neon Route", new Color(0.05f, 0.9f, 0.7f, 0.22f), new Vector2(0.5f, 0.52f), new Vector2(0.98f, 0.55f), Vector2.zero, Vector2.zero);
            UIFactory.Panel(parent, "Core Warning", new Color(1f, 0.22f, 0.08f, 0.18f), new Vector2(0.46f, 0.25f), new Vector2(1f, 0.29f), Vector2.zero, Vector2.zero);
        }

        private void BuildControls(Transform parent)
        {
            controlsPanel = UIFactory.Panel(parent, "Controls Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.2f, 0.17f), new Vector2(0.8f, 0.84f), Vector2.zero, Vector2.zero);
            UIFactory.Text(controlsPanel, "Controls Title", "CONTROLS", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.82f), Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.Text(controlsPanel, "Controls Text",
                "W/A/S/D move\nSpace jump\nShift boost\nE pick up and deliver\nR restart from checkpoint\nEsc pause\nM mute\nTab objective\nMouse look / C reset camera\nQ and arrow keys rotate camera fallback",
                23, TextAnchor.UpperCenter, new Color(0.84f, 0.94f, 1f), new Vector2(0.12f, 0.22f), new Vector2(0.88f, 0.78f), Vector2.zero, Vector2.zero);
            UIFactory.Button(controlsPanel, "Close", new Vector2(0.42f, 0.08f), new Vector2(0.58f, 0.16f), Vector2.zero, Vector2.zero, () => controlsPanel.gameObject.SetActive(false));
            controlsPanel.gameObject.SetActive(false);
        }
    }
}
