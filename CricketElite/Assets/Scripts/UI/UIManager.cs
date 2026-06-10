using UnityEngine;
using CricketElite.Core;

namespace CricketElite.UI
{
    /// <summary>Central UI controller — screen transitions, HUD visibility, accessibility.</summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject matchHudPanel;
        [SerializeField] private GameObject careerPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject loadingPanel;

        public static UIManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            ServiceLocator.Register(this);
        }

        public void ShowMainMenu()
        {
            SetActive(mainMenuPanel, true);
            SetActive(matchHudPanel, false);
            SetActive(careerPanel, false);
        }

        public void ShowMatchHUD()
        {
            SetActive(mainMenuPanel, false);
            SetActive(matchHudPanel, true);
        }

        public void ShowCareer() => SetActive(careerPanel, true);
        public void ShowSettings() => SetActive(settingsPanel, true);
        public void ShowLoading(bool show) => SetActive(loadingPanel, show);

        private static void SetActive(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }

        public void ApplyAccessibilitySettings(Data.GameSettings settings)
        {
            // High contrast, larger text, color blind filters
            Debug.Log($"[UI] Accessibility — ColorBlind: {settings.ColorBlindMode}, HudLayout: {settings.HudLayout}");
        }
    }
}
