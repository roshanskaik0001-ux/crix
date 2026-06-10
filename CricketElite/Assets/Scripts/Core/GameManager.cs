using UnityEngine;
using CricketElite.Match;
using CricketElite.Data;
using CricketElite.Economy;
using CricketElite.Weather;
using CricketElite.Commentary;

namespace CricketElite.Core
{
    /// <summary>Top-level game orchestrator. Singleton entry point for all subsystems.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private GameConfig config;
        [SerializeField] private bool useHDRP;

        public GameConfig Config => config;
        public GameMode CurrentMode { get; private set; }
        public MatchController ActiveMatch { get; private set; }
        public bool IsOnlineMatch { get; private set; }

        private SaveDataManager _saveManager;
        private EconomyManager _economy;
        private WeatherSystem _weather;
        private CommentaryEngine _commentary;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeServices();
        }

        private void InitializeServices()
        {
            _saveManager = new SaveDataManager();
            _economy = new EconomyManager(_saveManager);
            _weather = new WeatherSystem();
            _commentary = new CommentaryEngine();

            ServiceLocator.Register(_saveManager);
            ServiceLocator.Register(_economy);
            ServiceLocator.Register(_weather);
            ServiceLocator.Register(_commentary);

            Application.targetFrameRate = config != null ? config.TargetFrameRate : 60;
            QualitySettings.vSyncCount = 0;

            if (useHDRP)
                Debug.Log("[GameManager] HDRP pipeline active — ensure URP/HDRP asset is assigned in Graphics Settings.");
        }

        public void StartMatch(GameMode mode, MatchSetup setup)
        {
            CurrentMode = mode;
            IsOnlineMatch = mode == GameMode.OnlineMultiplayer;

            if (ActiveMatch != null) Destroy(ActiveMatch.gameObject);

            var matchGo = new GameObject("MatchController");
            matchGo.transform.SetParent(transform);
            ActiveMatch = matchGo.AddComponent<MatchController>();
            ActiveMatch.Initialize(setup, mode);

            GameEvents.RaiseGameModeSelected(mode);
            GameEvents.RaiseMatchStateChanged(ActiveMatch.GetState());
        }

        public void EndMatch()
        {
            if (ActiveMatch == null) return;
            _economy.ProcessMatchRewards(ActiveMatch.GetState());
            Destroy(ActiveMatch.gameObject);
            ActiveMatch = null;
        }

        public void PauseGame() => Time.timeScale = 0f;
        public void ResumeGame() => Time.timeScale = 1f;

        private void OnDestroy()
        {
            if (Instance == this) ServiceLocator.Clear();
        }
    }
}
