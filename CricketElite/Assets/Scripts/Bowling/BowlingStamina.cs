using CricketElite.Core;
using CricketElite.Data;

namespace CricketElite.Bowling
{
    public class BowlingStamina
    {
        private readonly GameConfig _config;
        public float CurrentStamina { get; private set; } = 100f;

        public BowlingStamina(GameConfig config) => _config = config;

        public void DrainForDelivery(BowlingType type)
        {
            float drain = type switch
            {
                BowlingType.Fast or BowlingType.Bouncer => 2.5f,
                BowlingType.SlowerBall => 1.5f,
                _ => 2f
            };
            CurrentStamina = System.Math.Max(0, CurrentStamina - drain);
        }

        public void DrainPerOver() =>
            CurrentStamina = System.Math.Max(0, CurrentStamina - _config.BowlingStaminaDrainPerOver);

        public void RecoverBetweenSpells(float amount) =>
            CurrentStamina = System.Math.Min(100f, CurrentStamina + amount);
    }
}
