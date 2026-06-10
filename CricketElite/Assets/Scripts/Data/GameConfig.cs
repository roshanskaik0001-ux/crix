using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "CricketElite/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Performance")]
        public int TargetFrameRate = 60;
        public bool EnableMotionBlur = true;
        public bool EnableDepthOfField = true;
        public int MaxCrowdAgents = 5000;

        [Header("Gameplay")]
        public float BattingTimingWindowMs = 120f;
        public float PerfectTimingBonus = 1.35f;
        public float EdgeProbabilityBase = 0.08f;
        public float BowlingStaminaDrainPerOver = 12f;
        public float PitchWearPerOver = 0.02f;

        [Header("AI")]
        public Difficulty DefaultDifficulty = Difficulty.International;
        public float AILearningRate = 0.05f;

        [Header("Multiplayer")]
        public int RankedMmrBase = 1000;
        public float AntiCheatTolerance = 0.15f;

        [Header("Economy")]
        public int DailyRewardCoins = 500;
        public int MatchWinCoins = 200;
        public int SeasonPassXpPerMatch = 50;
    }
}
