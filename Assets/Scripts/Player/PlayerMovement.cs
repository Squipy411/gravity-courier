using UnityEngine;

namespace GravityCourier
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        public float moveSpeed = 9f;
        public float acceleration = 58f;
        public float deceleration = 70f;
        public float airControl = 0.58f;
        public float jumpHeight = 2.9f;
        public float gravity = -30f;
        public float maxFallSpeed = -46f;
        public float boostSpeed = 18f;
        public float boostDuration = 0.18f;
        public float boostCooldown = 1.05f;

        private CharacterController controller;
        private PlayerVisuals visuals;
        private Vector3 horizontalVelocity;
        private Vector3 verticalVelocity;
        private Vector3 externalVelocity;
        private Vector3 checkpoint;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private float boostTimer;
        private float boostCooldownTimer;
        private float gravityScale = 1f;
        private float gravityScaleTimer;
        private int jumpsUsed;
        private bool wasGrounded;
        private bool airBoostAvailable = true;
        private MovingPlatform platform;
        private Vector3 lastPlatformPosition;

        public bool IsGrounded { get; private set; }
        public bool IsBoosting => boostTimer > 0f;
        public float BoostCooldown01 => Mathf.Clamp01(boostCooldownTimer / boostCooldown);

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            visuals = GetComponent<PlayerVisuals>();
            checkpoint = transform.position;
        }

        private void Update()
        {
            if (GameState.Phase != GamePhase.Playing)
            {
                return;
            }

            SaveManager.Load();
            bool doubleJumpUnlocked = SaveManager.Data.doubleJumpUnlocked;
            bool rechargeUnlocked = SaveManager.Data.rechargeRingsUnlocked;
            bool strongBoost = SaveManager.Data.strongBoostUnlocked;

            Vector3 platformDelta = UpdatePlatformDelta();
            IsGrounded = controller.isGrounded;
            if (IsGrounded)
            {
                coyoteTimer = 0.12f;
                jumpsUsed = 0;
                airBoostAvailable = true;
                if (!wasGrounded && verticalVelocity.y < -8f)
                {
                    AudioManager.Play(AudioCue.Landing, 0.55f);
                    ParticleSpawner.Burst(transform.position + Vector3.down * 0.8f, new Color(0.75f, 0.82f, 0.9f), 10, 0.35f, 1.2f);
                }
            }
            else
            {
                coyoteTimer -= Time.deltaTime;
            }

            if (InputManager.JumpPressed)
            {
                jumpBufferTimer = 0.12f;
            }
            else
            {
                jumpBufferTimer -= Time.deltaTime;
            }

            Vector2 rawInput = Vector2.ClampMagnitude(InputManager.Move, 1f);
            Vector3 wish = GetCameraRelative(rawInput);
            float control = IsGrounded ? 1f : airControl;
            float targetSpeed = moveSpeed * (strongBoost ? 1.06f : 1f);
            Vector3 targetVelocity = wish * targetSpeed;
            float rate = targetVelocity.sqrMagnitude > 0.01f ? acceleration : deceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * control * Time.deltaTime);

            if (jumpBufferTimer > 0f)
            {
                bool canGroundJump = coyoteTimer > 0f;
                bool canDoubleJump = doubleJumpUnlocked && jumpsUsed < 1 && !IsGrounded;
                if (canGroundJump || canDoubleJump)
                {
                    verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                    jumpBufferTimer = 0f;
                    coyoteTimer = 0f;
                    jumpsUsed++;
                    AudioManager.Play(canDoubleJump ? AudioCue.DoubleJump : AudioCue.Jump, 0.75f);
                    ParticleSpawner.Burst(transform.position, canDoubleJump ? new Color(0.2f, 0.8f, 1f) : new Color(0.9f, 0.95f, 1f), 14, 0.4f, 2f);
                }
            }

            if (InputManager.BoostPressed && boostCooldownTimer <= 0f)
            {
                bool canBoost = IsGrounded || airBoostAvailable;
                if (canBoost)
                {
                    Vector3 boostDirection = wish.sqrMagnitude > 0.01f ? wish : transform.forward;
                    float power = boostSpeed * (strongBoost ? 1.18f : 1f);
                    horizontalVelocity = boostDirection.normalized * power;
                    boostTimer = boostDuration;
                    boostCooldownTimer = boostCooldown;
                    if (!IsGrounded && !rechargeUnlocked)
                    {
                        airBoostAvailable = false;
                    }
                    else if (!IsGrounded)
                    {
                        airBoostAvailable = false;
                    }

                    AudioManager.Play(AudioCue.Boost, 0.8f);
                    CameraShake.Shake(0.18f);
                }
            }

            if (boostCooldownTimer > 0f)
            {
                boostCooldownTimer -= Time.deltaTime;
            }

            if (boostTimer > 0f)
            {
                boostTimer -= Time.deltaTime;
            }

            if (gravityScaleTimer > 0f)
            {
                gravityScaleTimer -= Time.deltaTime;
            }
            else
            {
                gravityScale = Mathf.MoveTowards(gravityScale, 1f, Time.deltaTime * 3f);
            }

            if (IsGrounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -2f;
            }
            else
            {
                verticalVelocity.y = Mathf.Max(maxFallSpeed, verticalVelocity.y + gravity * gravityScale * Time.deltaTime);
            }

            externalVelocity = Vector3.MoveTowards(externalVelocity, Vector3.zero, 18f * Time.deltaTime);
            Vector3 motion = horizontalVelocity + verticalVelocity + externalVelocity;
            controller.Move((motion * Time.deltaTime) + platformDelta);

            if (horizontalVelocity.sqrMagnitude > 0.3f)
            {
                transform.forward = Vector3.Slerp(transform.forward, horizontalVelocity.normalized, Time.deltaTime * 12f);
            }

            visuals?.SetMotion(horizontalVelocity, verticalVelocity.y, IsBoosting);
            wasGrounded = IsGrounded;
        }

        public void SetCheckpoint(Vector3 position)
        {
            checkpoint = position;
        }

        public void Respawn()
        {
            controller.enabled = false;
            transform.position = checkpoint;
            controller.enabled = true;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = Vector3.zero;
            externalVelocity = Vector3.zero;
            boostCooldownTimer = 0f;
            airBoostAvailable = true;
            visuals?.PlayRespawn();
        }

        public void AddImpulse(Vector3 impulse, bool resetVertical)
        {
            if (resetVertical)
            {
                verticalVelocity.y = 0f;
            }

            externalVelocity += impulse;
        }

        public void RechargeBoost()
        {
            boostCooldownTimer = 0f;
            airBoostAvailable = true;
            ParticleSpawner.Burst(transform.position, new Color(0.15f, 0.8f, 1f), 18, 0.45f, 2.5f);
        }

        public void ModifyGravity(float scale, float duration)
        {
            gravityScale = Mathf.Clamp(scale, 0.25f, 1.8f);
            gravityScaleTimer = duration;
        }

        public void ApplyWind(Vector3 force)
        {
            externalVelocity += force * Time.deltaTime;
        }

        public void Knockback(Vector3 force)
        {
            horizontalVelocity *= 0.2f;
            externalVelocity += force;
        }

        private Vector3 UpdatePlatformDelta()
        {
            if (platform == null)
            {
                return Vector3.zero;
            }

            Vector3 current = platform.transform.position;
            Vector3 delta = current - lastPlatformPosition;
            lastPlatformPosition = current;
            return delta;
        }

        private Vector3 GetCameraRelative(Vector2 input)
        {
            if (input.sqrMagnitude <= 0.001f)
            {
                return Vector3.zero;
            }

            Transform cam = Camera.main != null ? Camera.main.transform : null;
            Vector3 forward = cam != null ? cam.forward : Vector3.forward;
            Vector3 right = cam != null ? cam.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            return (forward * input.y + right * input.x).normalized;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            var newPlatform = hit.collider.GetComponentInParent<MovingPlatform>();
            if (newPlatform != platform)
            {
                platform = newPlatform;
                if (platform != null)
                {
                    lastPlatformPosition = platform.transform.position;
                }
            }
        }
    }
}
