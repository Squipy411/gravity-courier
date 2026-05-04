using UnityEngine;

namespace GravityCourier
{
    public class SimpleBillboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            if (Camera.main != null)
            {
                transform.forward = Camera.main.transform.forward;
            }
        }
    }
}
