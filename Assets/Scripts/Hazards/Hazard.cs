using UnityEngine;

namespace GravityCourier
{
    public class Hazard : MonoBehaviour
    {
        public int damage = 1;

        protected virtual bool IsDangerous => true;

        protected virtual void OnTriggerStay(Collider other)
        {
            if (!IsDangerous)
            {
                return;
            }

            var health = other.GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.Damage(transform.position, damage);
            }
        }
    }
}
