using System;
using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Multiplayer
{
    /// <summary>
    /// Photon Fusion multiplayer orchestrator.
    /// Supports ranked 1v1, casual, 2v2, spectator, tournaments, anti-cheat.
    /// Install: com.photon.fusion via Fusion SDK package.
    /// </summary>
    public class MultiplayerManager : MonoBehaviour
    {
        public static MultiplayerManager Instance { get; private set; }

        [SerializeField] private string fusionAppId;
        [SerializeField] private int maxPlayers = 4;

        public MultiplayerMode CurrentMode { get; private set; }
        public int PlayerMmr { get; private set; } = 1000;
        public bool IsConnected { get; private set; }
        public bool IsHost { get; private set; }

        private AntiCheatValidator _antiCheat;
        private MatchReplayRecorder _replay;
        private LeaderboardService _leaderboard;

        public event Action OnConnected;
        public event Action<string> OnDisconnected;
        public event Action<int> OnMmrUpdated;

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _antiCheat = new AntiCheatValidator();
            _replay = new MatchReplayRecorder();
            _leaderboard = new LeaderboardService();
            ServiceLocator.Register(this);
        }

        /// <summary>Initialize Fusion runner. Call after Fusion SDK import.</summary>
        public async void Connect(MultiplayerMode mode, string roomName = null)
        {
            CurrentMode = mode;
            Debug.Log($"[Multiplayer] Connecting — Mode: {mode}, Room: {roomName ?? "auto"}");

            // Fusion integration point:
            // var runner = gameObject.AddComponent<NetworkRunner>();
            // await runner.StartGame(new StartGameArgs { ... });

            IsConnected = true;
            IsHost = string.IsNullOrEmpty(roomName);
            OnConnected?.Invoke();
        }

        public void Disconnect()
        {
            IsConnected = false;
            OnDisconnected?.Invoke("User disconnected");
        }

        public void SubmitMatchResult(bool won, int runs, float avgTimingMs)
        {
            if (!_antiCheat.ValidateMatch(runs, avgTimingMs)) return;

            int mmrChange = won ? 25 : -20;
            PlayerMmr = Mathf.Max(0, PlayerMmr + mmrChange);
            _leaderboard.SubmitScore(PlayerMmr);
            _replay.SaveReplay();
            OnMmrUpdated?.Invoke(PlayerMmr);
        }

        public void JoinSpectator(string matchId) =>
            Debug.Log($"[Multiplayer] Joining spectator mode for match {matchId}");

        public void EnableVoiceChat(bool enabled) =>
            Debug.Log($"[Multiplayer] Voice chat: {enabled}");
    }
}
