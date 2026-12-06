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

        /// <summary>Creates a new settings instance with default values.</summary>
        public static UserSettingsData CreateDefault()
        {
            return new UserSettingsData
            {
                schemaVersion = CurrentSchemaVersion,
                reducedMotion = false,
                contrastMode = ContrastStandard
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
        }
    }
}
