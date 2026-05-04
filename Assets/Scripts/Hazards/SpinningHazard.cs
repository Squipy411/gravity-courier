using UnityEngine;

namespace GravityCourier
{
    public class SpinningHazard : Hazard
    {
        public float speed = 80f;

        private void Update()
        {
            transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.World);
        }
    }
}
