using UnityEngine;

namespace GravityCourier
{
    public class StormArc : Hazard
    {
        public float interval = 1.1f;
        public float phase;

        private Renderer arcRenderer;
        private Collider arcCollider;
        private bool active;

        protected override bool IsDangerous => active;

        private void Awake()
        {
            arcRenderer = GetComponent<Renderer>();
            arcCollider = GetComponent<Collider>();
        }

        private void Update()
        {
            float cycle = Mathf.PingPong(Time.time + phase, interval);
            active = cycle > interval * 0.55f;
            if (arcRenderer != null)
            {
                arcRenderer.enabled = true;
                arcRenderer.sharedMaterial = active ? MaterialLibrary.Get("StormGlow") : MaterialLibrary.Get("Gravity");
                transform.localScale = new Vector3(transform.localScale.x, active ? 1.1f : 0.55f, transform.localScale.z);
            }

            if (arcCollider != null)
            {
                arcCollider.enabled = active;
            }

            if (active && Mathf.Abs(cycle - interval * 0.6f) < Time.deltaTime)
            {
                AudioManager.Play(AudioCue.HazardPulse, 0.35f);
            }
        }
    }
}
