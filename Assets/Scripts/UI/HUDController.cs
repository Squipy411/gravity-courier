using UnityEngine;
using UnityEngine.UI;

namespace GravityCourier
{
    public class HUDController : MonoBehaviour
    {
        private Text header;
        private Text objective;
        private Text timer;
        private Text chips;
        private Text deaths;
        private Text rank;
        private Image stabilityFill;
        private Image boostFill;
        private Text message;
        private float messageTimer;

        public static HUDController Create()
        {
            var canvas = UIFactory.CreateCanvas("HUD");
            return canvas.gameObject.AddComponent<HUDController>();
        }

        private void Awake()
        {
            header = UIFactory.Text(transform, "Header", "", 20, TextAnchor.UpperLeft, Color.white, new Vector2(0f, 1f), new Vector2(0.48f, 1f), new Vector2(24f, -84f), new Vector2(0f, -18f));
            objective = UIFactory.Text(transform, "Objective", "", 18, TextAnchor.UpperLeft, new Color(0.75f, 0.95f, 1f), new Vector2(0f, 1f), new Vector2(0.54f, 1f), new Vector2(24f, -122f), new Vector2(0f, -86f));
            timer = UIFactory.Text(transform, "Timer", "", 32, TextAnchor.UpperRight, Color.white, new Vector2(0.68f, 1f), new Vector2(1f, 1f), new Vector2(0f, -84f), new Vector2(-24f, -18f));
            chips = UIFactory.Text(transform, "Chips", "", 18, TextAnchor.UpperRight, new Color(1f, 0.9f, 0.2f), new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -125f), new Vector2(-24f, -86f));
            deaths = UIFactory.Text(transform, "Deaths", "", 18, TextAnchor.UpperRight, new Color(1f, 0.55f, 0.42f), new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -150f), new Vector2(-24f, -110f));
            rank = UIFactory.Text(transform, "Rank", "", 22, TextAnchor.UpperRight, new Color(0.05f, 0.9f, 0.7f), new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -182f), new Vector2(-24f, -142f));

            var stabilityBg = UIFactory.Panel(transform, "Stability BG", new Color(0.05f, 0.08f, 0.1f, 0.7f), new Vector2(0.32f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, -60f), new Vector2(0f, -36f));
            stabilityFill = UIFactory.Panel(stabilityBg, "Stability Fill", new Color(1f, 0.45f, 0.08f, 0.92f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>();
            var boostBg = UIFactory.Panel(transform, "Boost BG", new Color(0.05f, 0.08f, 0.1f, 0.7f), new Vector2(0.32f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, -92f), new Vector2(0f, -74f));
            boostFill = UIFactory.Panel(boostBg, "Boost Fill", new Color(0.1f, 0.65f, 1f, 0.92f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>();
            message = UIFactory.Text(transform, "Message", "", 24, TextAnchor.MiddleCenter, Color.white, new Vector2(0.18f, 0.68f), new Vector2(0.82f, 0.84f), Vector2.zero, Vector2.zero);
        }

        private void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.unscaledDeltaTime;
                if (messageTimer <= 0f)
                {
                    message.text = "";
                }
            }
        }

        public void UpdateHud(LevelDefinition level, float elapsed, bool hasCore, float timeRemaining, float maxTime, int chipCount, int totalChips, int deathCount, int damage, string rankEstimate, float boostCooldown)
        {
            header.text = level.districtName + " / " + level.levelName;
            timer.text = hasCore ? "STABILITY " + timeRemaining.ToString("0.0") : "TIME " + elapsed.ToString("0.0");
            chips.text = "DATA " + chipCount + "/" + totalChips;
            deaths.text = "DEATHS " + deathCount + "  DAMAGE " + damage;
            rank.text = "EST. RANK " + rankEstimate;
            stabilityFill.rectTransform.anchorMax = new Vector2(hasCore ? Mathf.Clamp01(timeRemaining / Mathf.Max(0.01f, maxTime)) : 1f, 1f);
            boostFill.rectTransform.anchorMax = new Vector2(1f - boostCooldown, 1f);
        }

        public void SetObjective(string text)
        {
            objective.text = text;
        }

        public void ShowIntro(string text)
        {
            message.text = text;
            messageTimer = 5f;
        }
    }
}
