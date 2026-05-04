using UnityEngine;

namespace GravityCourier
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private float trauma;
        private Vector3 offset;

        public Vector3 Offset => offset;

        private void Awake()
        {
            Instance = this;
        }

        public static void Shake(float amount)
        {
            if (Instance == null)
            {
                return;
            }

            SaveManager.Load();
            if (!SaveManager.Data.screenShake)
            {
                return;
            }

            Instance.trauma = Mathf.Clamp01(Instance.trauma + amount);
        }

        private void LateUpdate()
        {
            if (trauma <= 0f)
            {
                offset = Vector3.zero;
                return;
            }

            float strength = trauma * trauma * 0.25f;
            offset = new Vector3(
                (Mathf.PerlinNoise(Time.time * 28f, 0.1f) - 0.5f) * strength,
                (Mathf.PerlinNoise(0.1f, Time.time * 31f) - 0.5f) * strength,
                0f);
            trauma = Mathf.Max(0f, trauma - Time.deltaTime * 1.8f);
        }
    }
}
