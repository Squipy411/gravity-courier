using UnityEngine;

namespace GravityCourier
{
    public class LaunchPad : MonoBehaviour
    {
        public Vector3 direction = new Vector3(0f, 1f, 0.3f);
        public float strength = 17f;

        private void OnTriggerEnter(Collider other)
        {
            var movement = other.GetComponentInParent<PlayerMovement>();
            if (movement == null)
            {
                return;
            }

            movement.AddImpulse(direction.normalized * strength, true);
            AudioManager.Play(AudioCue.DoubleJump, 0.7f);
            CameraShake.Shake(0.2f);
        }
    }
}
