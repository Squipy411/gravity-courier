using UnityEngine;

namespace GravityCourier
{
    public class PlayerCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 followOffset = new Vector3(0f, 3.1f, -7.2f);
        public float followSharpness = 10f;
        public float yawSpeed = 120f;
        public float pitchSpeed = 70f;
        public float minPitch = -12f;
        public float maxPitch = 42f;

        private float yaw;
        private float pitch = 18f;
        private Camera cam;
        private float baseFov;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null)
            {
                cam = gameObject.AddComponent<Camera>();
            }

            if (GetComponent<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }

            baseFov = cam.fieldOfView;
            if (GetComponent<CameraShake>() == null)
            {
                gameObject.AddComponent<CameraShake>();
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            SaveManager.Load();
            float sensitivity = SaveManager.Data.cameraSensitivity;

            yaw += InputManager.CameraYawInput * yawSpeed * sensitivity * Time.deltaTime;
            pitch = Mathf.Clamp(pitch - InputManager.CameraPitchInput * pitchSpeed * sensitivity * Time.deltaTime, minPitch, maxPitch);
            if (InputManager.ResetCameraPressed)
            {
                yaw = target.eulerAngles.y;
                pitch = 18f;
            }

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desired = target.position + rotation * followOffset;
            Vector3 shake = CameraShake.Instance != null ? CameraShake.Instance.Offset : Vector3.zero;
            transform.position = Vector3.Lerp(transform.position, desired + shake, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation((target.position + Vector3.up * 1.2f) - transform.position), Time.deltaTime * 12f);

            var movement = target.GetComponent<PlayerMovement>();
            float targetFov = movement != null && movement.IsBoosting ? baseFov + 8f : baseFov;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 7f);
        }
    }
}
