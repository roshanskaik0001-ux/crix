using UnityEngine;
using CricketElite.Core;
using CricketElite.Batting;
using CricketElite.Bowling;
using CricketElite.Fielding;

namespace CricketElite.AI
{
    /// <summary>
    /// Adaptive AI with learning behavior, field placement, bowling changes, batting aggression.
    /// </summary>
    public class CricketAI
    {
        private readonly Difficulty _difficulty;
        private readonly AILearningModel _learning;
        private float _aggression = 0.5f;

        public CricketAI(Difficulty difficulty)
        {
            _difficulty = difficulty;
            _learning = new AILearningModel(GetDifficultyMultiplier());
        }

        private float GetDifficultyMultiplier() => _difficulty switch
        {
            Difficulty.Rookie => 0.3f,
            Difficulty.Club => 0.5f,
            Difficulty.State => 0.7f,
            Difficulty.International => 0.85f,
            Difficulty.Legend => 1f,
            _ => 0.7f
        };

        public BowlingInput SelectDelivery(MatchState state, PlayerStats bowler, PitchSimulator pitch)
        {
            var situation = AnalyzeSituation(state);
            var type = ChooseBowlingType(situation, bowler);
            var length = ChooseLength(situation, type);
            var line = ChooseLine(situation, type);

            _learning.RecordBowlingChoice(type, situation);

            return new BowlingInput
            {
                DeliveryType = type,
                Length = length,
                Line = line,
                SpeedMultiplier = 0.9f + _learning.SkillFactor * 0.15f
            };
        }

        public ShotType PredictBatsmanShot(Vector2 inputDirection, MatchState state)
        {
            return new ShotSelector().SelectShot(inputDirection, FootPosition.FrontFoot);
        }

        public void UpdateAggression(MatchState state)
        {
            if (state.Innings == InningsPhase.SecondInnings)
            {
                int required = state.Target - state.Runs;
                int ballsLeft = (20 * 6) - state.Balls;
                float rpo = ballsLeft > 0 ? (required / (ballsLeft / 6f)) : 99f;
                _aggression = Mathf.Clamp01(rpo / 12f);
            }
        }

        private MatchSituation AnalyzeSituation(MatchState state) => new()
        {
            RunsNeeded = state.Target - state.Runs,
            WicketsInHand = 10 - state.Wickets,
            BallsRemaining = (20 * 6) - state.Balls,
            IsDeathOvers = state.Balls > 15 * 6,
            IsPowerplay = state.Balls < 6 * 6
        };

        private BowlingType ChooseBowlingType(MatchSituation sit, PlayerStats bowler)
        {
            if (sit.IsDeathOvers) return Random.value > 0.5f ? BowlingType.Yorker : BowlingType.SlowerBall;
            if (bowler.SpinSkill > bowler.PaceSkill) return BowlingType.LegSpin;
            return Random.value > 0.3f ? BowlingType.Fast : BowlingType.Swing;
        }

        private DeliveryLength ChooseLength(MatchSituation sit, BowlingType type)
        {
            if (type == BowlingType.Bouncer) return DeliveryLength.Bouncer;
            if (type == BowlingType.Yorker) return DeliveryLength.Yorker;
            if (sit.IsDeathOvers) return DeliveryLength.Yorker;
            return DeliveryLength.Good;
        }

        private DeliveryLine ChooseLine(MatchSituation sit, BowlingType type) =>
            Random.value > 0.5f ? DeliveryLine.OffStump : DeliveryLine.Middle;
    }

    public struct MatchSituation
    {
        public int RunsNeeded, WicketsInHand, BallsRemaining;
        public bool IsDeathOvers, IsPowerplay;
    }
}
