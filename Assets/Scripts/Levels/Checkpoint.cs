using UnityEngine;

namespace GravityCourier
{
    public class Checkpoint : MonoBehaviour
    {
        public string checkpointId;
        private bool activated;
        private Renderer padRenderer;

        private void Awake()
        {
            padRenderer = GetComponent<Renderer>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<PlayerMovement>();
            if (player == null)
            {
                return;
            }

            player.SetCheckpoint(transform.position + Vector3.up * 1.4f);
            LevelManager.Instance?.ActivateCheckpoint(this);
            if (!activated)
            {
                activated = true;
                if (padRenderer != null)
                {
                    padRenderer.sharedMaterial = MaterialLibrary.Get("GateGlow");
                }

                AudioManager.Play(AudioCue.Checkpoint, 0.75f);
                ParticleSpawner.Burst(transform.position + Vector3.up * 0.5f, new Color(0.05f, 0.9f, 0.7f), 18, 0.5f, 2.5f);
            }
        }
    }
}
