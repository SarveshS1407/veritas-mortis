using System;
using System.Collections.Generic;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>
    /// Enforces logical, chronological, and solvability invariants on every GeneratedCaseInstance
    /// before it is accepted for gameplay or persistence.
    /// </summary>
    public static class ProceduralMysteryValidator
    {
        public static MysteryValidationResult Validate(GeneratedCaseInstance instance)
        {
            var result = new MysteryValidationResult();
            if (instance == null)
            {
                result.Errors.Add("GeneratedCaseInstance is null.");
                return result;
            }

            if (string.IsNullOrWhiteSpace(instance.caseId))
                result.Errors.Add("CaseId is empty.");
            if (string.IsNullOrWhiteSpace(instance.variantId))
                result.Errors.Add("VariantId is empty.");
            if (string.IsNullOrWhiteSpace(instance.victimId) || string.IsNullOrWhiteSpace(instance.victimName))
                result.Errors.Add("Victim identity is incomplete.");
            if (instance.solution == null || string.IsNullOrWhiteSpace(instance.solution.culpritSuspectId))
                result.Errors.Add("Solution culpritSuspectId is missing.");
            if (instance.suspects == null || instance.suspects.Length < 3)
                result.Errors.Add("Case must have at least 3 distinct suspects.");
            if (instance.evidence == null || instance.evidence.Length < 6)
                result.Errors.Add("Case must contain at least 6 evidence records.");
            if (instance.timeline == null || instance.timeline.Length < 4)
                result.Errors.Add("Case must contain at least 4 chronological timeline events.");

            if (!result.IsValid) return result;

            // 1. Validate unique suspects, exactly one culprit, victim != living suspect
            var suspectIds = new HashSet<string>(StringComparer.Ordinal);
            int culpritFlagCount = 0;
            bool solutionCulpritFound = false;

            for (int i = 0; i < instance.suspects.Length; i++)
            {
                var s = instance.suspects[i];
                if (s == null || string.IsNullOrWhiteSpace(s.suspectId))
                {
                    result.Errors.Add($"Suspect at index {i} is null or missing suspectId.");
                    continue;
                }

                if (!suspectIds.Add(s.suspectId))
                    result.Errors.Add($"Duplicate suspectId: {s.suspectId}");

                if (string.Equals(s.suspectId, instance.victimId, StringComparison.Ordinal))
                    result.Errors.Add($"Victim {instance.victimId} cannot also be an ordinary living suspect.");

                if (s.isCulprit) culpritFlagCount++;
                if (string.Equals(s.suspectId, instance.solution.culpritSuspectId, StringComparison.Ordinal))
                {
                    solutionCulpritFound = true;
                    if (!s.isCulprit)
                        result.Errors.Add($"Solution culprit {s.suspectId} does not have isCulprit=true.");
                }

                if (s.interrogationTopics == null || s.interrogationTopics.Length < 2)
                    result.Errors.Add($"Suspect {s.suspectId} must have at least 2 interrogation topics.");
            }

            if (!solutionCulpritFound)
                result.Errors.Add($"Solution culprit {instance.solution.culpritSuspectId} does not exist in suspect roster.");
            if (culpritFlagCount != 1)
                result.Errors.Add($"Expected exactly 1 culprit flag in suspect roster; found {culpritFlagCount}.");

            // 2. Validate evidence records & world prop bindings
            var evidenceIds = new HashSet<string>(StringComparer.Ordinal);
            int culpritSupportingEvidenceCount = 0;
            for (int i = 0; i < instance.evidence.Length; i++)
            {
                var e = instance.evidence[i];
                if (e == null || string.IsNullOrWhiteSpace(e.evidenceId))
                {
                    result.Errors.Add($"Evidence at index {i} is null or missing evidenceId.");
                    continue;
                }

                if (!evidenceIds.Add(e.evidenceId))
                    result.Errors.Add($"Duplicate evidenceId: {e.evidenceId}");

                if (string.IsNullOrWhiteSpace(e.worldPropId))
                    result.Errors.Add($"Evidence {e.evidenceId} has no worldPropId binding.");

                if (e.supportsTrueCulprit && !e.isRedHerring)
                    culpritSupportingEvidenceCount++;

                if (e.relevantSuspectIds != null)
                {
                    for (int r = 0; r < e.relevantSuspectIds.Length; r++)
                    {
                        if (!suspectIds.Contains(e.relevantSuspectIds[r]))
                            result.Errors.Add($"Evidence {e.evidenceId} references unknown suspect {e.relevantSuspectIds[r]}.");
                    }
                }
            }

            if (culpritSupportingEvidenceCount < 2)
                result.Errors.Add($"Fair solvability violated: need >= 2 non-red-herring clues supporting culprit, found {culpritSupportingEvidenceCount}.");

            // 3. Validate timeline chronological ordering
            int prevMinutes = int.MinValue;
            for (int i = 0; i < instance.timeline.Length; i++)
            {
                var te = instance.timeline[i];
                if (te == null)
                {
                    result.Errors.Add($"Timeline event at index {i} is null.");
                    continue;
                }

                if (te.orderMinutes < prevMinutes)
                    result.Errors.Add($"Timeline out of chronological order at {te.eventId} ({te.orderMinutes} < {prevMinutes}).");
                prevMinutes = te.orderMinutes;

                if (!string.IsNullOrWhiteSpace(te.corroboratedByEvidenceId) && !evidenceIds.Contains(te.corroboratedByEvidenceId))
                    result.Errors.Add($"Timeline event {te.eventId} references missing evidence {te.corroboratedByEvidenceId}.");
            }

            // 4. Validate contradictions reference valid suspects & evidence, and culprit has >= 1 contradiction
            int culpritContradictions = 0;
            for (int i = 0; i < instance.suspects.Length; i++)
            {
                var s = instance.suspects[i];
                if (s == null || s.contradictions == null) continue;
                for (int c = 0; c < s.contradictions.Length; c++)
                {
                    var cr = s.contradictions[c];
                    if (cr == null) continue;
                    if (!string.Equals(cr.suspectId, s.suspectId, StringComparison.Ordinal))
                        result.Errors.Add($"Contradiction {cr.contradictionId} suspectId mismatch ({cr.suspectId} != {s.suspectId}).");
                    if (!evidenceIds.Contains(cr.requiredEvidenceId))
                        result.Errors.Add($"Contradiction {cr.contradictionId} references missing evidence {cr.requiredEvidenceId}.");
                    if (s.isCulprit) culpritContradictions++;
                }
            }

            if (culpritContradictions < 1)
                result.Errors.Add($"Culprit {instance.solution.culpritSuspectId} has zero discoverable contradictions.");

            // 5. Validate solution supporting evidence references
            if (instance.solution.requiredSupportingEvidenceIds == null || instance.solution.requiredSupportingEvidenceIds.Length < 2)
            {
                result.Errors.Add("Solution must define at least 2 requiredSupportingEvidenceIds.");
            }
            else
            {
                for (int i = 0; i < instance.solution.requiredSupportingEvidenceIds.Length; i++)
                {
                    string req = instance.solution.requiredSupportingEvidenceIds[i];
                    if (!evidenceIds.Contains(req))
                        result.Errors.Add($"Solution references missing supporting evidence {req}.");
                }
            }

            return result;
        }
    }
}
