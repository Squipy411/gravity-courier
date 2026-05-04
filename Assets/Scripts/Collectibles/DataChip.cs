using UnityEngine;

namespace GravityCourier
{
    public class DataChip : MonoBehaviour
    {
        public string chipId;
        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || other.GetComponentInParent<PlayerMovement>() == null)
            {
                return;
            }

            collected = true;
            LevelManager.Instance?.CollectDataChip(chipId);
            AudioManager.Play(AudioCue.DataChip, 0.75f);
            ParticleSpawner.Burst(transform.position, new Color(1f, 0.9f, 0.2f), 18, 0.45f, 3f);
            gameObject.SetActive(false);
        }
    }
}
