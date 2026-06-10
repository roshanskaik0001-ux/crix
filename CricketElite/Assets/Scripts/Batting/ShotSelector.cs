using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Batting
{
    /// <summary>Maps 360° input direction + footwork to cricket shot types.</summary>
    public class ShotSelector
    {
        public ShotType SelectShot(Vector2 direction, FootPosition foot, ShotType hint = ShotType.Defensive)
        {
            if (hint != ShotType.Defensive && hint != ShotType.Leave)
                return hint;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (angle < 0) angle += 360f;
            float magnitude = direction.magnitude;

            if (magnitude < 0.25f) return ShotType.Defensive;

            // Back foot shots
            if (foot == FootPosition.BackFoot)
            {
                if (angle >= 300 || angle < 30) return ShotType.Pull;
                if (angle >= 30 && angle < 80) return ShotType.Hook;
                if (angle >= 80 && angle < 140) return ShotType.Cut;
                if (angle >= 140 && angle < 200) return ShotType.UpperCut;
                return ShotType.Cut;
            }

            // Front foot shots
            if (angle >= 330 || angle < 30) return magnitude > 0.7f ? ShotType.StraightDrive : ShotType.Defensive;
            if (angle >= 30 && angle < 70) return ShotType.CoverDrive;
            if (angle >= 70 && angle < 110) return ShotType.CoverDrive;
            if (angle >= 110 && angle < 150) return ShotType.Sweep;
            if (angle >= 150 && angle < 200) return ShotType.PaddleSweep;
            if (angle >= 200 && angle < 260) return magnitude > 0.75f ? ShotType.Helicopter : ShotType.Sweep;
            if (angle >= 260 && angle < 300) return ShotType.ReverseSweep;
            if (angle >= 300 && angle < 330) return ShotType.Pull;

            return ShotType.LoftedDrive;
        }

        public float GetAggressionFactor(ShotType shot) => shot switch
        {
            ShotType.Defensive or ShotType.Leave or ShotType.Glance => 0.1f,
            ShotType.CoverDrive or ShotType.StraightDrive or ShotType.Cut => 0.4f,
            ShotType.Pull or ShotType.Hook or ShotType.Sweep => 0.6f,
            ShotType.Helicopter or ShotType.Slog or ShotType.LoftedDrive => 0.95f,
            ShotType.UpperCut or ShotType.ReverseSweep => 0.75f,
            _ => 0.5f
        };
    }
}
