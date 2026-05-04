using UnityEngine;

namespace GravityCourier
{
    public class PauseMenuUI : MonoBehaviour
    {
        private RectTransform root;

        public static PauseMenuUI Create()
        {
            var canvas = UIFactory.CreateCanvas("Pause Menu");
            var ui = canvas.gameObject.AddComponent<PauseMenuUI>();
            ui.Build();
            ui.Show(false);
            return ui;
        }

        private void Build()
        {
            root = UIFactory.Panel(transform, "Pause Root", new Color(0f, 0.03f, 0.05f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIFactory.Text(root, "Title", "PAUSED", 44, TextAnchor.MiddleCenter, Color.white, new Vector2(0.35f, 0.72f), new Vector2(0.65f, 0.86f), Vector2.zero, Vector2.zero);
            AddButton("Resume", 0, () => LevelManager.Instance.Resume());
            AddButton("Restart Checkpoint", 1, () => { LevelManager.Instance.Resume(); LevelManager.Instance.RestartFromCheckpoint(false); });
            AddButton("Restart Level", 2, () => LevelManager.Instance.RestartLevel());
            AddButton("Level Select", 3, () => SceneLoader.LoadMainMenu());
            AddButton("Main Menu", 4, () => LevelManager.Instance.MainMenu());
        }

        public void Show(bool show)
        {
            if (root != null)
            {
                root.gameObject.SetActive(show);
            }
        }

        private void AddButton(string text, int index, UnityEngine.Events.UnityAction action)
        {
            float top = 0.62f - index * 0.09f;
            UIFactory.Button(root, text, new Vector2(0.39f, top), new Vector2(0.61f, top + 0.06f), Vector2.zero, Vector2.zero, action);
        }
    }
}
