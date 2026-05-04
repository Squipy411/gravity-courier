using UnityEngine;

namespace GravityCourier
{
    public class LaserBarrier : Hazard
    {
        public float interval = 1.4f;
        public float phase;

        private Renderer laserRenderer;
        private Collider laserCollider;
        private bool active;

        protected override bool IsDangerous => active;

        private void Awake()
        {
            laserRenderer = GetComponent<Renderer>();
            laserCollider = GetComponent<Collider>();
        }

        private void Update()
        {
            float slowed = GameState.AssistSlowLasers ? interval * 1.35f : interval;
            active = Mathf.PingPong(Time.time + phase, slowed) > slowed * 0.42f;
            if (laserRenderer != null)
            {
                laserRenderer.enabled = active || Mathf.PingPong(Time.time + phase, slowed) > slowed * 0.25f;
                laserRenderer.sharedMaterial = active ? MaterialLibrary.Get("LaserGlow") : MaterialLibrary.Get("Danger");
            }

            if (laserCollider != null)
            {
                laserCollider.enabled = active;
            }
        }
    }
}
