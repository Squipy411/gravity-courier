using UnityEngine;

namespace GravityCourier
{
    public class PlayerHealth : MonoBehaviour
    {
        public float invulnerabilityDuration = 0.9f;

        private float invulnerabilityTimer;
        private PlayerMovement movement;
        private PlayerVisuals visuals;

        public bool IsInvulnerable => invulnerabilityTimer > 0f;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            visuals = GetComponent<PlayerVisuals>();
        }

        private void Update()
        {
            if (invulnerabilityTimer > 0f)
            {
                invulnerabilityTimer -= Time.deltaTime;
            }
        }

        public void Damage(Vector3 source, int amount = 1)
        {
            if (IsInvulnerable || GameState.Phase != GamePhase.Playing)
            {
                return;
            }

            invulnerabilityTimer = invulnerabilityDuration;
            Vector3 direction = (transform.position - source);
            direction.y = 0.35f;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = -transform.forward + Vector3.up * 0.35f;
            }

            movement.Knockback(direction.normalized * 10f);
            visuals?.PlayDamageFlash();
            CameraShake.Shake(0.35f);
            AudioManager.Play(AudioCue.Damage, 0.85f);
            LevelManager.Instance?.RegisterDamage(amount);
        }
    }
}
