using UnityEngine;

namespace GravityCourier
{
    public static class InputManager
    {
        public static Vector2 Move
        {
            get
            {
                return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            }
        }

        public static bool JumpPressed => Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump");
        public static bool BoostPressed => Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) || Input.GetButtonDown("Fire3");
        public static bool InteractPressed => Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return);
        public static bool PausePressed => Input.GetKeyDown(KeyCode.Escape);
        public static bool RestartCheckpointPressed => Input.GetKeyDown(KeyCode.R);
        public static bool MutePressed => Input.GetKeyDown(KeyCode.M);
        public static bool ObjectiveHeld => Input.GetKey(KeyCode.Tab);
        public static bool ResetCameraPressed => Input.GetKeyDown(KeyCode.C);

        public static float CameraYawInput
        {
            get
            {
                float keyboard = 0f;
                if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftArrow)) keyboard -= 1f;
                if (Input.GetKey(KeyCode.RightArrow)) keyboard += 1f;
                return Input.GetAxis("Mouse X") + keyboard * 2f;
            }
        }

        public static float CameraPitchInput
        {
            get
            {
                float keyboard = 0f;
                if (Input.GetKey(KeyCode.UpArrow)) keyboard += 1f;
                if (Input.GetKey(KeyCode.DownArrow)) keyboard -= 1f;
                return Input.GetAxis("Mouse Y") + keyboard * 0.8f;
            }
        }
    }
}
