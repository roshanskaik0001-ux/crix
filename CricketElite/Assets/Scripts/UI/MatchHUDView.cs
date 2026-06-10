using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CricketElite.Core;

namespace CricketElite.UI
{
    /// <summary>MVC View — esports-style match HUD with customizable layout.</summary>
    public class MatchHUDView : MonoBehaviour
    {
        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI oversText;
        [SerializeField] private TextMeshProUGUI targetText;
        [SerializeField] private TextMeshProUGUI runRateText;

        [Header("Commentary")]
        [SerializeField] private TextMeshProUGUI commentaryText;
        [SerializeField] private float commentaryFadeTime = 5f;

        [Header("Power Meter")]
        [SerializeField] private Image powerMeterFill;
        [SerializeField] private Image powerMeterOptimalZone;

        [Header("Animations")]
        [SerializeField] private Animator scoreAnimator;
        [SerializeField] private CanvasGroup hudCanvas;

        private float _commentaryTimer;

        private void OnEnable()
        {
            GameEvents.OnScoreUpdated += UpdateScore;
            GameEvents.OnCommentaryLine += ShowCommentary;
            GameEvents.OnShotPlayed += OnShotPlayed;
        }

        private void OnDisable()
        {
            GameEvents.OnScoreUpdated -= UpdateScore;
            GameEvents.OnCommentaryLine -= ShowCommentary;
            GameEvents.OnShotPlayed -= OnShotPlayed;
        }

        private void UpdateScore(int runs, int wickets)
        {
            scoreText.text = $"{runs}/{wickets}";
            scoreAnimator?.SetTrigger("ScoreUpdate");
        }

        private void ShowCommentary(string line)
        {
            commentaryText.text = line;
            _commentaryTimer = commentaryFadeTime;
            hudCanvas.alpha = 1f;
        }

        private void OnShotPlayed(ShotType shot, float power)
        {
            if (powerMeterFill != null)
                powerMeterFill.fillAmount = power;
        }

        private void Update()
        {
            if (_commentaryTimer > 0)
            {
                _commentaryTimer -= Time.deltaTime;
                if (_commentaryTimer <= 0)
                    commentaryText.text = "";
            }
        }

        public void SetTarget(int target) =>
            targetText.text = target > 0 ? $"Target: {target}" : "";

        public void SetOvers(int overs, int balls) =>
            oversText.text = $"{overs}.{balls}";
    }
}
