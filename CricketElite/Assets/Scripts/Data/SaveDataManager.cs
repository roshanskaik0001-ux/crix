using UnityEngine;
using CricketElite.Data;
using CricketElite.Career;

namespace CricketElite.Data
{
    /// <summary>Local + cloud save via Firebase. PlayerPrefs fallback for offline.</summary>
    public class SaveDataManager
    {
        private const string CareerKey = "career_player";
        private const string SettingsKey = "game_settings";

        public void SaveCareerPlayer(PlayerStats player)
        {
            string json = JsonUtility.ToJson(player);
            PlayerPrefs.SetString(CareerKey, json);
            PlayerPrefs.Save();
            UploadToCloud("career", json);
        }

        public PlayerStats LoadCareerPlayer()
        {
            if (!PlayerPrefs.HasKey(CareerKey)) return null;
            return JsonUtility.FromJson<PlayerStats>(PlayerPrefs.GetString(CareerKey));
        }

        public void SaveSettings(GameSettings settings)
        {
            PlayerPrefs.SetString(SettingsKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
        }

        public GameSettings LoadSettings()
        {
            if (!PlayerPrefs.HasKey(SettingsKey)) return new GameSettings();
            return JsonUtility.FromJson<GameSettings>(PlayerPrefs.GetString(SettingsKey));
        }

        private void UploadToCloud(string path, string json)
        {
            // Firebase Realtime Database / Firestore integration point
            Debug.Log($"[CloudSave] Upload {path}: {json.Length} bytes");
        }

        public void DownloadCloudSave(string userId)
        {
            Debug.Log($"[CloudSave] Downloading save for {userId}");
        }
    }

    [System.Serializable]
    public class GameSettings
    {
        public float MasterVolume = 1f;
        public float SfxVolume = 1f;
        public float CommentaryVolume = 0.8f;
        public bool MotionBlur = true;
        public bool DepthOfField = true;
        public int GraphicsQuality = 2;
        public bool GestureControls = true;
        public float BattingSensitivity = 1f;
        public bool ColorBlindMode;
        public int HudLayout;
    }
}
