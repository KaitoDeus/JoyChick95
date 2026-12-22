using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace JoyChick95
{
    [Serializable]
    public class GameSaveData
    {
        public string language = "vi";
        public bool subtitles = true;
        public float masterVolume = 0.80f;
        public float bgmVolume = 0.65f;
        public float sfxVolume = 0.90f;
        public int resolutionIndex = 2;
        public int displayModeIndex = 1;

        public long totalCashVnd = 0;
        public int shiftsCompleted = 0;
        public int bestOverallFsc = 0;
        public bool managerUnlocked = false;
        public bool fryerSpeedUpgrade = false;
        public bool crewShoesUpgrade = false;
        public KeybindSaveBlock keybinds = new();
    }

    /// <summary>Persists progression, settings, and keybinds to JSON + flushes IndexedDB on WebGL.</summary>
    public static class SaveService
    {
        private const string PlayerPrefsBackupKey = "JoyChick95_SaveJson";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void JC95_SyncIndexedDB();
#endif

        public static string SaveFilePath => Path.Combine(Application.persistentDataPath, "joychick95_save.json");

        public static GameSaveData Load(string customPath = null)
        {
            string target = customPath ?? SaveFilePath;
            try
            {
                if (File.Exists(target))
                {
                    string json = File.ReadAllText(target);
                    var loaded = JsonUtility.FromJson<GameSaveData>(json);
                    if (loaded != null) return loaded;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveService] File load fallback: {ex.Message}");
            }

            if (string.IsNullOrEmpty(customPath) && PlayerPrefs.HasKey(PlayerPrefsBackupKey))
            {
                var pp = JsonUtility.FromJson<GameSaveData>(PlayerPrefs.GetString(PlayerPrefsBackupKey));
                if (pp != null) return pp;
            }
            return new GameSaveData();
        }

        public static void Save(GameSaveData data, string customPath = null)
        {
            if (data == null) return;
            string json = JsonUtility.ToJson(data, true);
            string target = customPath ?? SaveFilePath;

            try
            {
                string dir = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(target, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveService] Disk save warning: {ex.Message}");
            }

            if (string.IsNullOrEmpty(customPath))
            {
                PlayerPrefs.SetString(PlayerPrefsBackupKey, json);
                PlayerPrefs.Save();
#if UNITY_WEBGL && !UNITY_EDITOR
                try { JC95_SyncIndexedDB(); } catch { }
#endif
            }
        }
    }
}
