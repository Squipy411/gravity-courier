using System.Collections;
using UnityEngine;

namespace GravityCourier
{
    public class PlayerVisuals : MonoBehaviour
    {
        private Transform visualRoot;
        private Renderer[] renderers;
        private TrailController trail;
        private Light coreLight;
        private float bobPhase;

        private void Awake()
        {
            BuildVisuals();
        }

        private void Update()
        {
            bobPhase += Time.deltaTime * 5f;
            if (visualRoot != null)
            {
                visualRoot.localPosition = Vector3.up * (Mathf.Sin(bobPhase) * 0.05f);
            }
        }

        public void SetMotion(Vector3 horizontalVelocity, float verticalVelocity, bool boosting)
        {
            if (visualRoot == null)
            {
                return;
            }

            float lean = Mathf.Clamp(horizontalVelocity.magnitude / 12f, 0f, 1f) * 10f;
            float fallTilt = Mathf.Clamp(-verticalVelocity / 35f, -1f, 1f) * 8f;
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, Quaternion.Euler(fallTilt, 0f, -lean), Time.deltaTime * 8f);
            trail?.SetBoosting(boosting);
        }

        public void SetCarryingCore(bool carrying)
        {
            if (coreLight != null)
            {
                coreLight.enabled = carrying;
            }
        }

        public void PlayDamageFlash()
        {
            StartCoroutine(FlashRoutine(new Color(1f, 0.15f, 0.1f), 0.22f));
        }

        public void PlayRespawn()
        {
            ParticleSpawner.Burst(transform.position, new Color(0.15f, 0.85f, 1f), 26, 0.75f, 4f);
            StartCoroutine(FlashRoutine(new Color(0.2f, 0.85f, 1f), 0.35f));
        }

        private void BuildVisuals()
        {
            visualRoot = new GameObject("Bolt-9 Visuals").transform;
            visualRoot.SetParent(transform, false);

            CreatePrimitive("Body", PrimitiveType.Capsule, new Vector3(0f, 0.1f, 0f), new Vector3(0.85f, 1.15f, 0.85f), MaterialLibrary.Get("PlayerBody"));
            CreatePrimitive("Head", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.05f), new Vector3(0.82f, 0.52f, 0.7f), MaterialLibrary.Get("PlayerBody"));
            CreatePrimitive("Eye", PrimitiveType.Cube, new Vector3(0f, 0.98f, 0.43f), new Vector3(0.42f, 0.12f, 0.05f), MaterialLibrary.Get("PlayerEyeGlow"));
            CreatePrimitive("HoverBase", PrimitiveType.Cylinder, new Vector3(0f, -0.65f, 0f), new Vector3(0.95f, 0.18f, 0.95f), MaterialLibrary.Get("PlayerTrim"));
            CreatePrimitive("Backpack", PrimitiveType.Cube, new Vector3(0f, 0.12f, -0.55f), new Vector3(0.52f, 0.72f, 0.24f), MaterialLibrary.Get("PlayerTrim"));
            CreatePrimitive("Antenna", PrimitiveType.Cylinder, new Vector3(0.28f, 1.42f, 0f), new Vector3(0.05f, 0.5f, 0.05f), MaterialLibrary.Get("PlayerTrim"));

            var core = CreatePrimitive("CoreHolderGlow", PrimitiveType.Sphere, new Vector3(0f, 0.14f, -0.72f), new Vector3(0.38f, 0.38f, 0.38f), MaterialLibrary.Get("CoreGlow"));
            coreLight = core.AddComponent<Light>();
            coreLight.type = LightType.Point;
            coreLight.color = new Color(1f, 0.45f, 0.12f);
            coreLight.range = 4f;
            coreLight.intensity = 2f;
            coreLight.enabled = false;

            var trailObject = new GameObject("Boost Trail");
            trailObject.transform.SetParent(transform, false);
            trailObject.transform.localPosition = new Vector3(0f, -0.45f, -0.6f);
            trail = trailObject.AddComponent<TrailController>();
            renderers = GetComponentsInChildren<Renderer>();
        }

        private GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(visualRoot, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private IEnumerator FlashRoutine(Color color, float duration)
        {
            foreach (Renderer renderer in renderers)
            {
                renderer.material.color = color;
            }

            yield return new WaitForSeconds(duration);
            foreach (Renderer renderer in renderers)
            {
                if (renderer != null && renderer.sharedMaterial != null)
                {
                    renderer.material.color = renderer.sharedMaterial.color;
                }
            }
        }
    }
}
