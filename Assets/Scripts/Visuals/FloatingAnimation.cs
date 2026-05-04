using UnityEngine;

namespace GravityCourier
{
    public class FloatingAnimation : MonoBehaviour
    {
        public float amplitude = 0.25f;
        public float speed = 1.5f;
        public float spin = 20f;

        private Vector3 origin;
        private float phase;

        private void Awake()
        {
            origin = transform.localPosition;
            phase = Random.value * 10f;
        }

        private void Update()
        {
            transform.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * speed + phase) * amplitude);
            transform.Rotate(Vector3.up, spin * Time.deltaTime, Space.World);
        }
    }
}
