using System.Collections.Generic;
using UnityEngine;
using CricketElite.Core;
using CricketElite.Fielding;

namespace CricketElite.AI
{
    public class FieldPlacementAI
    {
        private static readonly Dictionary<ShotType, Vector3[]> AggressiveFields = new()
        {
            { ShotType.Pull, new[] { new Vector3(-5,0,8), new Vector3(-8,0,12), new Vector3(-3,0,15) } },
            { ShotType.CoverDrive, new[] { new Vector3(8,0,10), new Vector3(12,0,8), new Vector3(6,0,15) } },
            { ShotType.Sweep, new[] { new Vector3(-10,0,5), new Vector3(-6,0,3), new Vector3(-12,0,8) } }
        };

        public void SuggestPlacement(BowlingType delivery, ShotType likelyShot, List<FielderAgent> fielders)
        {
            if (!AggressiveFields.TryGetValue(likelyShot, out var positions)) return;

            for (int i = 0; i < Mathf.Min(fielders.Count, positions.Length); i++)
                fielders[i].transform.position = positions[i];
        }

        public void SetPowerplayField(List<FielderAgent> fielders)
        {
            // Only 2 fielders outside 30-yard circle
            for (int i = 0; i < fielders.Count; i++)
            {
                float angle = i * (360f / fielders.Count) * Mathf.Deg2Rad;
                float radius = i < fielders.Count - 2 ? 20f : 35f;
                fielders[i].transform.position = new Vector3(
                    Mathf.Sin(angle) * radius, 0, Mathf.Cos(angle) * radius);
            }
        }
    }
}
