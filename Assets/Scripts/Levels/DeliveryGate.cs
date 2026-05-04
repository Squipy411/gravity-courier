using UnityEngine;

namespace GravityCourier
{
    public class DeliveryGate : MonoBehaviour
    {
        public bool active;

        private Renderer gateRenderer;
        private Light gateLight;

        private void Awake()
        {
            gateRenderer = GetComponent<Renderer>();
            gateLight = GetComponentInChildren<Light>();
            SetActive(false);
        }

        public void SetActive(bool value)
        {
            active = value;
            if (gateRenderer != null)
            {
                gateRenderer.sharedMaterial = MaterialLibrary.Get(value ? "GateGlow" : "PlatformEdge");
            }

            if (gateLight != null)
            {
                gateLight.enabled = value;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (!active || other.GetComponentInParent<PlayerController>() == null)
            {
                return;
            }

            if (InputManager.InteractPressed)
            {
                LevelManager.Instance?.DeliverCore(this);
            }
        }
    }
}
