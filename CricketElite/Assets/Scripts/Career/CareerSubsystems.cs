using UnityEngine;
using CricketElite.Data;

namespace CricketElite.Career
{
    public class TrainingSystem
    {
        public void ApplyTraining(PlayerStats player, TrainingFocus focus)
        {
            switch (focus)
            {
                case TrainingFocus.Batting: player.BattingSkill = Mathf.Min(100, player.BattingSkill + 2); break;
                case TrainingFocus.Bowling: player.BowlingSkill = Mathf.Min(100, player.BowlingSkill + 2); break;
                case TrainingFocus.Fielding: player.FieldingSkill = Mathf.Min(100, player.FieldingSkill + 2); break;
                case TrainingFocus.Fitness: player.Fitness = Mathf.Min(100, player.Fitness + 5); break;
                case TrainingFocus.Power: player.PowerSkill = Mathf.Min(100, player.PowerSkill + 2); break;
                case TrainingFocus.Timing: player.TimingSkill = Mathf.Min(100, player.TimingSkill + 2); break;
            }
        }
    }

    public class SponsorshipSystem
    {
        public void AddDeal(PlayerStats player, string brand, int value)
        {
            player.SponsorshipDeals++;
            player.SocialMediaFollowers += value / 10;
        }
    }

    public class InjurySystem
    {
        public void RollInjuryCheck(PlayerStats player)
        {
            if (player.Fitness < 30f && Random.value < 0.15f)
            {
                player.IsInjured = true;
                player.InjuryDaysRemaining = Random.Range(3, 14);
            }
        }

        public void RecoverDay(PlayerStats player)
        {
            if (!player.IsInjured) return;
            player.InjuryDaysRemaining--;
            if (player.InjuryDaysRemaining <= 0)
            {
                player.IsInjured = false;
                player.Fitness = 60f;
            }
        }
    }

    public class SocialMediaSystem
    {
        public void AddFollowers(PlayerStats player, int amount) =>
            player.SocialMediaFollowers += amount;
    }
}
