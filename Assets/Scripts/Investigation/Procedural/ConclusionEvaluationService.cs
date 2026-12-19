using System;
using System.Collections.Generic;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>Structured case verdict returned when the player submits their final deduction.</summary>
    public sealed class ConclusionEvaluationResult
    {
        public ConclusionOutcomeTier OutcomeTier { get; set; }
        public string VerdictStamp { get; set; } = string.Empty;
        public string EndingTitle { get; set; } = string.Empty;
        public string EndingNarrative { get; set; } = string.Empty;
        public string TwistSummary { get; set; } = string.Empty;
        public string AccusedSuspectName { get; set; } = string.Empty;
        public string TrueCulpritName { get; set; } = string.Empty;
        public int MatchedSupportingClueCount { get; set; }
        public int DiscoveredContradictionCount { get; set; }
        public bool CulpritMatched { get; set; }
        public bool MotiveMatched { get; set; }
        public string EvidenceFeedback { get; set; } = string.Empty;
    }

    /// <summary>
    /// Evaluates the player's submitted accusation (Suspect + Motive + Collected Evidence + Contradictions)
    /// against the persisted GeneratedCaseInstance.solution across all three cases and all 9 procedural variants.
    /// </summary>
    public static class ConclusionEvaluationService
    {
        public static ConclusionEvaluationResult Evaluate(
            GeneratedCaseInstance story,
            string accusedSuspectId,
            MotiveCategory selectedMotive,
            IEnumerable<string> collectedEvidenceIds,
            IEnumerable<string> discoveredContradictionIds)
        {
            if (story == null || story.solution == null)
            {
                throw new ArgumentNullException(nameof(story));
            }

            var collected = collectedEvidenceIds != null
                ? new HashSet<string>(collectedEvidenceIds, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            var contradictions = discoveredContradictionIds != null
                ? new HashSet<string>(discoveredContradictionIds, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            var accusedProfile = story.FindSuspect(accusedSuspectId);
            string accusedName = accusedProfile != null ? accusedProfile.fullName : "Unknown Suspect";

            bool culpritMatched = string.Equals(accusedSuspectId, story.solution.culpritSuspectId, StringComparison.Ordinal);
            bool motiveMatched = selectedMotive == story.solution.motiveCategory;

            int matchedEvidence = 0;
            if (story.solution.requiredSupportingEvidenceIds != null)
            {
                for (int i = 0; i < story.solution.requiredSupportingEvidenceIds.Length; i++)
                {
                    if (collected.Contains(story.solution.requiredSupportingEvidenceIds[i]))
                    {
                        matchedEvidence++;
                    }
                }
            }

            int contradictionCount = contradictions.Count;

            ConclusionOutcomeTier tier;
            string stamp;
            string title;
            string narrative;
            string feedback;

            if (culpritMatched && motiveMatched && matchedEvidence >= 2)
            {
                tier = ConclusionOutcomeTier.SolvedFullConviction;
                stamp = "CASE SOLVED — FULL CONVICTION";
                title = story.solution.solvedEndingTitle;
                narrative = story.solution.solvedEndingNarrative;
                feedback = $"Verified culprit ({story.solution.culpritFullName}), motive ({story.solution.motiveLabel}), {matchedEvidence} key supporting exhibits, and {contradictionCount} recorded contradiction(s).";
            }
            else if (culpritMatched)
            {
                tier = ConclusionOutcomeTier.PartialTruthProvisional;
                stamp = "PROVISIONAL INDICTMENT — PARTIAL TRUTH";
                title = story.solution.partialEndingTitle;
                narrative = story.solution.partialEndingNarrative;
                string gap = !motiveMatched
                    ? $"Selected motive ({MotiveCategoryUtility.GetDisplayLabel(selectedMotive)}) did not align with the true motive ({story.solution.motiveLabel})."
                    : $"Only {matchedEvidence} of the required key exhibits were collected before accusing.";
                feedback = $"Culprit identified ({story.solution.culpritFullName}), but corroboration was incomplete: {gap}";
            }
            else
            {
                tier = ConclusionOutcomeTier.WrongfulAccusation;
                stamp = "WRONGFUL ACCUSATION — COLD TRAIL";
                title = story.solution.wrongfulEndingTitle;
                narrative = story.solution.wrongfulEndingNarrative;
                feedback = $"Accused {accusedName}, but the physical evidence and alibi contradictions point elsewhere. Re-examine the scene or interrogate suspects with your collected exhibits.";
            }

            return new ConclusionEvaluationResult
            {
                OutcomeTier = tier,
                VerdictStamp = stamp,
                EndingTitle = title,
                EndingNarrative = narrative,
                TwistSummary = story.solution.twistReveal,
                AccusedSuspectName = accusedName,
                TrueCulpritName = story.solution.culpritFullName,
                MatchedSupportingClueCount = matchedEvidence,
                DiscoveredContradictionCount = contradictionCount,
                CulpritMatched = culpritMatched,
                MotiveMatched = motiveMatched,
                EvidenceFeedback = feedback
            };
        }
    }
}
