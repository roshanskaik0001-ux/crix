using System;
using UnityEngine;
using CricketElite.Core;
using CricketElite.Data;

namespace CricketElite.Economy
{
    /// <summary>Coins, gems, daily rewards, season pass, achievements, player cards.</summary>
    public class EconomyManager
    {
        public int Coins { get; private set; }
        public int Gems { get; private set; }
        public int SeasonXp { get; private set; }
        public int SeasonLevel { get; private set; }

        private readonly SaveDataManager _save;
        private readonly AchievementTracker _achievements;
        private readonly DailyRewardSystem _dailyRewards;
        private readonly PlayerCardCollection _cards;

        public event Action<CurrencyType, int> OnCurrencyChanged;

        public EconomyManager(SaveDataManager save)
        {
            _save = save;
            _achievements = new AchievementTracker();
            _dailyRewards = new DailyRewardSystem();
            _cards = new PlayerCardCollection();
            LoadEconomy();
        }

        private void LoadEconomy()
        {
            Coins = PlayerPrefs.GetInt("economy_coins", 1000);
            Gems = PlayerPrefs.GetInt("economy_gems", 50);
            SeasonXp = PlayerPrefs.GetInt("season_xp", 0);
            SeasonLevel = SeasonXp / 1000;
        }

        public void ProcessMatchRewards(MatchState state)
        {
            int coinReward = 100 + state.Runs;
            AddCurrency(CurrencyType.Coins, coinReward);
            AddSeasonXp(50);
            _achievements.CheckMatchAchievements(state);
            Save();
        }

        public DailyReward ClaimDailyReward()
        {
            var reward = _dailyRewards.Claim();
            AddCurrency(reward.Type, reward.Amount);
            Save();
            return reward;
        }

        public void AddCurrency(CurrencyType type, int amount)
        {
            switch (type)
            {
                case CurrencyType.Coins: Coins += amount; PlayerPrefs.SetInt("economy_coins", Coins); break;
                case CurrencyType.Gems: Gems += amount; PlayerPrefs.SetInt("economy_gems", Gems); break;
            }
            OnCurrencyChanged?.Invoke(type, amount);
        }

        public bool SpendCurrency(CurrencyType type, int amount)
        {
            if (type == CurrencyType.Coins && Coins >= amount) { Coins -= amount; Save(); return true; }
            if (type == CurrencyType.Gems && Gems >= amount) { Gems -= amount; Save(); return true; }
            return false;
        }

        private void AddSeasonXp(int xp)
        {
            SeasonXp += xp;
            SeasonLevel = SeasonXp / 1000;
            PlayerPrefs.SetInt("season_xp", SeasonXp);
        }

        private void Save()
        {
            PlayerPrefs.SetInt("economy_coins", Coins);
            PlayerPrefs.SetInt("economy_gems", Gems);
            PlayerPrefs.Save();
        }
    }

    public struct DailyReward { public CurrencyType Type; public int Amount; }

    public class DailyRewardSystem
    {
        private int _streak;

        public DailyReward Claim()
        {
            _streak++;
            return new DailyReward
            {
                Type = CurrencyType.Coins,
                Amount = 200 + _streak * 50
            };
        }
    }

    public class AchievementTracker
    {
        public void CheckMatchAchievements(MatchState state)
        {
            if (state.Runs >= 100) Debug.Log("[Achievement] Centurion unlocked!");
            if (state.Wickets == 0 && state.Runs >= 50) Debug.Log("[Achievement] Unbeaten fifty!");
        }
    }

    public class PlayerCardCollection
    {
        public void AddCard(string playerId, int rarity) =>
            Debug.Log($"[Cards] Added card: {playerId} (Rarity {rarity})");
    }
}
