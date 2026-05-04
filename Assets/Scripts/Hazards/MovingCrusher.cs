using UnityEngine;

namespace GravityCourier
{
    public class MovingCrusher : Hazard
    {
        public Vector3 startPosition;
        public Vector3 endPosition;
        public float interval = 1.6f;

        private void Start()
        {
            if (startPosition == Vector3.zero)
            {
                startPosition = transform.position;
            }
        }

        private void Update()
        {
            float t = Mathf.PingPong(Time.time / Mathf.Max(0.1f, interval), 1f);
            transform.position = Vector3.Lerp(startPosition, endPosition, t * t * (3f - 2f * t));
        }
    }
}
