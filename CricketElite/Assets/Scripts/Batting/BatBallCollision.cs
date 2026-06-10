using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;

namespace CricketElite.Batting
{
    public struct CollisionResult
    {
        public Vector3 ExitVelocity;
        public Vector3 Spin;
        public bool WasEdge;
        public bool IsMiddle;
        public float ContactQuality;
    }

    /// <summary>Realistic bat-ball collision with sweet spot, edges, and shot-type modifiers.</summary>
    public class BatBallCollision
    {
        private readonly GameConfig _config;

        public BatBallCollision(GameConfig config) => _config = config;

        public CollisionResult ResolveCollision(
            Rigidbody ball, Transform bat, ShotType shot, float power,
            FootPosition foot, PlayerStats batsman, Vector2 direction)
        {
            Vector3 contactPoint = ball.position - bat.position;
            float contactDist = contactPoint.magnitude;
            bool isMiddle = contactDist < 0.04f;
            bool wasEdge = !isMiddle && Random.value < _config.EdgeProbabilityBase * (1f - batsman.TimingSkill * 0.008f);

            float baseSpeed = GetShotBaseSpeed(shot) * power;
            baseSpeed *= 1f + (batsman.BattingSkill - 50) * 0.006f;

            if (wasEdge) baseSpeed *= 0.35f;

            Vector3 shotDir = ComputeShotDirection(shot, direction, foot);
            Vector3 velocity = shotDir * baseSpeed;

            Vector3 spin = ComputeSpin(shot, power);

            return new CollisionResult
            {
                ExitVelocity = velocity,
                Spin = spin,
                WasEdge = wasEdge,
                IsMiddle = isMiddle,
                ContactQuality = isMiddle ? 1f : 0.4f
            };
        }

        private static float GetShotBaseSpeed(ShotType shot) => shot switch
        {
            ShotType.Defensive => 8f,
            ShotType.Glance => 12f,
            ShotType.CoverDrive or ShotType.StraightDrive => 28f,
            ShotType.Cut or ShotType.UpperCut => 22f,
            ShotType.Pull or ShotType.Hook => 32f,
            ShotType.Sweep or ShotType.PaddleSweep or ShotType.ReverseSweep => 18f,
            ShotType.LoftedDrive => 35f,
            ShotType.Helicopter or ShotType.Slog => 42f,
            _ => 20f
        };

        private static Vector3 ComputeShotDirection(ShotType shot, Vector2 inputDir, FootPosition foot)
        {
            float elevation = shot switch
            {
                ShotType.LoftedDrive or ShotType.Helicopter or ShotType.Slog => 35f,
                ShotType.Pull or ShotType.Hook => 25f,
                ShotType.UpperCut => 55f,
                ShotType.Defensive => 5f,
                _ => 12f
            };

            Vector3 horizontal = new Vector3(inputDir.x, 0f, inputDir.y).normalized;
            if (horizontal.sqrMagnitude < 0.01f) horizontal = Vector3.forward;

            float elevRad = elevation * Mathf.Deg2Rad;
            return (horizontal * Mathf.Cos(elevRad) + Vector3.up * Mathf.Sin(elevRad)).normalized;
        }

        private static Vector3 ComputeSpin(ShotType shot, float power)
        {
            float spinMag = shot switch
            {
                ShotType.LoftedDrive or ShotType.Helicopter => 80f,
                ShotType.Sweep => 40f,
                _ => 20f
            };
            return Vector3.up * spinMag * power;
        }
    }
}
