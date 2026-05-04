using UnityEngine;

namespace GravityCourier
{
    public class GravityPad : MonoBehaviour
    {
        public float gravityScale = 0.45f;
        public float duration = 2.2f;

        private void OnTriggerEnter(Collider other)
        {
            var movement = other.GetComponentInParent<PlayerMovement>();
            if (movement != null)
            {
                movement.ModifyGravity(gravityScale, duration);
                ParticleSpawner.Burst(transform.position + Vector3.up, new Color(0.65f, 0.25f, 1f), 18, 0.55f, 2.8f);
            }
        }
    }
}
