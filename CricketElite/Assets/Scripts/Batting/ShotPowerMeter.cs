using UnityEngine;

namespace CricketElite.Batting
{
    /// <summary>Timing-based power meter — hold to charge, release at peak for maximum power.</summary>
    public class ShotPowerMeter : MonoBehaviour
    {
        [SerializeField] private float chargeSpeed = 1.8f;
        [SerializeField] private float decaySpeed = 2.5f;
        [SerializeField] private float optimalZoneMin = 0.75f;
        [SerializeField] private float optimalZoneMax = 0.92f;

        public float CurrentPower { get; private set; }
        public bool IsCharging { get; private set; }
        public bool InOptimalZone => CurrentPower >= optimalZoneMin && CurrentPower <= optimalZoneMax;

        private bool _oscillating;

        public void Reset()
        {
            CurrentPower = 0f;
            IsCharging = false;
            _oscillating = false;
        }

        public void StartCharge()
        {
            IsCharging = true;
            _oscillating = true;
            CurrentPower = 0f;
        }

        public float ReleaseCharge()
        {
            IsCharging = false;
            _oscillating = false;

            if (InOptimalZone) return CurrentPower * 1.15f;
            if (CurrentPower > optimalZoneMax) return CurrentPower * 0.7f; // over-hit
            return CurrentPower;
        }

        private void Update()
        {
            if (!_oscillating) return;

            CurrentPower += chargeSpeed * Time.deltaTime;
            if (CurrentPower >= 1f)
            {
                CurrentPower = 1f;
                chargeSpeed = -Mathf.Abs(chargeSpeed);
            }
            else if (CurrentPower <= 0f)
            {
                CurrentPower = 0f;
                chargeSpeed = Mathf.Abs(chargeSpeed);
            }
        }
    }
}
