using System;
using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;

namespace CricketElite.Career
{
    /// <summary>
    /// Career mode: create player, domestic progression, national selection,
    /// sponsorships, training, injuries, captaincy.
    /// </summary>
    public class CareerManager
    {
        public PlayerStats Player { get; private set; }
        public CareerTier CurrentTier { get; private set; } = CareerTier.Local;
        public int Season { get; private set; } = 1;

        private readonly SaveDataManager _save;
        private readonly TrainingSystem _training;
        private readonly SponsorshipSystem _sponsorship;
        private readonly InjurySystem _injuries;
        private readonly SocialMediaSystem _social;

        public event Action<CareerTier> OnTierPromoted;
        public event Action<string> OnNationalSelection;

        public CareerManager(SaveDataManager save)
        {
            _save = save;
            _training = new TrainingSystem();
            _sponsorship = new SponsorshipSystem();
            _injuries = new InjurySystem();
            _social = new SocialMediaSystem();
        }

        public PlayerStats CreatePlayer(string name, string nationality)
        {
            Player = new PlayerStats
            {
                PlayerId = Guid.NewGuid().ToString(),
                DisplayName = name,
                Nationality = nationality,
                Tier = CareerTier.Local,
                BattingSkill = 35,
                BowlingSkill = 30,
                FieldingSkill = 40,
                Fitness = 100f,
                SocialMediaFollowers = 100
            };
            _save.SaveCareerPlayer(Player);
            return Player;
        }

        public void CompleteMatch(bool won, int runs, int wickets)
        {
            Player.MatchesPlayed++;
            Player.RunsScored += runs;
            Player.WicketsTaken += wickets;

            if (won) _social.AddFollowers(Player, 50 + runs);
            else _social.AddFollowers(Player, 10);

            CheckPromotion();
            _injuries.RollInjuryCheck(Player);
            _save.SaveCareerPlayer(Player);
        }

        public void Train(TrainingFocus focus)
        {
            if (Player.IsInjured) return;
            _training.ApplyTraining(Player, focus);
            Player.Fitness -= 5f;
            _save.SaveCareerPlayer(Player);
        }

        private void CheckPromotion()
        {
            var next = CurrentTier switch
            {
                CareerTier.Local when Player.MatchesPlayed >= 10 && Player.RunsScored >= 200 => CareerTier.District,
                CareerTier.District when Player.MatchesPlayed >= 30 && Player.GetBattingRating() >= 55 => CareerTier.State,
                CareerTier.State when Player.MatchesPlayed >= 60 && Player.GetBattingRating() >= 70 => CareerTier.Domestic,
                CareerTier.Domestic when Player.MatchesPlayed >= 100 && Player.GetBattingRating() >= 82 => CareerTier.International,
                _ => CurrentTier
            };

            if (next != CurrentTier)
            {
                CurrentTier = next;
                Player.Tier = next;
                OnTierPromoted?.Invoke(next);
                if (next == CareerTier.International)
                    OnNationalSelection?.Invoke(Player.Nationality);
            }
        }

        public void AcceptSponsorship(string brand, int value)
        {
            Player.SponsorshipDeals++;
            _sponsorship.AddDeal(Player, brand, value);
        }

        public void SetCaptaincy(bool isCaptain) => Player.IsCaptain = isCaptain;
    }

    public enum TrainingFocus { Batting, Bowling, Fielding, Fitness, Power, Timing }
}
