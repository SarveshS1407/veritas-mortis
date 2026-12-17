using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Core
{
    /// <summary>Serializable per-case archive progress record persisted to JSON.</summary>
    [Serializable]
    public sealed class CaseProgressRecord
    {
        public string caseId = string.Empty;
        public int status = (int)CaseStatus.Available;
        public int inspectedDocumentCount;
        public int inspectedPhotoCount;
        public string lastOpenedUtc = string.Empty;
        public string progressNote = string.Empty;
        public List<string> inspectedPageIds = new List<string>();
        public List<string> inspectedPhotoIds = new List<string>();
    }

    /// <summary>Root JSON envelope storing archival progression across all cases.</summary>
    [Serializable]
    public sealed class CaseProgressStoreData
    {
        public int schemaVersion = 1;
        public string lastSelectedCaseId = CaseCatalog.Case01Id;
        public List<CaseProgressRecord> records = new List<CaseProgressRecord>();
    }

    /// <summary>
    /// Atomic JSON persistence service for Case Archive progression, inspected dossier pages/photos,
    /// and runtime CaseStatus resolution (Available / InProgress / Locked / Completed).
    /// Integrates cleanly with SavePresenceService without creating circular assembly references.
    /// </summary>
    public static class CaseProgressService
    {
        public const string DefaultProgressFileName = "case_archive_progress.json";

        /// <summary>Returns the default on-disk path for archival progress persistence.</summary>
        public static string GetDefaultPath()
        {
            return Path.Combine(Application.persistentDataPath, DefaultProgressFileName);
        }

        /// <summary>Loads persisted archive progress or returns a clean default store when absent/corrupted.</summary>
        public static CaseProgressStoreData Load(string pathOverride = null)
        {
            string resolvedPath = string.IsNullOrEmpty(pathOverride) ? GetDefaultPath() : pathOverride;
            if (!File.Exists(resolvedPath))
            {
                return new CaseProgressStoreData();
            }

            try
            {
                string json = File.ReadAllText(resolvedPath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new CaseProgressStoreData();
                }

                var data = JsonUtility.FromJson<CaseProgressStoreData>(json);
                if (data == null || data.schemaVersion < 1)
                {
                    return new CaseProgressStoreData();
                }

                if (data.records == null)
                {
                    data.records = new List<CaseProgressRecord>();
                }

                for (int i = 0; i < data.records.Count; i++)
                {
                    if (data.records[i].inspectedPageIds == null) data.records[i].inspectedPageIds = new List<string>();
                    if (data.records[i].inspectedPhotoIds == null) data.records[i].inspectedPhotoIds = new List<string>();
                }

                return data;
            }
            catch (Exception)
            {
                return new CaseProgressStoreData();
            }
        }

        /// <summary>Atomically writes archive progress via temp file + File.Replace so zero partial files occur.</summary>
        public static bool Save(CaseProgressStoreData data, string pathOverride = null)
        {
            if (data == null)
            {
                return false;
            }

            string resolvedPath = string.IsNullOrEmpty(pathOverride) ? GetDefaultPath() : pathOverride;
            string tempPath = resolvedPath + ".tmp";

            try
            {
                string directory = Path.GetDirectoryName(resolvedPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                data.schemaVersion = 1;
                string json = JsonUtility.ToJson(data, true);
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
                Debug.LogWarning($"[CaseProgressService] Failed to save case progress: {ex.Message}");
                TryDeleteTemp(tempPath);
                return false;
            }
        }

        /// <summary>
        /// Resolves the effective CaseStatus for a descriptor by combining its default archival status,
        /// persisted CaseProgressStoreData, and any active investigation save file detected by SavePresenceService.
        /// </summary>
        public static CaseStatus ResolveStatus(
            CaseDescriptor descriptor,
            CaseProgressStoreData store,
            string activeSavePathOverride = null)
        {
            if (descriptor == null)
            {
                return CaseStatus.Locked;
            }

            CaseProgressRecord record = FindRecord(store, descriptor.CaseId);
            if (record != null && Enum.IsDefined(typeof(CaseStatus), record.status))
            {
                var persisted = (CaseStatus)record.status;
                if (descriptor.DefaultStatus == CaseStatus.Locked && !descriptor.IsAvailable)
                {
                    return CaseStatus.Locked;
                }

                return persisted;
            }

            // Automatically promote an available case to InProgress when a valid investigation save exists for it
            if (descriptor.DefaultStatus == CaseStatus.Available
                && SavePresenceService.TryGetValidSaveCaseId(out string savedCaseId, activeSavePathOverride)
                && string.Equals(savedCaseId, descriptor.CaseId, StringComparison.Ordinal))
            {
                return CaseStatus.InProgress;
            }

            return descriptor.DefaultStatus;
        }

        /// <summary>Updates or inserts a case's status and optional progress note in memory.</summary>
        public static CaseProgressRecord SetCaseStatus(
            CaseProgressStoreData store,
            string caseId,
            CaseStatus status,
            string progressNote = null)
        {
            if (store == null || string.IsNullOrWhiteSpace(caseId))
            {
                return null;
            }

            var record = GetOrCreateRecord(store, caseId, status);
            record.status = (int)status;
            record.lastOpenedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'");
            if (progressNote != null)
            {
                record.progressNote = progressNote;
            }

            store.lastSelectedCaseId = caseId;
            return record;
        }

        /// <summary>Marks a dossier document page as inspected and updates inspected count idempotently.</summary>
        public static void RecordDocumentInspected(CaseProgressStoreData store, string caseId, string pageId)
        {
            if (store == null || string.IsNullOrWhiteSpace(caseId) || string.IsNullOrWhiteSpace(pageId))
            {
                return;
            }

            CaseStatus initial = CaseCatalog.TryGetCase(caseId, out var desc) ? desc.DefaultStatus : CaseStatus.Available;
            var record = GetOrCreateRecord(store, caseId, initial);
            if (!record.inspectedPageIds.Contains(pageId))
            {
                record.inspectedPageIds.Add(pageId);
            }

            record.inspectedDocumentCount = record.inspectedPageIds.Count;
            record.lastOpenedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'");
        }

        /// <summary>Marks a crime-scene photograph as inspected and updates inspected count idempotently.</summary>
        public static void RecordPhotoInspected(CaseProgressStoreData store, string caseId, string photoId)
        {
            if (store == null || string.IsNullOrWhiteSpace(caseId) || string.IsNullOrWhiteSpace(photoId))
            {
                return;
            }

            CaseStatus initial = CaseCatalog.TryGetCase(caseId, out var desc) ? desc.DefaultStatus : CaseStatus.Available;
            var record = GetOrCreateRecord(store, caseId, initial);
            if (!record.inspectedPhotoIds.Contains(photoId))
            {
                record.inspectedPhotoIds.Add(photoId);
            }

            record.inspectedPhotoCount = record.inspectedPhotoIds.Count;
            record.lastOpenedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'");
        }

        /// <summary>Finds an existing record by case ID or returns null.</summary>
        public static CaseProgressRecord FindRecord(CaseProgressStoreData store, string caseId)
        {
            if (store == null || store.records == null || string.IsNullOrWhiteSpace(caseId))
            {
                return null;
            }

            for (int i = 0; i < store.records.Count; i++)
            {
                if (string.Equals(store.records[i].caseId, caseId, StringComparison.Ordinal))
                {
                    return store.records[i];
                }
            }

            return null;
        }

        private static CaseProgressRecord GetOrCreateRecord(CaseProgressStoreData store, string caseId, CaseStatus initialStatus)
        {
            var existing = FindRecord(store, caseId);
            if (existing != null)
            {
                return existing;
            }

            var created = new CaseProgressRecord
            {
                caseId = caseId,
                status = (int)initialStatus
            };
            store.records.Add(created);
            return created;
        }

        private static void TryDeleteTemp(string tempPath)
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch (Exception)
            {
                // Ignore cleanup failure
            }
        }
    }
}
