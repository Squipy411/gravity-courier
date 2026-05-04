using UnityEngine;
using UnityEngine.UI;

namespace GravityCourier
{
    public class SettingsUI : MonoBehaviour
    {
        private RectTransform panel;
        private Slider volume;
        private Slider sensitivity;
        private Toggle mute;
        private Toggle shake;
        private Toggle extraTime;
        private Toggle reducedHazards;
        private Toggle slowLasers;

        public void Build(Transform parent)
        {
            SaveManager.Load();
            panel = UIFactory.Panel(parent, "Settings Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.86f), Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Settings Title", "SETTINGS", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.86f), Vector2.one, Vector2.zero, Vector2.zero);
            volume = UIFactory.Slider(panel, "Master Volume", SaveManager.Data.masterVolume, 0f, 1f, new Vector2(0.18f, 0.68f), new Vector2(0.82f, 0.73f), Vector2.zero, Vector2.zero);
            sensitivity = UIFactory.Slider(panel, "Camera Sensitivity", SaveManager.Data.cameraSensitivity, 0.35f, 2.5f, new Vector2(0.18f, 0.54f), new Vector2(0.82f, 0.59f), Vector2.zero, Vector2.zero);
            mute = UIFactory.Toggle(panel, "Mute", SaveManager.Data.muted, new Vector2(0.18f, 0.43f), new Vector2(0.48f, 0.49f), Vector2.zero, Vector2.zero);
            shake = UIFactory.Toggle(panel, "Screen Shake", SaveManager.Data.screenShake, new Vector2(0.52f, 0.43f), new Vector2(0.82f, 0.49f), Vector2.zero, Vector2.zero);
            extraTime = UIFactory.Toggle(panel, "Assist: Extra Time", SaveManager.Data.assistExtraTime, new Vector2(0.18f, 0.33f), new Vector2(0.48f, 0.39f), Vector2.zero, Vector2.zero);
            reducedHazards = UIFactory.Toggle(panel, "Assist: Fewer Hazards", SaveManager.Data.assistReducedHazards, new Vector2(0.52f, 0.33f), new Vector2(0.82f, 0.39f), Vector2.zero, Vector2.zero);
            slowLasers = UIFactory.Toggle(panel, "Assist: Slower Lasers", SaveManager.Data.assistSlowLasers, new Vector2(0.18f, 0.23f), new Vector2(0.52f, 0.29f), Vector2.zero, Vector2.zero);
            UIFactory.Button(panel, "Apply", new Vector2(0.34f, 0.08f), new Vector2(0.48f, 0.16f), Vector2.zero, Vector2.zero, Apply);
            UIFactory.Button(panel, "Close", new Vector2(0.52f, 0.08f), new Vector2(0.66f, 0.16f), Vector2.zero, Vector2.zero, () => Show(false));
            Show(false);
        }

        public void Show(bool show)
        {
            if (panel != null)
            {
                panel.gameObject.SetActive(show);
            }
        }

        private void Apply()
        {
            SaveManager.SaveSettings(volume.value, mute.isOn, sensitivity.value, shake.isOn, extraTime.isOn, reducedHazards.isOn, slowLasers.isOn);
        }
    }
}
