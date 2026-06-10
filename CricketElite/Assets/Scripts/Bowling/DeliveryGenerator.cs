using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;
using CricketElite.Weather;

namespace CricketElite.Bowling
{
    public struct BowlingInput
    {
        public BowlingType DeliveryType;
        public DeliveryLine Line;
        public DeliveryLength Length;
        public float AimOffsetX;
        public float SpeedMultiplier;
    }

    public struct DeliveryData
    {
        public Vector3 Velocity;
        public Vector3 Spin;
        public DeliveryLine Line;
        public DeliveryLength Length;
        public float SwingAmount;
        public float SeamMovement;
    }

    public class DeliveryGenerator
    {
        public DeliveryData Generate(
            BowlingInput input, PlayerStats bowler, PitchSimulator pitch,
            WeatherSystem weather, float stamina)
        {
            float baseSpeed = GetBaseSpeed(input.DeliveryType, bowler);
            baseSpeed *= input.SpeedMultiplier;
            baseSpeed *= 0.7f + stamina * 0.003f;

            Vector3 direction = ComputeTrajectory(input, pitch);
            float swing = ComputeSwing(input.DeliveryType, weather, pitch);
            float seam = ComputeSeam(input.DeliveryType, pitch);

            direction.x += swing + seam + input.AimOffsetX;

            if (input.DeliveryType == BowlingType.SlowerBall)
                baseSpeed *= 0.72f;
            else if (input.DeliveryType == BowlingType.Bouncer)
                direction.y += 0.15f;

            Vector3 spin = ComputeSpin(input.DeliveryType, bowler);

            return new DeliveryData
            {
                Velocity = direction.normalized * baseSpeed,
                Spin = spin,
                Line = input.Line,
                Length = input.Length,
                SwingAmount = swing,
                SeamMovement = seam
            };
        }

        private static float GetBaseSpeed(BowlingType type, PlayerStats bowler)
        {
            float pace = bowler.PaceSkill * 0.35f + 18f;
            return type switch
            {
                BowlingType.Fast or BowlingType.Bouncer or BowlingType.Yorker => pace + 8f,
                BowlingType.Swing or BowlingType.ReverseSwing or BowlingType.Seam => pace + 4f,
                BowlingType.SlowerBall => pace - 5f,
                BowlingType.LegSpin or BowlingType.OffSpin or BowlingType.Googly
                    or BowlingType.Doosra or BowlingType.CarromBall => 22f + bowler.SpinSkill * 0.15f,
                _ => pace
            };
        }

        private static Vector3 ComputeTrajectory(BowlingInput input, PitchSimulator pitch)
        {
            float lengthZ = input.Length switch
            {
                DeliveryLength.Yorker => 2f,
                DeliveryLength.Full => 4f,
                DeliveryLength.Good => 6f,
                DeliveryLength.Short => 8.5f,
                DeliveryLength.Bouncer => 10f,
                _ => 6f
            };

            float lineX = input.Line switch
            {
                DeliveryLine.OffStump => -0.15f,
                DeliveryLine.Middle => 0f,
                DeliveryLine.LegStump => 0.15f,
                DeliveryLine.WideOff => -0.35f,
                DeliveryLine.WideLeg => 0.35f,
                _ => 0f
            };

            lengthZ += pitch.GetLengthModifier();
            return new Vector3(lineX, 1.8f, lengthZ);
        }

        private static float ComputeSwing(BowlingType type, WeatherSystem weather, PitchSimulator pitch)
        {
            if (type != BowlingType.Swing && type != BowlingType.ReverseSwing) return 0f;
            float swing = 0.08f;
            if (weather != null) swing *= weather.GetSwingMultiplier();
            if (type == BowlingType.ReverseSwing) swing *= 1.4f;
            return swing;
        }

        private static float ComputeSeam(BowlingType type, PitchSimulator pitch)
        {
            if (type != BowlingType.Seam && type != BowlingType.Fast) return 0f;
            return pitch.GetSeamMovement() * 0.05f;
        }

        private static Vector3 ComputeSpin(BowlingType type, PlayerStats bowler)
        {
            float skill = bowler.SpinSkill * 0.5f;
            return type switch
            {
                BowlingType.LegSpin => new Vector3(0, skill, -skill * 0.8f),
                BowlingType.OffSpin => new Vector3(0, -skill, skill * 0.8f),
                BowlingType.Googly => new Vector3(0, skill * 1.2f, skill),
                BowlingType.Doosra => new Vector3(0, -skill * 1.2f, -skill),
                BowlingType.CarromBall => new Vector3(skill * 0.3f, 0, skill),
                _ => Vector3.zero
            };
        }
    }
}
