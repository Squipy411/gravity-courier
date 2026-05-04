using UnityEngine;

namespace GravityCourier
{
    public class CourierRushUI : MonoBehaviour
    {
        private RectTransform panel;

        public void Build(Transform parent)
        {
            SaveManager.Load();
            panel = UIFactory.Panel(parent, "Courier Rush Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.2f, 0.18f), new Vector2(0.8f, 0.82f), Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Title", "COURIER RUSH", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.82f), Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Body",
                "Semi-random courier route using twelve handcrafted room templates.\n\nClear rooms, collect chips, and keep core stability alive. Best score saves locally.\n\nBest Score: " + SaveManager.Data.rushBestScore,
                23, TextAnchor.UpperCenter, new Color(0.84f, 0.94f, 1f), new Vector2(0.12f, 0.32f), new Vector2(0.88f, 0.75f), Vector2.zero, Vector2.zero);
            UIFactory.Button(panel, "Start Rush", new Vector2(0.32f, 0.12f), new Vector2(0.48f, 0.2f), Vector2.zero, Vector2.zero, () => GameManager.Instance.StartCourierRush());
            UIFactory.Button(panel, "Close", new Vector2(0.52f, 0.12f), new Vector2(0.68f, 0.2f), Vector2.zero, Vector2.zero, () => Show(false));
            Show(false);
        }

        public void Show(bool show)
        {
            panel.gameObject.SetActive(show);
        }
    }
}
