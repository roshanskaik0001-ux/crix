using UnityEngine;
using CricketElite.Core;

namespace CricketElite.UI
{
    /// <summary>Main menu with all game mode selection.</summary>
    public class MainMenuView : MonoBehaviour
    {
        public void OnQuickMatch() => StartMode(GameMode.QuickMatch);
        public void OnT20League() => StartMode(GameMode.T20League);
        public void OnODIWorldCup() => StartMode(GameMode.ODIWorldCup);
        public void OnTestChampionship() => StartMode(GameMode.TestChampionship);
        public void OnCareerMode() => StartMode(GameMode.Career);
        public void OnOnlineMultiplayer() => StartMode(GameMode.OnlineMultiplayer);
        public void OnPracticeNets() => StartMode(GameMode.PracticeNets);
        public void OnChallengeMode() => StartMode(GameMode.Challenge);
        public void OnSuperOver() => StartMode(GameMode.SuperOver);
        public void OnTournamentCreator() => StartMode(GameMode.TournamentCreator);
        public void OnFranchiseAuction() => StartMode(GameMode.FranchiseAuction);

        private void StartMode(GameMode mode)
        {
            var setup = ModeSetupFactory.Create(mode);
            GameManager.Instance.StartMatch(mode, setup);
        }
    }

    public static class ModeSetupFactory
    {
        public static Match.MatchSetup Create(GameMode mode) => mode switch
        {
            GameMode.QuickMatch => new() { Format = MatchFormat.T20, OversLimit = 20 },
            GameMode.T20League => new() { Format = MatchFormat.T20, OversLimit = 20 },
            GameMode.ODIWorldCup => new() { Format = MatchFormat.ODI, OversLimit = 50 },
            GameMode.TestChampionship => new() { Format = MatchFormat.Test, OversLimit = 90 },
            GameMode.SuperOver => new() { Format = MatchFormat.SuperOver, OversLimit = 1 },
            _ => new() { Format = MatchFormat.T20, OversLimit = 20 }
        };
    }
}
