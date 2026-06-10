using System.Collections.Generic;
using UnityEngine;

namespace CricketElite.Multiplayer
{
    public class AntiCheatValidator
    {
        private const float MaxRunsPerBall = 7f;
        private const float MinTimingMs = 20f;

        public bool ValidateMatch(int totalRuns, float avgTimingMs)
        {
            if (avgTimingMs < MinTimingMs)
            {
                Debug.LogWarning("[AntiCheat] Suspicious timing detected");
                return false;
            }
            return true;
        }

        public bool ValidateBallOutcome(int runs, float timingDeltaMs)
        {
            if (runs > MaxRunsPerBall) return false;
            if (timingDeltaMs < 0) return false;
            return true;
        }
    }

    public class MatchReplayRecorder
    {
        private readonly List<string> _events = new();

        public void RecordEvent(string evt) => _events.Add($"{Time.time:F2}:{evt}");

        public void SaveReplay()
        {
            string json = JsonUtility.ToJson(new ReplayData { Events = _events.ToArray() });
            PlayerPrefs.SetString("LastReplay", json);
        }
    }

    [System.Serializable]
    public class ReplayData { public string[] Events; }

    public class LeaderboardService
    {
        public void SubmitScore(int mmr)
        {
            // Firebase Realtime Database integration point
            Debug.Log($"[Leaderboard] Submitted MMR: {mmr}");
        }

        public void FetchGlobalLeaderboard(int count = 100)
        {
            Debug.Log($"[Leaderboard] Fetching top {count} players");
        }
    }

    public class ClanSystem
    {
        public string ClanId;
        public string ClanName;
        public int MemberCount;
        public int ClanMmr;

        public void CreateClan(string name) => ClanName = name;
        public void InvitePlayer(string playerId) => Debug.Log($"Invited {playerId}");
    }
}
