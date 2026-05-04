using UnityEngine;

namespace GravityCourier
{
    public class TrailController : MonoBehaviour
    {
        private TrailRenderer trail;

        private void Awake()
        {
            trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.22f;
            trail.startWidth = 0.45f;
            trail.endWidth = 0f;
            trail.material = MaterialLibrary.Get("BoostGlow");
            trail.emitting = false;
        }

        public void SetBoosting(bool boosting)
        {
            if (trail != null)
            {
                trail.emitting = boosting;
            }
        }
    }
}
