using System.Collections.Generic;
using CricketElite.Core;

namespace CricketElite.Match
{
    public class Scorecard
    {
        public int TotalRuns { get; private set; }
        public int TotalWickets { get; private set; }
        public float OversBowled { get; private set; }
        public List<WicketRecord> Wickets = new();
        public Dictionary<string, BatsmanInnings> Batting = new();
        public Dictionary<string, BowlerFigures> Bowling = new();

        public void RecordBall(int runs, string batsman, string bowler)
        {
            TotalRuns += runs;
            EnsureBatsman(batsman).Runs += runs;
            EnsureBatsman(batsman).Balls++;
            EnsureBowler(bowler).RunsConceded += runs;
        }

        public void RecordWicket(WicketType type)
        {
            TotalWickets++;
            Wickets.Add(new WicketRecord { Type = type, Score = TotalRuns });
        }

        private BatsmanInnings EnsureBatsman(string name)
        {
            if (!Batting.ContainsKey(name)) Batting[name] = new BatsmanInnings { Name = name };
            return Batting[name];
        }

        private BowlerFigures EnsureBowler(string name)
        {
            if (!Bowling.ContainsKey(name)) Bowling[name] = new BowlerFigures { Name = name };
            return Bowling[name];
        }
    }

    public class BatsmanInnings
    {
        public string Name;
        public int Runs, Balls, Fours, Sixes;
        public bool IsOut;
        public WicketType Dismissal;
    }

    public class BowlerFigures
    {
        public string Name;
        public float Overs;
        public int RunsConceded, Wickets, Maidens;
    }

    public class WicketRecord
    {
        public WicketType Type;
        public int Score;
        public string Batsman, Bowler, Fielder;
    }
}
