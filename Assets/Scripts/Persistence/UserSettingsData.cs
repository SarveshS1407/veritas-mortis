using System;
using UnityEngine;

namespace VeritasMortis.Persistence
{
    /// <summary>Versioned user accessibility and presentation preferences.</summary>
    [Serializable]
    public sealed class UserSettingsData
    {
        public const int CurrentSchemaVersion = 2;
        public const int ContrastStandard = 0;
        public const int ContrastHigh = 1;
        public const float MinMouseSensitivity = 0.25f;
        public const float MaxMouseSensitivity = 4.0f;
        public const float DefaultMouseSensitivity = 1.20f;

        public int schemaVersion = CurrentSchemaVersion;
        public bool reducedMotion;
        public int contrastMode;
        public float masterVolume = 0.85f;
        public float musicVolume = 0.75f;
        public float sfxVolume = 0.85f;
        public bool filmGrainEnabled = true;
        public bool fullscreen = true;
        public int qualityLevel = -1;
        public int resolutionIndex = -1;

        // Controls & Input bindings (schemaVersion >= 2; backward-compatible with v1 JSON files)
        public float mouseSensitivity = DefaultMouseSensitivity;
        public bool invertY;
        public int keyMoveForward = (int)KeyCode.W;
        public int keyMoveBackward = (int)KeyCode.S;
        public int keyMoveLeft = (int)KeyCode.A;
        public int keyMoveRight = (int)KeyCode.D;
        public int keyInteract = (int)KeyCode.E;
        public int keyInspect = (int)KeyCode.F;
        public int keyJournal = (int)KeyCode.Tab;
        public int keyPause = (int)KeyCode.Escape;

        /// <summary>Creates a new settings instance with default values.</summary>
        public static UserSettingsData CreateDefault()
        {
            return new UserSettingsData
            {
                schemaVersion = CurrentSchemaVersion,
                reducedMotion = false,
                contrastMode = ContrastStandard,
                masterVolume = 0.85f,
                musicVolume = 0.75f,
                sfxVolume = 0.85f,
                filmGrainEnabled = true,
                fullscreen = true,
                qualityLevel = -1,
                resolutionIndex = -1,
                mouseSensitivity = DefaultMouseSensitivity,
                invertY = false,
                keyMoveForward = (int)KeyCode.W,
                keyMoveBackward = (int)KeyCode.S,
                keyMoveLeft = (int)KeyCode.A,
                keyMoveRight = (int)KeyCode.D,
                keyInteract = (int)KeyCode.E,
                keyInspect = (int)KeyCode.F,
                keyJournal = (int)KeyCode.Tab,
                keyPause = (int)KeyCode.Escape
            };
        }

        /// <summary>Resets only control sensitivity, invert-Y, and keybindings to defaults.</summary>
        public void ResetControlsToDefault()
        {
            mouseSensitivity = DefaultMouseSensitivity;
            invertY = false;
            keyMoveForward = (int)KeyCode.W;
            keyMoveBackward = (int)KeyCode.S;
            keyMoveLeft = (int)KeyCode.A;
            keyMoveRight = (int)KeyCode.D;
            keyInteract = (int)KeyCode.E;
            keyInspect = (int)KeyCode.F;
            keyJournal = (int)KeyCode.Tab;
            keyPause = (int)KeyCode.Escape;
        }

        /// <summary>Normalizes persisted fields into valid bounds.</summary>
        public void Sanitize()
        {
            if (schemaVersion < 1)
            {
                schemaVersion = CurrentSchemaVersion;
            }

            contrastMode = Mathf.Clamp(contrastMode, ContrastStandard, ContrastHigh);
            masterVolume = Mathf.Clamp01(masterVolume);
            musicVolume = Mathf.Clamp01(musicVolume);
            sfxVolume = Mathf.Clamp01(sfxVolume);

            if (mouseSensitivity <= 0.001f || float.IsNaN(mouseSensitivity))
            {
                mouseSensitivity = DefaultMouseSensitivity;
            }
            mouseSensitivity = Mathf.Clamp(mouseSensitivity, MinMouseSensitivity, MaxMouseSensitivity);

            keyMoveForward = SanitizeKey(keyMoveForward, KeyCode.W);
            keyMoveBackward = SanitizeKey(keyMoveBackward, KeyCode.S);
            keyMoveLeft = SanitizeKey(keyMoveLeft, KeyCode.A);
            keyMoveRight = SanitizeKey(keyMoveRight, KeyCode.D);
            keyInteract = SanitizeKey(keyInteract, KeyCode.E);
            keyInspect = SanitizeKey(keyInspect, KeyCode.F);
            keyJournal = SanitizeKey(keyJournal, KeyCode.Tab);
            keyPause = SanitizeKey(keyPause, KeyCode.Escape);
        }

        private static int SanitizeKey(int rawKey, KeyCode fallback)
        {
            if (rawKey <= (int)KeyCode.None || !Enum.IsDefined(typeof(KeyCode), rawKey))
            {
                return (int)fallback;
            }
            return rawKey;
        }
    }
}
