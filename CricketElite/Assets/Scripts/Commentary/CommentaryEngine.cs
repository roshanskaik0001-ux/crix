using System.Collections.Generic;
using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Commentary
{
    /// <summary>Dynamic ball-by-ball commentary with situation awareness.</summary>
    public class CommentaryEngine
    {
        private readonly Queue<string> _recentLines = new();
        private string _teamA, _teamB;
        private int _lastMilestone;

        private static readonly string[] WelcomeLines =
        {
            "Welcome to this magnificent contest!",
            "A beautiful day for cricket — let's get started!",
            "The crowd is buzzing with anticipation!"
        };

        private static readonly Dictionary<ShotType, string[]> ShotLines = new()
        {
            { ShotType.CoverDrive, new[] { "Exquisite cover drive!", "Textbook cover drive through the gap!" } },
            { ShotType.Pull, new[] { "Pulled away with authority!", "Massive pull shot!" } },
            { ShotType.Helicopter, new[] { "Helicopter shot! The crowd goes wild!", "Dhoni-esque helicopter!" } },
            { ShotType.StraightDrive, new[] { "Straight as an arrow down the ground!", "Piercing straight drive!" } }
        };

        public void StartMatch(string teamA, string teamB)
        {
            _teamA = teamA;
            _teamB = teamB;
            Announce(WelcomeLines[Random.Range(0, WelcomeLines.Length)]);
            Announce($"{teamA} versus {teamB} — this promises to be a thriller!");
        }

        public void OnBallPlayed(BallOutcome outcome)
        {
            if (outcome.IsSix)
            {
                Announce("SIX! That's sailed into the stands!");
                ScaleCrowdExcitement(1f);
            }
            else if (outcome.IsBoundary)
            {
                Announce("FOUR! Races away to the boundary!");
                ScaleCrowdExcitement(0.7f);
            }
            else if (outcome.WasEdge)
            {
                Announce("Edged... and taken! What a catch!");
            }
            else if (ShotLines.TryGetValue(outcome.ShotPlayed, out var lines))
            {
                Announce(lines[Random.Range(0, lines.Length)]);
            }
            else if (outcome.Runs == 0)
            {
                Announce("Dot ball — excellent bowling!");
            }
            else
            {
                Announce($"{outcome.Runs} run{(outcome.Runs > 1 ? "s" : "")}.");
            }

            CheckMilestones(outcome);
        }

        private void CheckMilestones(BallOutcome outcome)
        {
            // Milestone announcements handled via score tracking in MatchController
        }

        public void AnnounceMilestone(int runs, string batsman)
        {
            if (runs == 50 && _lastMilestone < 50)
            {
                Announce($"FIFTY for {batsman}! A well-crafted half-century!");
                _lastMilestone = 50;
            }
            else if (runs == 100 && _lastMilestone < 100)
            {
                Announce($"CENTURY! {batsman} raises the bat — what an innings!");
                _lastMilestone = 100;
            }
        }

        private void Announce(string line)
        {
            _recentLines.Enqueue(line);
            if (_recentLines.Count > 10) _recentLines.Dequeue();
            GameEvents.RaiseCommentary(line);
        }

        private void ScaleCrowdExcitement(float level) =>
            Debug.Log($"[Crowd] Excitement: {level:P0}");
    }
}
