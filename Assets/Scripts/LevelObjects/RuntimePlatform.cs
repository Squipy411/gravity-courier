using UnityEngine;

namespace GravityCourier
{
    public class RuntimePlatform : MonoBehaviour
    {
        public PlatformStyle style;

        private void Awake()
        {
            gameObject.layer = 0;
        }
    }
}
