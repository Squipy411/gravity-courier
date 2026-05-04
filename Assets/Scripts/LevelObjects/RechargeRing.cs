using UnityEngine;

namespace GravityCourier
{
    public class RechargeRing : MonoBehaviour
    {
        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected)
            {
                return;
            }

            var movement = other.GetComponentInParent<PlayerMovement>();
            if (movement == null)
            {
                return;
            }

            collected = true;
            movement.RechargeBoost();
            AudioManager.Play(AudioCue.Checkpoint, 0.65f);
            gameObject.SetActive(false);
        }
    }
}
