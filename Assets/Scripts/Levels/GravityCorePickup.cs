using UnityEngine;

namespace GravityCourier
{
    public class GravityCorePickup : MonoBehaviour
    {
        private bool pickedUp;

        private void OnTriggerStay(Collider other)
        {
            if (pickedUp || other.GetComponentInParent<PlayerController>() == null)
            {
                return;
            }

            if (InputManager.InteractPressed)
            {
                pickedUp = true;
                LevelManager.Instance?.PickupCore(this);
                ParticleSpawner.Burst(transform.position, new Color(1f, 0.45f, 0.08f), 30, 0.7f, 3.8f);
                gameObject.SetActive(false);
            }
        }
    }
}
