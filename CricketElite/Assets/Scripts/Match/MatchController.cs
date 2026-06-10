using UnityEngine;
using CricketElite.Core;
using CricketElite.Batting;
using CricketElite.Bowling;
using CricketElite.Fielding;
using CricketElite.AI;
using CricketElite.Commentary;

namespace CricketElite.Match
{
    public class MatchSetup
    {
        public MatchFormat Format;
        public string StadiumId;
        public Data.PlayerStats[] TeamA;
        public Data.PlayerStats[] TeamB;
        public Difficulty Difficulty;
        public int OversLimit;
        public WeatherType Weather;
        public bool IsDayNight;
    }

    /// <summary>Central match state machine — overs, innings, scoring, wickets.</summary>
    public class MatchController : MonoBehaviour
    {
        private GameMode _mode;
        private MatchFormat _format;
        private InningsPhase _innings;
        private int _runs, _wickets, _balls, _target;
        private int _oversLimit;
        private int _currentOver;
        private int _ballsInOver;

        private BattingController _batting;
        private BowlingController _bowling;
        private FieldingController _fielding;
        private CricketAI _ai;
        private PitchSimulator _pitch;
        private Scorecard _scorecard;

        public void Initialize(MatchSetup setup, GameMode mode)
        {
            _mode = mode;
            _format = setup.Format;
            _innings = InningsPhase.FirstInnings;
            _oversLimit = setup.OversLimit;
            _pitch = new PitchSimulator();
            _pitch.Initialize(PitchCondition.Fresh);
            _scorecard = new Scorecard();
            _ai = new CricketAI(setup.Difficulty);

            ServiceLocator.Get<CommentaryEngine>().StartMatch(setup.TeamA[0].DisplayName, setup.TeamB[0].DisplayName);
            GameEvents.OnBallCompleted += HandleBallCompleted;
        }

        private void OnDestroy() => GameEvents.OnBallCompleted -= HandleBallCompleted;

        private void HandleBallCompleted(BallOutcome outcome)
        {
            if (outcome.IsWide || outcome.IsNoBall)
            {
                _runs += 1 + (outcome.IsNoBall ? outcome.Runs : 0);
            }
            else
            {
                _balls++;
                _ballsInOver++;
                _runs += outcome.Runs;

                if (outcome.IsWicket)
                {
                    _wickets++;
                    _scorecard.RecordWicket(outcome.WicketType);
                }

                if (_ballsInOver >= 6)
                {
                    _currentOver++;
                    _ballsInOver = 0;
                    _bowling?.OnOverCompleted();
                    _pitch.ApplyBallImpact(DeliveryLength.Good);

                    GameEvents.RaiseOverCompleted(new OverCompletedEvent
                    {
                        OverNumber = _currentOver,
                        RunsInOver = 0,
                        WicketsInOver = 0
                    });
                }
            }

            GameEvents.RaiseScoreUpdated(_runs, _wickets);
            CheckInningsComplete();
        }

        private void CheckInningsComplete()
        {
            bool allOut = _wickets >= 10;
            bool oversDone = _currentOver >= _oversLimit;
            bool targetReached = _innings == InningsPhase.SecondInnings && _runs >= _target;

            if (!allOut && !oversDone && !targetReached) return;

            if (_innings == InningsPhase.FirstInnings)
            {
                _target = _runs + 1;
                _innings = InningsPhase.SecondInnings;
                _runs = 0; _wickets = 0; _balls = 0; _currentOver = 0;
                GameEvents.RaiseInningsCompleted(new InningsCompletedEvent
                {
                    TotalRuns = _target - 1, TotalWickets = _wickets,
                    OversBowled = _currentOver, Phase = InningsPhase.FirstInnings
                });
            }
            else
            {
                GameEvents.RaiseInningsCompleted(new InningsCompletedEvent
                {
                    TotalRuns = _runs, TotalWickets = _wickets,
                    OversBowled = _currentOver + _ballsInOver / 6f, Phase = InningsPhase.SecondInnings
                });
            }
        }

        public MatchState GetState() => new()
        {
            Mode = _mode, Format = _format, Innings = _innings,
            Runs = _runs, Wickets = _wickets, Balls = _balls,
            Target = _target, IsMatchComplete = false
        };
    }
}
