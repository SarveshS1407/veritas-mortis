using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Evaluated runtime snapshot of a suspect strictly derived from player discoveries
    /// and questioning history—never uses arbitrary suspicion scores or automatic culprit reveals.
    /// </summary>
    public sealed class SuspectRuntimeSnapshot
    {
        public SuspectProfileData Profile { get; }
        public SuspectStatus CurrentStatus { get; }
        public IReadOnlyList<SuspectContradictionRecord> DiscoveredContradictions { get; }
        public IReadOnlyList<string> DiscoveredLinkedEvidenceIds { get; }
        public bool HasBeenQuestioned { get; }

        public SuspectRuntimeSnapshot(
            SuspectProfileData profile,
            SuspectStatus currentStatus,
            IReadOnlyList<SuspectContradictionRecord> discoveredContradictions,
            IReadOnlyList<string> discoveredLinkedEvidenceIds,
            bool hasBeenQuestioned)
        {
            Profile = profile;
            CurrentStatus = currentStatus;
            DiscoveredContradictions = discoveredContradictions;
            DiscoveredLinkedEvidenceIds = discoveredLinkedEvidenceIds;
            HasBeenQuestioned = hasBeenQuestioned;
        }
    }

    [Serializable]
    public sealed class SuspectPersistenceData
    {
        public int schemaVersion = 1;
        public string caseId = Case01SuspectCatalog.CaseId;
        public List<string> questionedSuspectIds = new List<string>();
        public List<string> playerNotesKeys = new List<string>();
        public List<string> playerNotesValues = new List<string>();
    }

    /// <summary>
    /// Reusable, case-agnostic suspect management and epistemic evaluation service.
    /// Computes dynamic SuspectStatus from actual discovered clues and questioning records,
    /// tracks contradictions and linked timeline events, and persists player notes atomically.
    /// </summary>
    public sealed class SuspectInvestigationService
    {
        private readonly List<SuspectProfileData> profiles = new List<SuspectProfileData>();
        private readonly List<CaseTimelineEventRecord> timeline = new List<CaseTimelineEventRecord>();
        private readonly HashSet<string> questionedIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> playerNotes = new Dictionary<string, string>(StringComparer.Ordinal);

        public string CaseId { get; }
        public CaseVictimRecord Victim { get; }
        public IReadOnlyList<SuspectProfileData> AllSuspects => profiles;
        public IReadOnlyList<CaseTimelineEventRecord> AllTimelineEvents => timeline;

        public SuspectInvestigationService(
            string caseId,
            CaseVictimRecord victim,
            IEnumerable<SuspectProfileData> suspectProfiles,
            IEnumerable<CaseTimelineEventRecord> timelineEvents)
        {
            CaseId = caseId ?? string.Empty;
            Victim = victim ?? new CaseVictimRecord();
            if (suspectProfiles != null) profiles.AddRange(suspectProfiles);
            if (timelineEvents != null) timeline.AddRange(timelineEvents);
        }

        public static SuspectInvestigationService CreateForCase01()
        {
            return new SuspectInvestigationService(
                Case01SuspectCatalog.CaseId,
                Case01SuspectCatalog.CreateVictimRecord(),
                Case01SuspectCatalog.CreateSuspectProfiles(),
                Case01SuspectCatalog.CreateTimelineEvents());
        }

        public void MarkQuestioned(string suspectId)
        {
            if (!string.IsNullOrWhiteSpace(suspectId))
            {
                questionedIds.Add(suspectId);
            }
        }

        public bool IsQuestioned(string suspectId)
        {
            return !string.IsNullOrWhiteSpace(suspectId) && questionedIds.Contains(suspectId);
        }

        public void SetPlayerNote(string suspectId, string note)
        {
            if (string.IsNullOrWhiteSpace(suspectId)) return;
            playerNotes[suspectId] = note ?? string.Empty;
        }

        public string GetPlayerNote(string suspectId)
        {
            if (string.IsNullOrWhiteSpace(suspectId)) return string.Empty;
            return playerNotes.TryGetValue(suspectId, out var note) ? note : string.Empty;
        }

        /// <summary>Evaluates a suspect's live investigative status from discovered evidence without spoiling the culprit.</summary>
        public SuspectRuntimeSnapshot EvaluateSuspect(string suspectId, ICollection<string> discoveredClueIds)
        {
            SuspectProfileData profile = FindProfile(suspectId);
            if (profile == null) return null;

            var discoveredSet = discoveredClueIds != null
                ? new HashSet<string>(discoveredClueIds, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            var foundContradictions = new List<SuspectContradictionRecord>();
            if (profile.contradictions != null)
            {
                for (int i = 0; i < profile.contradictions.Length; i++)
                {
                    var c = profile.contradictions[i];
                    if (c != null && discoveredSet.Contains(c.triggerClueId))
                    {
                        foundContradictions.Add(c);
                    }
                }
            }

            var linkedFound = new List<string>();
            if (profile.linkedEvidenceIds != null)
            {
                for (int i = 0; i < profile.linkedEvidenceIds.Length; i++)
                {
                    string eid = profile.linkedEvidenceIds[i];
                    if (!string.IsNullOrWhiteSpace(eid) && discoveredSet.Contains(eid))
                    {
                        linkedFound.Add(eid);
                    }
                }
            }

            bool questioned = questionedIds.Contains(profile.suspectId);
            SuspectStatus status = ResolveStatus(profile, foundContradictions.Count, linkedFound.Count, questioned, discoveredSet);

            return new SuspectRuntimeSnapshot(profile, status, foundContradictions, linkedFound, questioned);
        }

        public List<SuspectRuntimeSnapshot> EvaluateAllSuspects(ICollection<string> discoveredClueIds)
        {
            var list = new List<SuspectRuntimeSnapshot>(profiles.Count);
            for (int i = 0; i < profiles.Count; i++)
            {
                var snap = EvaluateSuspect(profiles[i].suspectId, discoveredClueIds);
                if (snap != null) list.Add(snap);
            }
            return list;
        }

        /// <summary>Returns timeline events that are either established baseline facts/testimony or unlocked by discovered clues.</summary>
        public List<CaseTimelineEventRecord> GetVisibleTimelineEvents(ICollection<string> discoveredClueIds)
        {
            var discoveredSet = discoveredClueIds != null
                ? new HashSet<string>(discoveredClueIds, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            var visible = new List<CaseTimelineEventRecord>();
            for (int i = 0; i < timeline.Count; i++)
            {
                var ev = timeline[i];
                if (string.IsNullOrWhiteSpace(ev.sourceEvidenceId) || discoveredSet.Contains(ev.sourceEvidenceId))
                {
                    visible.Add(ev);
                }
            }
            return visible;
        }

        public SuspectProfileData FindProfile(string suspectId)
        {
            if (string.IsNullOrWhiteSpace(suspectId)) return null;
            for (int i = 0; i < profiles.Count; i++)
            {
                if (string.Equals(profiles[i].suspectId, suspectId, StringComparison.Ordinal))
                {
                    return profiles[i];
                }
            }
            return null;
        }

        private static SuspectStatus ResolveStatus(
            SuspectProfileData profile,
            int contradictionCount,
            int linkedEvidenceCount,
            bool questioned,
            HashSet<string> discoveredSet)
        {
            // Corroborated post-breach medical examiner is cleared once homicide forensic evidence confirms her dispatch role
            if (string.Equals(profile.suspectId, Case01SuspectCatalog.WardId, StringComparison.Ordinal))
            {
                if (discoveredSet.Contains("ev_cracked_watch") && discoveredSet.Contains("ev_stamp_weight"))
                {
                    return SuspectStatus.Cleared;
                }
                return questioned ? SuspectStatus.Questioned : profile.initialStatus;
            }

            if (contradictionCount > 0)
            {
                return SuspectStatus.ContradictionFound;
            }

            if (linkedEvidenceCount > 0)
            {
                return SuspectStatus.UnderInvestigation;
            }

            if (questioned)
            {
                return SuspectStatus.Questioned;
            }

            return profile.initialStatus;
        }

        public static string DefaultPersistencePath =>
            Path.Combine(Application.persistentDataPath, "veritas_suspect_state.json");

        public bool SaveState(string filePath = null)
        {
            string target = string.IsNullOrWhiteSpace(filePath) ? DefaultPersistencePath : filePath;
            string tmp = target + ".tmp";
            try
            {
                string dir = Path.GetDirectoryName(target);
                if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

                var data = new SuspectPersistenceData { caseId = CaseId };
                foreach (var q in questionedIds) data.questionedSuspectIds.Add(q);
                foreach (var kv in playerNotes)
                {
                    data.playerNotesKeys.Add(kv.Key);
                    data.playerNotesValues.Add(kv.Value);
                }

                File.WriteAllText(tmp, JsonUtility.ToJson(data, true));
                if (File.Exists(target)) File.Delete(target);
                File.Move(tmp, target);
                return true;
            }
            catch
            {
                if (File.Exists(tmp)) File.Delete(tmp);
                return false;
            }
        }

        public bool LoadState(string filePath = null)
        {
            string target = string.IsNullOrWhiteSpace(filePath) ? DefaultPersistencePath : filePath;
            if (!File.Exists(target)) return false;
            try
            {
                string raw = File.ReadAllText(target);
                var data = JsonUtility.FromJson<SuspectPersistenceData>(raw);
                if (data == null || data.schemaVersion < 1) return false;

                questionedIds.Clear();
                if (data.questionedSuspectIds != null)
                {
                    for (int i = 0; i < data.questionedSuspectIds.Count; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(data.questionedSuspectIds[i]))
                        {
                            questionedIds.Add(data.questionedSuspectIds[i]);
                        }
                    }
                }

                playerNotes.Clear();
                if (data.playerNotesKeys != null && data.playerNotesValues != null)
                {
                    int n = Math.Min(data.playerNotesKeys.Count, data.playerNotesValues.Count);
                    for (int i = 0; i < n; i++)
                    {
                        playerNotes[data.playerNotesKeys[i]] = data.playerNotesValues[i];
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
