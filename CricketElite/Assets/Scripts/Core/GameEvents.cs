using System;
using CricketElite.Batting;
using CricketElite.Bowling;
using CricketElite.Fielding;

namespace CricketElite.Core
{
    /// <summary>Central event bus for decoupled MVC communication.</summary>
    public static class GameEvents
    {
        public static event Action<BallOutcome> OnBallCompleted;
        public static event Action<WicketType, string> OnWicket;
        public static event Action<int, int> OnScoreUpdated;
        public static event Action<OverCompletedEvent> OnOverCompleted;
        public static event Action<InningsCompletedEvent> OnInningsCompleted;
        public static event Action<MatchState> OnMatchStateChanged;
        public static event Action<ShotType, float> OnShotPlayed;
        public static event Action<BowlingType> OnDeliveryBowled;
        public static event Action<FieldingAction> OnFieldingAction;
        public static event Action<string> OnCommentaryLine;
        public static event Action<WeatherType> OnWeatherChanged;
        public static event Action<GameMode> OnGameModeSelected;

        public static void RaiseBallCompleted(BallOutcome outcome) => OnBallCompleted?.Invoke(outcome);
        public static void RaiseWicket(WicketType type, string playerName) => OnWicket?.Invoke(type, playerName);
        public static void RaiseScoreUpdated(int runs, int wickets) => OnScoreUpdated?.Invoke(runs, wickets);
        public static void RaiseOverCompleted(OverCompletedEvent e) => OnOverCompleted?.Invoke(e);
        public static void RaiseInningsCompleted(InningsCompletedEvent e) => OnInningsCompleted?.Invoke(e);
        public static void RaiseMatchStateChanged(MatchState state) => OnMatchStateChanged?.Invoke(state);
        public static void RaiseShotPlayed(ShotType shot, float power) => OnShotPlayed?.Invoke(shot, power);
        public static void RaiseDeliveryBowled(BowlingType type) => OnDeliveryBowled?.Invoke(type);
        public static void RaiseFieldingAction(FieldingAction action) => OnFieldingAction?.Invoke(action);
        public static void RaiseCommentary(string line) => OnCommentaryLine?.Invoke(line);
        public static void RaiseWeatherChanged(WeatherType weather) => OnWeatherChanged?.Invoke(weather);
        public static void RaiseGameModeSelected(GameMode mode) => OnGameModeSelected?.Invoke(mode);
    }

    public struct BallOutcome
    {
        public int Runs;
        public bool IsWicket;
        public WicketType WicketType;
        public bool IsBoundary;
        public bool IsSix;
        public bool IsWide;
        public bool IsNoBall;
        public bool IsBye;
        public bool IsLegBye;
        public ShotType ShotPlayed;
        public float ShotPower;
        public bool WasEdge;
    }

    public struct OverCompletedEvent
    {
        public int OverNumber;
        public int RunsInOver;
        public int WicketsInOver;
    }

    public struct InningsCompletedEvent
    {
        public int TotalRuns;
        public int TotalWickets;
        public float OversBowled;
        public InningsPhase Phase;
    }

    public struct MatchState
    {
        public GameMode Mode;
        public MatchFormat Format;
        public InningsPhase Innings;
        public int Runs;
        public int Wickets;
        public int Balls;
        public int Target;
        public bool IsMatchComplete;
    }
}
