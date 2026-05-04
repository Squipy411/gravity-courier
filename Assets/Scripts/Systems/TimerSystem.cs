using UnityEngine;

namespace GravityCourier
{
    public class TimerSystem
    {
        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }

        public void Start(float duration)
        {
            TimeRemaining = Mathf.Max(0f, duration);
            IsRunning = true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public bool Tick(float deltaTime)
        {
            if (!IsRunning)
            {
                return false;
            }

            TimeRemaining = Mathf.Max(0f, TimeRemaining - deltaTime);
            if (TimeRemaining <= 0f)
            {
                IsRunning = false;
                return true;
            }

            return false;
        }
    }
}
