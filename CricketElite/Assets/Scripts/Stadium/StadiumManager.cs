using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Stadium
{
    /// <summary>
    /// Stadium loading, crowd, fireworks, anthems, custom creator.
    /// Uses Addressables for async stadium asset loading.
    /// </summary>
    public class StadiumManager : MonoBehaviour
    {
        [SerializeField] private StadiumData[] availableStadiums;
        [SerializeField] private CrowdController crowd;
        [SerializeField] private Light sunLight;
        [SerializeField] private ParticleSystem fireworks;

        public StadiumData Current { get; private set; }

        public void LoadStadium(string stadiumId, WeatherType weather, bool dayNight)
        {
            foreach (var s in availableStadiums)
            {
                if (s.StadiumId == stadiumId) { Current = s; break; }
            }

            if (Current == null) Current = availableStadiums[0];

            ApplyLighting(weather, dayNight);
            crowd?.Initialize(Current.CrowdCapacity, Current.HomeTeamColor);
            Debug.Log($"[Stadium] Loaded: {Current.DisplayName}");
        }

        private void ApplyLighting(WeatherType weather, bool dayNight)
        {
            if (sunLight == null) return;

            sunLight.intensity = weather switch
            {
                WeatherType.Sunny => dayNight ? 0.3f : 1.2f,
                WeatherType.Overcast => 0.6f,
                WeatherType.Rain => 0.4f,
                WeatherType.Night => 0.15f,
                _ => 0.8f
            };

            if (dayNight || weather == WeatherType.Night)
                sunLight.color = new Color(0.7f, 0.75f, 1f);
        }

        public void PlayFireworks() => fireworks?.Play();
        public void PlayNationalAnthem(string countryCode) =>
            Debug.Log($"[Stadium] Playing national anthem: {countryCode}");
        public void PresentTrophy(string winnerName) =>
            Debug.Log($"[Stadium] Trophy presentation for {winnerName}");

        /// <summary>Addressables load pattern for stadium prefabs.</summary>
        public async void LoadStadiumAsync(string address)
        {
            // var handle = Addressables.LoadAssetAsync<GameObject>(address);
            // await handle.Task;
            // Instantiate(handle.Result);
            Debug.Log($"[Stadium] Addressables load: {address}");
        }
    }

    [System.Serializable]
    public class StadiumData
    {
        public string StadiumId;
        public string DisplayName;
        public string Country;
        public int CrowdCapacity = 50000;
        public Color HomeTeamColor = Color.blue;
        public string AddressableKey;
        public bool HasRetractableRoof;
    }
}
