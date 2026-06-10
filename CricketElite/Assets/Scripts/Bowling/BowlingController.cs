using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;
using CricketElite.Weather;

namespace CricketElite.Bowling
{
    /// <summary>
    /// Advanced bowling: pace, swing, spin, seam, variations, stamina, pitch influence.
    /// </summary>
    public class BowlingController : MonoBehaviour
    {
        [SerializeField] private Transform releasePoint;
        [SerializeField] private Rigidbody ballPrefab;
        [SerializeField] private Transform targetMarker;

        private PlayerStats _bowler;
        private GameConfig _config;
        private BowlingStamina _stamina;
        private DeliveryGenerator _deliveryGen;
        private PitchSimulator _pitch;
        private WeatherSystem _weather;

        public BowlingType CurrentDelivery { get; private set; }
        public float BowlerStamina => _stamina?.CurrentStamina ?? 100f;

        public void Initialize(PlayerStats bowler, GameConfig config, PitchSimulator pitch)
        {
            _bowler = bowler;
            _config = config;
            _pitch = pitch;
            _stamina = new BowlingStamina(config);
            _deliveryGen = new DeliveryGenerator();
            ServiceLocator.TryGet(out _weather);
        }

        public Rigidbody Bowl(BowlingInput input)
        {
            CurrentDelivery = input.DeliveryType;
            var delivery = _deliveryGen.Generate(input, _bowler, _pitch, _weather, _stamina.CurrentStamina);

            _stamina.DrainForDelivery(input.DeliveryType);
            _pitch.ApplyBallImpact(delivery.Length);

            var ball = Instantiate(ballPrefab, releasePoint.position, releasePoint.rotation);
            ball.linearVelocity = delivery.Velocity;
            ball.angularVelocity = delivery.Spin;

            GameEvents.RaiseDeliveryBowled(CurrentDelivery);
            return ball;
        }

        public void OnOverCompleted() => _stamina.DrainPerOver();
    }
}
