using UnityEngine;

namespace GravityCourier
{
    public class FallZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerMovement>() != null)
            {
                LevelManager.Instance?.RestartFromCheckpoint(true);
            }
        }
    }
}
