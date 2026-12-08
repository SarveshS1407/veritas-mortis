using System;
using System.IO;
using UnityEngine;

namespace VeritasMortis.Persistence
{
    /// <summary>Lightweight header metadata probed from an existing investigation save file.</summary>
    [Serializable]
    public sealed class SaveFileHeader
    {
        public int schemaVersion;
        public string caseId;
    }

    /// <summary>
    /// Checks whether a valid saved investigation exists on disk without coupling the main menu to the full save system.
    /// </summary>
    public static class SavePresenceService
    {
        public const string DefaultSaveFileName = "save_case01.json";

        /// <summary>Returns the default on-disk path for the active investigation save file.</summary>
        public static string GetDefaultSavePath()
        {
            return Path.Combine(Application.persistentDataPath, DefaultSaveFileName);
        }

        /// <summary>Returns true only when a readable, structurally valid save file exists with a non-empty case ID.</summary>
        public static bool TryGetValidSaveCaseId(out string caseId, string filePath = null)
        {
            caseId = string.Empty;
            var resolvedPath = string.IsNullOrEmpty(filePath) ? GetDefaultSavePath() : filePath;
            if (!File.Exists(resolvedPath))
            {
                return false;
            }

            try
            {
                var json = File.ReadAllText(resolvedPath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return false;
                }

                var header = JsonUtility.FromJson<SaveFileHeader>(json);
                if (header == null || header.schemaVersion < 1 || string.IsNullOrWhiteSpace(header.caseId))
                {
                    return false;
                }

                caseId = header.caseId;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
