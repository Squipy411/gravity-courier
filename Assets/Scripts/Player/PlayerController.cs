using UnityEngine;

namespace GravityCourier
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerVisuals visuals;

        public bool CarryingCore { get; private set; }

        private void Awake()
        {
            visuals = GetComponent<PlayerVisuals>();
        }

        private void Update()
        {
            if (InputManager.RestartCheckpointPressed && GameState.Phase == GamePhase.Playing)
            {
                LevelManager.Instance?.RestartFromCheckpoint(true);
            }
        }

        public void SetCarryingCore(bool carrying)
        {
            CarryingCore = carrying;
            visuals?.SetCarryingCore(carrying);
        }
    }
}
