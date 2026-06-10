using UnityEngine;
using CricketElite.Core;

namespace CricketElite.Weather
{
    /// <summary>Sunny, cloudy, rain, day/night, dew, wind, pitch interaction.</summary>
    public class WeatherSystem
    {
        public WeatherType Current { get; private set; } = WeatherType.Sunny;
        public float WindSpeed { get; private set; }
        public float WindDirection { get; private set; }
        public float DewFactor { get; private set; }
        public bool IsDayNight { get; private set; }
        public float RainIntensity { get; private set; }

        public void SetWeather(WeatherType type, bool dayNight = true)
        {
            Current = type;
            IsDayNight = dayNight;
            WindSpeed = type switch
            {
                WeatherType.Cloudy => 8f,
                WeatherType.Overcast => 12f,
                WeatherType.Rain => 5f,
                _ => 3f
            };
            WindDirection = Random.Range(0f, 360f);
            DewFactor = dayNight && type != WeatherType.Rain ? 0.3f : 0f;
            RainIntensity = type == WeatherType.Rain ? 0.7f : 0f;

            GameEvents.RaiseWeatherChanged(type);
        }

        public float GetSwingMultiplier() => Current switch
        {
            WeatherType.Overcast => 1.8f,
            WeatherType.Cloudy => 1.3f,
            WeatherType.Sunny => 0.7f,
            _ => 1f
        };

        public bool ShouldInterruptMatch()
        {
            if (Current != WeatherType.Rain) return false;
            return RainIntensity > 0.85f;
        }

        public void UpdateDew(float matchHours)
        {
            if (IsDayNight && matchHours > 3f)
                DewFactor = Mathf.Min(0.6f, DewFactor + 0.05f);
        }

        public Vector3 GetWindForce() =>
            new Vector3(Mathf.Sin(WindDirection * Mathf.Deg2Rad), 0, Mathf.Cos(WindDirection * Mathf.Deg2Rad)) * WindSpeed * 0.01f;
    }
}
