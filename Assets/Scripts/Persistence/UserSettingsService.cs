using System;
using System.IO;
using UnityEngine;

namespace VeritasMortis.Persistence
{
    /// <summary>Loads and saves versioned user settings as JSON under persistentDataPath.</summary>
    public static class UserSettingsService
    {
        public const string DefaultFileName = "user_settings.json";

        /// <summary>Returns the default on-disk path for persisted user settings.</summary>
        public static string GetDefaultFilePath()
        {
            return Path.Combine(Application.persistentDataPath, DefaultFileName);
        }

        /// <summary>Loads persisted settings or returns sanitized defaults if missing or invalid.</summary>
        public static UserSettingsData Load(string filePath = null)
        {
            var resolvedPath = string.IsNullOrEmpty(filePath) ? GetDefaultFilePath() : filePath;
            if (!File.Exists(resolvedPath))
            {
                return UserSettingsData.CreateDefault();
            }

            try
            {
                var json = File.ReadAllText(resolvedPath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return UserSettingsData.CreateDefault();
                }

                var data = JsonUtility.FromJson<UserSettingsData>(json);
                if (data == null)
                {
                    return UserSettingsData.CreateDefault();
                }

                data.Sanitize();
                return data;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[UserSettingsService] Failed to parse settings at '{resolvedPath}', using defaults. {ex.Message}");
                return UserSettingsData.CreateDefault();
            }
        }

        /// <summary>Sanitizes and writes user settings to disk as formatted JSON.</summary>
        public static bool Save(UserSettingsData data, string filePath = null)
        {
            if (data == null)
            {
                return false;
            }

            var resolvedPath = string.IsNullOrEmpty(filePath) ? GetDefaultFilePath() : filePath;
            var payload = new UserSettingsData
            {
                schemaVersion = UserSettingsData.CurrentSchemaVersion,
                reducedMotion = data.reducedMotion,
                contrastMode = data.contrastMode,
                masterVolume = data.masterVolume,
                musicVolume = data.musicVolume,
                sfxVolume = data.sfxVolume,
                filmGrainEnabled = data.filmGrainEnabled,
                fullscreen = data.fullscreen,
                qualityLevel = data.qualityLevel,
                resolutionIndex = data.resolutionIndex,
                mouseSensitivity = data.mouseSensitivity,
                invertY = data.invertY,
                keyMoveForward = data.keyMoveForward,
                keyMoveBackward = data.keyMoveBackward,
                keyMoveLeft = data.keyMoveLeft,
                keyMoveRight = data.keyMoveRight,
                keyInteract = data.keyInteract,
                keyInspect = data.keyInspect,
                keyJournal = data.keyJournal,
                keyPause = data.keyPause
            };
            payload.Sanitize();

            try
            {
                var directory = Path.GetDirectoryName(resolvedPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonUtility.ToJson(payload, true);
                var tempPath = resolvedPath + ".tmp";
                File.WriteAllText(tempPath, json);
                if (File.Exists(resolvedPath))
                {
                    File.Replace(tempPath, resolvedPath, null);
                }
                else
                {
                    File.Move(tempPath, resolvedPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                var tempPath = resolvedPath + ".tmp";
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch (Exception)
                {
                    // Best-effort cleanup of temp file.
                }
                Debug.LogError($"[UserSettingsService] Failed to save settings to '{resolvedPath}'. {ex.Message}");
                return false;
            }
        }
    }
}
