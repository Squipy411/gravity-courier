using UnityEngine;

namespace GravityCourier
{
    public class FallingPlatformTrigger : MonoBehaviour
    {
        public FallingPlatform platform;

        private void OnTriggerEnter(Collider other)
        {
            if (platform != null && other.GetComponentInParent<PlayerMovement>() != null)
            {
                platform.TriggerFall();
            }
        }
    }
}
