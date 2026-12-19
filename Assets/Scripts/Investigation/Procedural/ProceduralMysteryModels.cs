using System;
using System.Collections.Generic;
using VeritasMortis.Investigation.Suspects;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>Supported offline procedural generation modes for Veritas Mortis investigations.</summary>
    public enum CaseGenerationMode
    {
        FixedCanonical = 0,
        SeededProcedural = 1,
        ReplayFromSeed = 2
    }

    /// <summary>Structured motive categories evaluated during final case deduction.</summary>
    public enum MotiveCategory
    {
        FinancialCoverUp = 0,
        Retaliation = 1,
        Blackmail = 2,
        InstitutionalSilence = 3,
        ConcealedIdentity = 4
    }

    /// <summary>Three-tier verdict classification produced by ConclusionEvaluationService.</summary>
    public enum ConclusionOutcomeTier
    {
        SolvedFullConviction = 0,
        PartialTruthProvisional = 1,
        WrongfulAccusation = 2
    }

    /// <summary>Serializable evidence item bound to a physical world InteractableProp in a 3D scene.</summary>
    [Serializable]
    public sealed class GeneratedEvidenceRecord
    {
        public string evidenceId = string.Empty;
        public string caseId = string.Empty;
        public string worldPropId = string.Empty;
        public string title = string.Empty;
        public string category = string.Empty;
        public string discoveryLocation = string.Empty;
        public string shortSummary = string.Empty;
        public string inspectionDetail = string.Empty;
        public string narrativeSignificance = string.Empty;
        public string previewTextureKey = string.Empty;
        public bool isRedHerring;
        public bool supportsTrueCulprit;
        public string[] relevantSuspectIds = Array.Empty<string>();
    }

    /// <summary>Chronological event validated by ProceduralMysteryValidator.</summary>
    [Serializable]
    public sealed class GeneratedTimelineEvent
    {
        public string eventId = string.Empty;
        public int orderMinutes;
        public string timestampLabel = string.Empty;
        public string description = string.Empty;
        public string involvedSuspectId = string.Empty;
        public string locationZone = string.Empty;
        public bool isEstablishedFact;
        public string corroboratedByEvidenceId = string.Empty;
    }

    /// <summary>Questioning topic available during live suspect interrogation.</summary>
    [Serializable]
    public sealed class GeneratedInterrogationTopic
    {
        public string topicId = string.Empty;
        public string promptLabel = string.Empty;
        public string responseText = string.Empty;
        public string demeanorTag = string.Empty;
        public bool containsDeception;
        public string unlocksNote = string.Empty;
        public string requiresEvidenceId = string.Empty;
    }

    /// <summary>Evidence-presentation contradiction rule tying a suspect claim to physical proof.</summary>
    [Serializable]
    public sealed class GeneratedContradictionRule
    {
        public string contradictionId = string.Empty;
        public string suspectId = string.Empty;
        public string claimedStatement = string.Empty;
        public string requiredEvidenceId = string.Empty;
        public string confrontationDialogue = string.Empty;
        public string recordedDiscovery = string.Empty;
        public bool implicatesCulprit;
    }

    /// <summary>Complete generated suspect record including interrogation topics and contradictions.</summary>
    [Serializable]
    public sealed class GeneratedSuspectProfile
    {
        public string suspectId = string.Empty;
        public string fullName = string.Empty;
        public int age;
        public string occupation = string.Empty;
        public string relationshipToVictim = string.Empty;
        public string physicalDescription = string.Empty;
        public string wardrobeSummary = string.Empty;
        public string personalitySummary = string.Empty;
        public string backgroundSummary = string.Empty;
        public string motiveSummary = string.Empty;
        public string opportunitySummary = string.Empty;
        public string claimedAlibi = string.Empty;
        public string openingStatement = string.Empty;
        public string portraitResourceKey = string.Empty;
        public string modelAssetPath = string.Empty;
        public bool isCulprit;
        public string[] relationshipNotes = Array.Empty<string>();
        public string[] relevantEvidenceIds = Array.Empty<string>();
        public GeneratedInterrogationTopic[] interrogationTopics = Array.Empty<GeneratedInterrogationTopic>();
        public GeneratedContradictionRule[] contradictions = Array.Empty<GeneratedContradictionRule>();
        public string deflectEvidenceDialogue = string.Empty;
    }

    /// <summary>Validated ground-truth solution stored inside a GeneratedCaseInstance before gameplay begins.</summary>
    [Serializable]
    public sealed class GeneratedCaseSolution
    {
        public string culpritSuspectId = string.Empty;
        public string culpritFullName = string.Empty;
        public MotiveCategory motiveCategory = MotiveCategory.FinancialCoverUp;
        public string motiveLabel = string.Empty;
        public string keySequenceSummary = string.Empty;
        public string twistReveal = string.Empty;
        public string[] requiredSupportingEvidenceIds = Array.Empty<string>();
        public string solvedEndingTitle = string.Empty;
        public string solvedEndingNarrative = string.Empty;
        public string partialEndingTitle = string.Empty;
        public string partialEndingNarrative = string.Empty;
        public string wrongfulEndingTitle = string.Empty;
        public string wrongfulEndingNarrative = string.Empty;
    }

    /// <summary>Complete reproducible, persisted, validated case mystery instance.</summary>
    [Serializable]
    public sealed class GeneratedCaseInstance
    {
        public int generationVersion = 1;
        public string caseId = string.Empty;
        public string caseTitle = string.Empty;
        public string locationTitle = string.Empty;
        public string incidentDateTime = string.Empty;
        public int seed;
        public CaseGenerationMode mode = CaseGenerationMode.FixedCanonical;
        public string variantId = string.Empty;
        public string scenarioSummary = string.Empty;
        public string victimId = string.Empty;
        public string victimName = string.Empty;
        public int victimAge;
        public string victimRole = string.Empty;
        public string victimCauseOfDeath = string.Empty;
        public string victimTimeOfDeathWindow = string.Empty;
        public GeneratedSuspectProfile[] suspects = Array.Empty<GeneratedSuspectProfile>();
        public GeneratedEvidenceRecord[] evidence = Array.Empty<GeneratedEvidenceRecord>();
        public GeneratedTimelineEvent[] timeline = Array.Empty<GeneratedTimelineEvent>();
        public GeneratedCaseSolution solution = new GeneratedCaseSolution();

        public GeneratedSuspectProfile FindSuspect(string suspectId)
        {
            if (suspects == null || string.IsNullOrWhiteSpace(suspectId)) return null;
            for (int i = 0; i < suspects.Length; i++)
            {
                if (suspects[i] != null && string.Equals(suspects[i].suspectId, suspectId, StringComparison.Ordinal))
                {
                    return suspects[i];
                }
            }
            return null;
        }

        public GeneratedEvidenceRecord FindEvidence(string evidenceId)
        {
            if (evidence == null || string.IsNullOrWhiteSpace(evidenceId)) return null;
            for (int i = 0; i < evidence.Length; i++)
            {
                if (evidence[i] != null && string.Equals(evidence[i].evidenceId, evidenceId, StringComparison.Ordinal))
                {
                    return evidence[i];
                }
            }
            return null;
        }

        /// <summary>Bridges this procedural case instance cleanly into SuspectInvestigationService for the archival Dossier UI.</summary>
        public SuspectInvestigationService BuildSuspectInvestigationService()
        {
            var victimRecord = new CaseVictimRecord
            {
                characterId = victimId,
                fullName = victimName,
                age = victimAge,
                occupation = victimRole,
                estimatedTimeWindow = victimTimeOfDeathWindow,
                causeOfDeathPreliminary = victimCauseOfDeath,
                backgroundSummary = scenarioSummary
            };

            var convertedProfiles = new List<SuspectProfileData>();
            if (suspects != null)
            {
                for (int i = 0; i < suspects.Length; i++)
                {
                    var s = suspects[i];
                    if (s == null) continue;

                    var statements = new List<CharacterStatementRecord>();
                    statements.Add(new CharacterStatementRecord
                    {
                        statementId = s.suspectId + "_opening",
                        speakerId = s.suspectId,
                        timeReference = "INITIAL DEPOSITION",
                        claimText = s.openingStatement,
                        confidence = InformationConfidence.SuspectStatement
                    });

                    if (s.interrogationTopics != null)
                    {
                        for (int t = 0; t < s.interrogationTopics.Length; t++)
                        {
                            var topic = s.interrogationTopics[t];
                            if (topic == null) continue;
                            statements.Add(new CharacterStatementRecord
                            {
                                statementId = topic.topicId,
                                speakerId = s.suspectId,
                                timeReference = topic.promptLabel.ToUpperInvariant(),
                                claimText = topic.responseText,
                                confidence = topic.containsDeception
                                    ? InformationConfidence.UnverifiedTheory
                                    : InformationConfidence.SuspectStatement
                            });
                        }
                    }

                    var contradictions = new List<SuspectContradictionRecord>();
                    if (s.contradictions != null)
                    {
                        for (int c = 0; c < s.contradictions.Length; c++)
                        {
                            var cr = s.contradictions[c];
                            if (cr == null) continue;
                            contradictions.Add(new SuspectContradictionRecord
                            {
                                contradictionId = cr.contradictionId,
                                statementId = s.suspectId + "_opening",
                                triggerClueId = cr.requiredEvidenceId,
                                summaryText = cr.recordedDiscovery,
                                epistemicSource = InformationConfidence.CollectedEvidence
                            });
                        }
                    }

                    convertedProfiles.Add(new SuspectProfileData
                    {
                        suspectId = s.suspectId,
                        caseId = caseId,
                        fullName = s.fullName,
                        age = s.age,
                        occupation = s.occupation,
                        relationshipToVictim = s.relationshipToVictim,
                        narrativeRole = "Key Suspect / Witness",
                        physicalDescription = s.physicalDescription,
                        distinctiveAppearance = s.physicalDescription,
                        clothing = s.wardrobeSummary,
                        personalityTraits = s.personalitySummary,
                        relevantBackground = s.backgroundSummary,
                        knownWhereabouts = s.claimedAlibi,
                        alibiClaim = s.claimedAlibi,
                        alibiTimeWindow = victimTimeOfDeathWindow,
                        motiveInformation = s.motiveSummary,
                        opportunityInformation = s.opportunitySummary,
                        initialStatus = SuspectStatus.PersonOfInterest,
                        portraitResourceKey = s.portraitResourceKey,
                        characterModelAssetPath = s.modelAssetPath,
                        linkedEvidenceIds = s.relevantEvidenceIds ?? Array.Empty<string>(),
                        statements = statements.ToArray(),
                        contradictions = contradictions.ToArray()
                    });
                }
            }

            var convertedTimeline = new List<CaseTimelineEventRecord>();
            if (timeline != null)
            {
                for (int i = 0; i < timeline.Length; i++)
                {
                    var te = timeline[i];
                    if (te == null) continue;
                    convertedTimeline.Add(new CaseTimelineEventRecord
                    {
                        eventId = te.eventId,
                        timeLabel = te.timestampLabel,
                        summary = te.description,
                        locationId = te.locationZone,
                        involvedCharacterIds = string.IsNullOrWhiteSpace(te.involvedSuspectId)
                            ? Array.Empty<string>()
                            : new[] { te.involvedSuspectId },
                        sourceEvidenceId = te.corroboratedByEvidenceId ?? string.Empty,
                        confidence = te.isEstablishedFact
                            ? InformationConfidence.EstablishedFact
                            : InformationConfidence.SuspectStatement
                    });
                }
            }

            return new SuspectInvestigationService(caseId, victimRecord, convertedProfiles, convertedTimeline);
        }
    }

    /// <summary>Structured outcome returned by ProceduralMysteryValidator.</summary>
    public sealed class MysteryValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; } = new List<string>();
    }

    /// <summary>Human-readable labels for MotiveCategory values.</summary>
    public static class MotiveCategoryUtility
    {
        public static string GetDisplayLabel(MotiveCategory category)
        {
            switch (category)
            {
                case MotiveCategory.FinancialCoverUp: return "1987 Flood Audit / Financial Cover-Up";
                case MotiveCategory.Retaliation: return "Personal Retaliation & Buried Grievance";
                case MotiveCategory.Blackmail: return "Blackmail & Diverted Evidence Suppression";
                case MotiveCategory.InstitutionalSilence: return "Institutional Negligence & Whistleblower Silencing";
                case MotiveCategory.ConcealedIdentity: return "Forged Custody / Concealed Identity Exposure";
                default: return category.ToString();
            }
        }
    }
}
