using System;
using System.Collections.Generic;
using UnityEngine;

namespace VeritasMortis.Investigation.Case01
{
    /// <summary>
    /// Tracks discovered Case 01 evidence, inspection progress, and deterministic deduction synthesis
    /// inside Investigation_01_LockedAnnex. Zero scene dependencies so EditMode & PlayMode tests
    /// can validate solvability invariants directly.
    /// </summary>
    public sealed class LockedAnnexJournalState
    {
        private readonly HashSet<string> discoveredClueIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> inspectedClueIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> unlockedDeductionIds = new HashSet<string>(StringComparer.Ordinal);

        public int DiscoveredCount => discoveredClueIds.Count;
        public int InspectedCount => inspectedClueIds.Count;
        public int DeductionCount => unlockedDeductionIds.Count;
        public IReadOnlyCollection<string> DiscoveredClueIds => discoveredClueIds;

        public event Action<AnnexEvidenceRecord> OnClueDiscovered;
        public event Action<AnnexDeductionRule> OnDeductionUnlocked;

        /// <summary>Records discovery and detailed inspection of a canonical Case 01 clue and evaluates deductions.</summary>
        public bool RecordClueExamined(string clueId, out AnnexEvidenceRecord record, out AnnexDeductionRule newlyUnlockedDeduction)
        {
            newlyUnlockedDeduction = null;
            if (!LockedAnnexEvidenceCatalog.TryGetEvidence(clueId, out record))
            {
                return false;
            }

            bool isNew = discoveredClueIds.Add(clueId);
            inspectedClueIds.Add(clueId);
            if (isNew)
            {
                OnClueDiscovered?.Invoke(record);
            }

            // Evaluate canonical two-clue deductions automatically once both linked clues are inspected
            var rules = LockedAnnexEvidenceCatalog.AllDeductions;
            for (int i = 0; i < rules.Count; i++)
            {
                var r = rules[i];
                if (!unlockedDeductionIds.Contains(r.deductionId)
                    && inspectedClueIds.Contains(r.clueA)
                    && inspectedClueIds.Contains(r.clueB))
                {
                    unlockedDeductionIds.Add(r.deductionId);
                    newlyUnlockedDeduction = r;
                    OnDeductionUnlocked?.Invoke(r);
                    break;
                }
            }

            return true;
        }

        public bool HasDiscovered(string clueId) => !string.IsNullOrWhiteSpace(clueId) && discoveredClueIds.Contains(clueId);
        public bool HasUnlockedDeduction(string deductionId) => !string.IsNullOrWhiteSpace(deductionId) && unlockedDeductionIds.Contains(deductionId);

        /// <summary>Evaluates final Case 01 accusation outcome tier per CASE_01_INTERNAL_SPEC.</summary>
        public string EvaluateAccusationOutcome(string culpritId, string methodId, string motiveId)
        {
            bool rightCulprit = string.Equals(culpritId, "char_hollis", StringComparison.Ordinal);
            bool rightMethod = string.Equals(methodId, "locked_via_transom", StringComparison.Ordinal);
            bool rightMotive = string.Equals(motiveId, "coverup_1987_ledger", StringComparison.Ordinal);

            if (rightCulprit && rightMethod && rightMotive && unlockedDeductionIds.Count >= 2)
            {
                return "OUTCOME A — THE RECORD CORRECTED (FULL TRUTH)";
            }

            if (rightCulprit)
            {
                return "OUTCOME B — COMPROMISED CONVICTION (PARTIAL TRUTH)";
            }

            return "OUTCOME C — SEALED IN SILENCE (WRONG ACCUSATION)";
        }
    }
}
