using UnityEngine;

namespace GravityCourier
{
    public class CreditsUI : MonoBehaviour
    {
        private RectTransform panel;

        public void Build(Transform parent)
        {
            panel = UIFactory.Panel(parent, "Credits Panel", new Color(0f, 0.04f, 0.06f, 0.94f), new Vector2(0.2f, 0.18f), new Vector2(0.8f, 0.82f), Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Title", "CREDITS", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 0.82f), Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.Text(panel, "Body",
                "Gravity Courier\n\nA small original Unity WebGL game.\n\nAll gameplay code, level data, generated materials, procedural visuals, and synthesized audio were created for this project.\n\nNo paid asset packs, copyrighted music, ripped models, backends, or external game assets are used.",
                22, TextAnchor.UpperCenter, new Color(0.84f, 0.94f, 1f), new Vector2(0.12f, 0.2f), new Vector2(0.88f, 0.76f), Vector2.zero, Vector2.zero);
            UIFactory.Button(panel, "Close", new Vector2(0.42f, 0.08f), new Vector2(0.58f, 0.16f), Vector2.zero, Vector2.zero, () => Show(false));
            Show(false);
        }

        public void Show(bool show)
        {
            panel.gameObject.SetActive(show);
        }
    }
}
