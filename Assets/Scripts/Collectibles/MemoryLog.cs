using UnityEngine;

namespace GravityCourier
{
    public class MemoryLog : MonoBehaviour
    {
        public string memoryId;
        public string text;
        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || other.GetComponentInParent<PlayerMovement>() == null)
            {
                return;
            }

            collected = true;
            LevelManager.Instance?.CollectMemoryLog(memoryId, text);
            AudioManager.Play(AudioCue.MemoryLog, 0.75f);
            ParticleSpawner.Burst(transform.position, new Color(0.85f, 0.55f, 1f), 24, 0.7f, 3.2f);
            gameObject.SetActive(false);
        }
    }
}
