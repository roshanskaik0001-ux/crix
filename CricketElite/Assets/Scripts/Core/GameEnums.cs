namespace CricketElite.Core
{
    public enum GameMode
    {
        QuickMatch,
        T20League,
        ODIWorldCup,
        TestChampionship,
        Career,
        OnlineMultiplayer,
        PracticeNets,
        Challenge,
        SuperOver,
        TournamentCreator,
        FranchiseAuction
    }

    public enum MatchFormat { T20, ODI, Test, SuperOver }

    public enum InningsPhase { FirstInnings, SecondInnings, SuperOver }

    public enum FootPosition { FrontFoot, BackFoot, Neutral }

    public enum ShotType
    {
        Defensive, CoverDrive, StraightDrive, Pull, Hook, Sweep,
        ReverseSweep, PaddleSweep, Helicopter, UpperCut, LoftedDrive,
        Cut, Glance, Slog, Leave
    }

    public enum BowlingType
    {
        Fast, Swing, ReverseSwing, Seam, LegSpin, OffSpin,
        Googly, Doosra, CarromBall, Yorker, Bouncer, SlowerBall
    }

    public enum DeliveryLine { OffStump, Middle, LegStump, WideOff, WideLeg }

    public enum DeliveryLength { Yorker, Full, Good, Short, Bouncer }

    public enum FieldingAction { None, Catch, Dive, RelayThrow, DirectHit, Stumping, BoundarySave }

    public enum WeatherType { Sunny, Cloudy, Overcast, Rain, Night }

    public enum PitchCondition { Fresh, Dry, Cracked, Dusty, Green }

    public enum Difficulty { Rookie, Club, State, International, Legend }

    public enum MultiplayerMode { Ranked1v1, Casual1v1, Team2v2, Spectator, Tournament }

    public enum CurrencyType { Coins, Gems, SeasonTokens }

    public enum CareerTier { Local, District, State, Domestic, International }

    public enum WicketType { Bowled, Caught, LBW, RunOut, Stumped, HitWicket, Obstructing }
}
