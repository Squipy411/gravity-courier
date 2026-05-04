using UnityEngine;

namespace GravityCourier
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 startPosition;
        public Vector3 endPosition;
        public float duration = 2.5f;

        private void Start()
        {
            if (startPosition == Vector3.zero)
            {
                startPosition = transform.position;
            }
        }

        private void Update()
        {
            float t = Mathf.PingPong(Time.time / Mathf.Max(0.1f, duration), 1f);
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
        }
    }
}
