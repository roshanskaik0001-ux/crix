using System;
using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Data
{
    [Serializable]
    public class PlayerStats
    {
        public string PlayerId;
        public string DisplayName;
        public string Nationality;
        public CareerTier Tier;

        [Header("Batting")]
        [Range(1, 100)] public int BattingSkill = 50;
        [Range(1, 100)] public int TimingSkill = 50;
        [Range(1, 100)] public int PowerSkill = 50;
        [Range(1, 100)] public int FootworkSkill = 50;
        [Range(1, 100)] public int Aggression = 50;

        [Header("Bowling")]
        [Range(1, 100)] public int BowlingSkill = 50;
        [Range(1, 100)] public int PaceSkill = 50;
        [Range(1, 100)] public int SpinSkill = 50;
        [Range(1, 100)] public int AccuracySkill = 50;
        [Range(1, 100)] public int VariationSkill = 50;
        public BowlingType PrimaryBowlingType = BowlingType.Fast;

        [Header("Fielding")]
        [Range(1, 100)] public int FieldingSkill = 50;
        [Range(1, 100)] public int WicketKeepingSkill = 0;

        [Header("Physical")]
        [Range(0, 100)] public float Fitness = 100f;
        [Range(0, 100)] public float Stamina = 100f;
        public bool IsInjured;
        public int InjuryDaysRemaining;

        [Header("Career Meta")]
        public int SocialMediaFollowers;
        public int SponsorshipDeals;
        public bool IsCaptain;
        public int MatchesPlayed;
        public int RunsScored;
        public int WicketsTaken;

        public float GetBattingRating() => (BattingSkill + TimingSkill + PowerSkill + FootworkSkill) / 4f;
        public float GetBowlingRating() => (BowlingSkill + AccuracySkill + VariationSkill) / 3f;
    }
}
