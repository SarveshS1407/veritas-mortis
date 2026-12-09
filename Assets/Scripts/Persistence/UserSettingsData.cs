using System;
using UnityEngine;

namespace VeritasMortis.Persistence
{
    /// <summary>Versioned user accessibility and presentation preferences.</summary>
    [Serializable]
    public sealed class UserSettingsData
    {
        public const int CurrentSchemaVersion = 1;
        public const int ContrastStandard = 0;
        public const int ContrastHigh = 1;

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
                resolutionIndex = -1
            };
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
        }
    }
}
