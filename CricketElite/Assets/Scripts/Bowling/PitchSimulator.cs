using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Bowling
{
    /// <summary>Dynamic pitch wear, bounce, seam, and spin influence over the match.</summary>
    public class PitchSimulator
    {
        public PitchCondition Condition { get; private set; } = PitchCondition.Fresh;
        public float Wear { get; private set; }
        public float Moisture { get; private set; } = 0.3f;
        public float Cracks { get; private set; }

        private readonly float _wearRate;

        public PitchSimulator(float wearRate = 0.02f) => _wearRate = wearRate;

        public void Initialize(PitchCondition condition, float dewFactor = 0f)
        {
            Condition = condition;
            Moisture = condition switch
            {
                PitchCondition.Green => 0.6f,
                PitchCondition.Dusty => 0.15f,
                _ => 0.3f
            };
            Moisture += dewFactor;
        }

        public void ApplyBallImpact(DeliveryLength length)
        {
            Wear += _wearRate;
            if (length == DeliveryLength.Yorker) Wear += _wearRate * 0.5f;

            if (Wear > 0.7f) Condition = PitchCondition.Cracked;
            else if (Wear > 0.4f) Condition = PitchCondition.Dry;
            Cracks = Mathf.Clamp01(Wear);
        }

        public float GetLengthModifier() => Condition switch
        {
            PitchCondition.Green => -0.5f,
            PitchCondition.Dusty => 0.8f,
            PitchCondition.Cracked => 0.3f,
            _ => 0f
        };

        public float GetSeamMovement() => Condition switch
        {
            PitchCondition.Green => 1.5f,
            PitchCondition.Cracked => 0.4f,
            _ => 1f
        };

        public float GetSpinMultiplier() => Condition switch
        {
            PitchCondition.Dusty => 1.6f,
            PitchCondition.Dry => 1.3f,
            PitchCondition.Green => 0.6f,
            _ => 1f
        };

        public void ApplyDew(float amount) => Moisture = Mathf.Clamp01(Moisture + amount);
        public void DryOut(float delta) => Moisture = Mathf.Clamp01(Moisture - delta);
    }
}
