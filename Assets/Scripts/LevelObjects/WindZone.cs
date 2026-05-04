using UnityEngine;

namespace GravityCourier
{
    public class WindZone : MonoBehaviour
    {
        public Vector3 direction = Vector3.forward;
        public float force = 16f;

        private void OnTriggerStay(Collider other)
        {
            var movement = other.GetComponentInParent<PlayerMovement>();
            if (movement != null)
            {
                movement.ApplyWind(direction.normalized * force);
            }
        }
    }
}
