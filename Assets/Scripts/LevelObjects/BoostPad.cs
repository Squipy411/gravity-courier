using UnityEngine;

namespace GravityCourier
{
    public class BoostPad : MonoBehaviour
    {
        public Vector3 direction = Vector3.forward;
        public float strength = 18f;

        private void OnTriggerEnter(Collider other)
        {
            var movement = other.GetComponentInParent<PlayerMovement>();
            if (movement == null)
            {
                return;
            }

            movement.AddImpulse(direction.normalized * strength, false);
            AudioManager.Play(AudioCue.Boost, 0.7f);
            CameraShake.Shake(0.16f);
        }
    }
}
