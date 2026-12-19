using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using VeritasMortis.Core;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>Per-case atomic persistence payload storing seed, generated story, clues, interrogations, and conclusion.</summary>
    [Serializable]
    public sealed class CaseSaveRecord
    {
        public int schemaVersion = 2;
        public string caseId = string.Empty;
        public int seed;
        public int generationMode = (int)CaseGenerationMode.FixedCanonical;
        public string lastSavedUtc = string.Empty;
        public GeneratedCaseInstance generatedStory;
        public List<string> collectedEvidenceIds = new List<string>();
        public List<string> askedTopicIds = new List<string>();
        public List<string> discoveredContradictionIds = new List<string>();
        public List<string> questionedSuspectIds = new List<string>();
        public bool hasSubmittedConclusion;
        public string accusedSuspectId = string.Empty;
        public int accusedMotiveCategory;
        public int conclusionOutcomeTier;
    }

    /// <summary>
    /// Isolated per-case atomic JSON save service so Case 01, Case 02, and Case 03 never overwrite each other
    /// and reloading restores the exact same seed, culprit, evidence, interrogation progress, and conclusion.
    /// </summary>
    public static class CaseSaveService
    {
        public static string GetCaseSavePath(string caseId, string directoryOverride = null)
        {
            string safeId = string.IsNullOrWhiteSpace(caseId) ? "unknown_case" : caseId.Trim();
            string dir = string.IsNullOrEmpty(directoryOverride) ? Application.persistentDataPath : directoryOverride;
            return Path.Combine(dir, $"veritas_case_save_{safeId}.json");
        }

        public static bool HasValidSave(string caseId, string directoryOverride = null)
        {
            return TryLoad(caseId, out _, directoryOverride);
        }

        public static bool TryLoad(string caseId, out CaseSaveRecord record, string directoryOverride = null)
        {
            record = null;
            string path = GetCaseSavePath(caseId, directoryOverride);
            if (!File.Exists(path)) return false;

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return false;

                var loaded = JsonUtility.FromJson<CaseSaveRecord>(json);
                if (loaded == null || string.IsNullOrWhiteSpace(loaded.caseId) || loaded.generatedStory == null)
                    return false;

                if (loaded.collectedEvidenceIds == null) loaded.collectedEvidenceIds = new List<string>();
                if (loaded.askedTopicIds == null) loaded.askedTopicIds = new List<string>();
                if (loaded.discoveredContradictionIds == null) loaded.discoveredContradictionIds = new List<string>();
                if (loaded.questionedSuspectIds == null) loaded.questionedSuspectIds = new List<string>();

                var validation = ProceduralMysteryValidator.Validate(loaded.generatedStory);
                if (!validation.IsValid)
                {
                    // Reconstruct deterministically from persisted seed + mode
                    loaded.generatedStory = ProceduralMysteryGenerator.Generate(
                        loaded.caseId,
                        loaded.seed,
                        (CaseGenerationMode)loaded.generationMode,
                        out _);
                }

                record = loaded;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static CaseSaveRecord LoadOrCreate(
            string caseId,
            bool forceNewGeneration = false,
            CaseGenerationMode requestedMode = CaseGenerationMode.FixedCanonical,
            int? explicitSeed = null,
            string directoryOverride = null)
        {
            if (!forceNewGeneration && TryLoad(caseId, out var existing, directoryOverride))
            {
                return existing;
            }

            int resolvedSeed;
            if (explicitSeed.HasValue)
            {
                resolvedSeed = explicitSeed.Value;
            }
            else if (requestedMode == CaseGenerationMode.SeededProcedural)
            {
                resolvedSeed = ProceduralMysteryGenerator.CreateFreshProceduralSeed(caseId);
            }
            else
            {
                resolvedSeed = ProceduralMysteryGenerator.GetDefaultCanonicalSeed(caseId);
            }

            GeneratedCaseInstance story = ProceduralMysteryGenerator.Generate(caseId, resolvedSeed, requestedMode, out _);
            var created = new CaseSaveRecord
            {
                schemaVersion = 2,
                caseId = caseId,
                seed = story.seed,
                generationMode = (int)story.mode,
                lastSavedUtc = DateTime.UtcNow.ToString("O"),
                generatedStory = story
            };

            Save(created, directoryOverride);
            return created;
        }

        public static bool Save(CaseSaveRecord record, string directoryOverride = null)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.caseId)) return false;

            string path = GetCaseSavePath(record.caseId, directoryOverride);
            string tempPath = path + ".tmp";

            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                record.schemaVersion = 2;
                record.lastSavedUtc = DateTime.UtcNow.ToString("O");
                string json = JsonUtility.ToJson(record, true);
                File.WriteAllText(tempPath, json);

                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, null);
                }
                else
                {
                    File.Move(tempPath, path);
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[CaseSaveService] Atomic save failed for {record.caseId}: {ex.Message}");
                try
                {
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                }
                catch
                {
                    // Ignore cleanup errors
                }
                return false;
            }
        }

        public static void DeleteSave(string caseId, string directoryOverride = null)
        {
            string path = GetCaseSavePath(caseId, directoryOverride);
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch
            {
                // Ignore
            }
        }
    }
}
