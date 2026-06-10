using System.Collections.Generic;
using UnityEngine;
using CricketElite.AI;
using CricketElite.Core;
using CricketElite.Data;

namespace CricketElite.Fielding
{
    /// <summary>
    /// Real-time fielding: movement, diving catches, relay throws, run-outs, stumpings.
    /// </summary>
    public class FieldingController : MonoBehaviour
    {
        [SerializeField] private List<FielderAgent> fielders = new();
        [SerializeField] private Transform wicketKeeper;
        [SerializeField] private Transform stumps;

        private FieldPlacementAI _placement;
        private BallTracker _tracker;

        public void Initialize(PlayerStats[] team, FieldPlacementAI placement)
        {
            _placement = placement;
            _tracker = new BallTracker();
            foreach (var f in fielders) f.Initialize();
        }

        public void OnBallHit(Vector3 ballVelocity, Vector3 landingEstimate)
        {
            var nearest = FindNearestFielder(landingEstimate);
            if (nearest == null) return;

            nearest.PursueBall(landingEstimate, ballVelocity.magnitude);

            float catchChance = ComputeCatchChance(nearest, ballVelocity);
            if (catchChance > 0.85f)
                AttemptCatch(nearest);
        }

        private FielderAgent FindNearestFielder(Vector3 target)
        {
            FielderAgent best = null;
            float bestDist = float.MaxValue;
            foreach (var f in fielders)
            {
                float d = Vector3.Distance(f.transform.position, target);
                if (d < bestDist) { bestDist = d; best = f; }
            }
            return best;
        }

        private float ComputeCatchChance(FielderAgent fielder, Vector3 velocity)
        {
            float speed = velocity.magnitude;
            float skill = fielder.Stats.FieldingSkill / 100f;
            float difficulty = Mathf.Clamp01(speed / 45f);
            return skill * (1f - difficulty * 0.5f);
        }

        private void AttemptCatch(FielderAgent fielder)
        {
            bool isDive = fielder.DistanceToBall > 3f;
            var action = isDive ? FieldingAction.Dive : FieldingAction.Catch;
            GameEvents.RaiseFieldingAction(action);

            if (Random.value < fielder.Stats.FieldingSkill / 120f)
                GameEvents.RaiseWicket(WicketType.Caught, fielder.Stats.DisplayName);
        }

        public bool AttemptRunOut(Vector3 ballPos, Vector3 batsmanPos, bool directHit)
        {
            var action = directHit ? FieldingAction.DirectHit : FieldingAction.RelayThrow;
            GameEvents.RaiseFieldingAction(action);

            float chance = directHit ? 0.6f : 0.35f;
            return Random.value < chance;
        }

        public bool AttemptStumping(Vector3 ballPos, bool batsmanOutOfCrease)
        {
            if (!batsmanOutOfCrease) return false;
            GameEvents.RaiseFieldingAction(FieldingAction.Stumping);
            return Random.value < 0.75f;
        }

        public void UpdateFieldPlacement(BowlingType delivery, ShotType likelyShot) =>
            _placement?.SuggestPlacement(delivery, likelyShot, fielders);
    }
}
