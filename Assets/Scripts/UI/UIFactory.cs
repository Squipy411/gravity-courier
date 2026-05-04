using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GravityCourier
{
    public static class UIFactory
    {
        public static Font Font
        {
            get
            {
                Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null)
                {
                    font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }

                return font;
            }
        }

        public static Canvas CreateCanvas(string name)
        {
            EnsureEventSystem();
            var canvasObject = new GameObject(name);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280f, 720f);
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform Panel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var image = go.AddComponent<Image>();
            image.color = color;
            return rect;
        }

        public static Text Text(Transform parent, string name, string value, int size, TextAnchor anchor, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var text = go.AddComponent<Text>();
            text.font = Font;
            text.text = value;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Max(10, size / 2);
            text.resizeTextMaxSize = size;
            return text;
        }

        public static Button Button(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label + " Button");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.08f, 0.18f, 0.24f, 0.92f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.colors = ButtonColors();
            button.onClick.AddListener(() =>
            {
                AudioManager.Play(AudioCue.MenuSelect, 0.65f);
                action?.Invoke();
            });

            Text(go.transform, "Label", label, 22, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return button;
        }

        public static Toggle Toggle(Transform parent, string label, bool value, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(label + " Toggle");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var toggle = go.AddComponent<Toggle>();
            var bg = Panel(go.transform, "Box", new Color(0.08f, 0.18f, 0.24f, 1f), new Vector2(0f, 0.2f), new Vector2(0f, 0.8f), new Vector2(0f, 0f), new Vector2(28f, 0f));
            var check = Panel(bg, "Check", new Color(0.05f, 0.9f, 0.7f, 1f), Vector2.zero, Vector2.one, new Vector2(5f, 5f), new Vector2(-5f, -5f));
            toggle.targetGraphic = bg.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = value;
            Text(go.transform, "Label", label, 18, TextAnchor.MiddleLeft, Color.white, new Vector2(0f, 0f), Vector2.one, new Vector2(38f, 0f), Vector2.zero);
            return toggle;
        }

        public static Slider Slider(Transform parent, string label, float value, float min, float max, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            Text(parent, label + " Label", label, 18, TextAnchor.MiddleLeft, Color.white, anchorMin, anchorMax, offsetMin + new Vector2(0f, 34f), offsetMax + new Vector2(0f, 34f));
            var go = new GameObject(label + " Slider");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var slider = go.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            slider.targetGraphic = Panel(go.transform, "Background", new Color(0.07f, 0.12f, 0.16f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>();
            slider.fillRect = Panel(go.transform, "Fill", new Color(0.05f, 0.9f, 0.7f, 1f), Vector2.zero, new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            slider.handleRect = Panel(go.transform, "Handle", Color.white, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(-8f, -4f), new Vector2(8f, 4f));
            return slider;
        }

        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(parent.GetChild(i).gameObject);
            }
        }

        private static ColorBlock ButtonColors()
        {
            var colors = ColorBlock.defaultColorBlock;
            colors.normalColor = new Color(0.08f, 0.18f, 0.24f, 0.94f);
            colors.highlightedColor = new Color(0.08f, 0.42f, 0.55f, 0.96f);
            colors.pressedColor = new Color(0.05f, 0.9f, 0.7f, 0.95f);
            colors.selectedColor = colors.highlightedColor;
            return colors;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
