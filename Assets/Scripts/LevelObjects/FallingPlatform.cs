using System.Collections;
using UnityEngine;

namespace GravityCourier
{
    public class FallingPlatform : MonoBehaviour
    {
        public float warningDelay = 0.45f;
        public float respawnDelay = 3.5f;

        private Vector3 startPosition;
        private Vector3 startScale;
        private Collider platformCollider;
        private Renderer platformRenderer;
        private bool falling;

        private void Awake()
        {
            startPosition = transform.position;
            startScale = transform.localScale;
            platformCollider = GetComponent<Collider>();
            platformRenderer = GetComponent<Renderer>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!falling && collision.collider.GetComponentInParent<PlayerMovement>() != null)
            {
                StartCoroutine(FallRoutine());
            }
        }

        public void TriggerFall()
        {
            if (!falling)
            {
                StartCoroutine(FallRoutine());
            }
        }

        private IEnumerator FallRoutine()
        {
            falling = true;
            float timer = 0f;
            while (timer < warningDelay)
            {
                timer += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, startScale * 0.9f, timer / warningDelay);
                yield return null;
            }

            if (platformCollider != null) platformCollider.enabled = false;
            if (platformRenderer != null) platformRenderer.enabled = false;
            ParticleSpawner.Burst(transform.position, new Color(1f, 0.45f, 0.1f), 14, 0.45f, 2.5f);
            yield return new WaitForSeconds(respawnDelay);
            transform.position = startPosition;
            transform.localScale = startScale;
            if (platformCollider != null) platformCollider.enabled = true;
            if (platformRenderer != null) platformRenderer.enabled = true;
            falling = false;
        }
    }
}
