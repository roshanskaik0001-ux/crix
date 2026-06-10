using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;
using CricketElite.Input;

namespace CricketElite.Batting
{
    /// <summary>
    /// 360° timing-based batting with footwork, shot selection, power meter, and edge detection.
    /// Attach to batsman prefab; driven by BattingInputController gestures.
    /// </summary>
    public class BattingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform batPivot;
        [SerializeField] private Rigidbody ballRigidbody;
        [SerializeField] private BattingInputController input;
        [SerializeField] private ShotPowerMeter powerMeter;

        [Header("Physics")]
        [SerializeField] private float batMass = 1.2f;
        [SerializeField] private float sweetSpotRadius = 0.04f;
        [SerializeField] private AnimationCurve powerCurve;

        private PlayerStats _batsman;
        private GameConfig _config;
        private ShotSelector _shotSelector;
        private BatBallCollision _collision;
        private bool _canPlayShot;
        private float _timingDeltaMs;
        private FootPosition _footPosition;

        public bool IsShotActive { get; private set; }
        public ShotType SelectedShot { get; private set; }
        public float LastShotPower { get; private set; }

        public void Initialize(PlayerStats batsman, GameConfig config)
        {
            _batsman = batsman;
            _config = config;
            _shotSelector = new ShotSelector();
            _collision = new BatBallCollision(config);
            input.OnShotInput += HandleShotInput;
        }

        private void OnDestroy() => input.OnShotInput -= HandleShotInput;

        public void PrepareForDelivery()
        {
            _canPlayShot = true;
            IsShotActive = false;
            powerMeter.Reset();
        }

        private void HandleShotInput(ShotInputData data)
        {
            if (!_canPlayShot) return;

            _footPosition = data.FootPosition;
            SelectedShot = _shotSelector.SelectShot(data.ShotDirection, data.FootPosition, data.ShotTypeHint);
            _timingDeltaMs = data.TimingDeltaMs;

            float timingQuality = EvaluateTiming(_timingDeltaMs);
            float power = powerMeter.CurrentPower * timingQuality;
            if (timingQuality > 0.9f) power *= _config.PerfectTimingBonus;

            power *= 1f + (_batsman.PowerSkill - 50) * 0.005f;
            LastShotPower = Mathf.Clamp01(power);

            ExecuteShot(SelectedShot, LastShotPower, data.ShotDirection);
        }

        private float EvaluateTiming(float deltaMs)
        {
            float window = _config.BattingTimingWindowMs;
            float skillBonus = (_batsman.TimingSkill - 50) * 0.8f;
            float effectiveWindow = window + skillBonus;

            float absDelta = Mathf.Abs(deltaMs);
            if (absDelta > effectiveWindow) return 0.1f;
            return 1f - (absDelta / effectiveWindow) * 0.85f;
        }

        private void ExecuteShot(ShotType shot, float power, Vector2 direction)
        {
            IsShotActive = true;
            _canPlayShot = false;

            var result = _collision.ResolveCollision(
                ballRigidbody, batPivot, shot, power, _footPosition, _batsman, direction);

            if (result.WasEdge)
                GameEvents.RaiseCommentary("Edged and...");

            GameEvents.RaiseShotPlayed(shot, power);
            ApplyBallVelocity(result.ExitVelocity, result.Spin);
        }

        private void ApplyBallVelocity(Vector3 velocity, Vector3 spin)
        {
            ballRigidbody.isKinematic = false;
            ballRigidbody.linearVelocity = velocity;
            ballRigidbody.angularVelocity = spin;
        }

        public void PlayLeave()
        {
            SelectedShot = ShotType.Leave;
            _canPlayShot = false;
            GameEvents.RaiseShotPlayed(ShotType.Leave, 0f);
        }
    }
}
