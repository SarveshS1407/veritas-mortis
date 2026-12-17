using System;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Data-driven investigative status assigned to a suspect or witness strictly from
    /// verified discoveries, questioning state, and evidence-backed contradictions.
    /// </summary>
    public enum SuspectStatus
    {
        PersonOfInterest = 0,
        Questioned = 1,
        AlibiUnverified = 2,
        ContradictionFound = 3,
        Cleared = 4,
        UnderInvestigation = 5
    }

    /// <summary>
    /// Epistemic classification ensuring the investigation engine cleanly separates
    /// verified physical facts from uncorroborated claims or player hypotheses.
    /// </summary>
    public enum InformationConfidence
    {
        EstablishedFact = 0,
        SuspectStatement = 1,
        WitnessStatement = 2,
        CollectedEvidence = 3,
        PlayerDeduction = 4,
        UnverifiedTheory = 5
    }

    /// <summary>Recorded statement or testimony from a suspect or witness.</summary>
    [Serializable]
    public sealed class CharacterStatementRecord
    {
        public string statementId;
        public string speakerId;
        public string claimText;
        public string timeReference;
        public InformationConfidence confidence;
        public string[] contradictingClueIds = Array.Empty<string>();
        public string[] corroboratingClueIds = Array.Empty<string>();
    }

    /// <summary>Specific evidence-backed contradiction linked to a character's claim.</summary>
    [Serializable]
    public sealed class SuspectContradictionRecord
    {
        public string contradictionId;
        public string statementId;
        public string triggerClueId;
        public string summaryText;
        public InformationConfidence epistemicSource = InformationConfidence.CollectedEvidence;
    }

    /// <summary>Directed narrative or professional relationship between two case figures.</summary>
    [Serializable]
    public sealed class CharacterRelationshipRecord
    {
        public string targetCharacterId;
        public string targetName;
        public string relationType;
        public string description;
        public InformationConfidence confidence = InformationConfidence.EstablishedFact;
    }

    /// <summary>Case timeline entry grounded in either established fact, testimony, or physical evidence.</summary>
    [Serializable]
    public sealed class CaseTimelineEventRecord
    {
        public string eventId;
        public string timeLabel;
        public string summary;
        public string locationId;
        public string[] involvedCharacterIds = Array.Empty<string>();
        public string sourceEvidenceId;
        public InformationConfidence confidence;
    }

    /// <summary>Canonical victim record inside a case investigation graph.</summary>
    [Serializable]
    public sealed class CaseVictimRecord
    {
        public string characterId;
        public string fullName;
        public int age;
        public string occupation;
        public string causeOfDeathPreliminary;
        public string estimatedTimeWindow;
        public string backgroundSummary;
    }

    /// <summary>Canonical physical zone or location record inside a case graph.</summary>
    [Serializable]
    public sealed class CaseLocationRecord
    {
        public string locationId;
        public string displayName;
        public string architecturalNotes;
        public string[] associatedEvidenceIds = Array.Empty<string>();
    }

    /// <summary>
    /// Comprehensive, non-spoiler suspect/witness dossier payload supporting individual case files,
    /// portraits, 3D models, alibi verification, contradictions, and evidence associations.
    /// </summary>
    [Serializable]
    public sealed class SuspectProfileData
    {
        public string suspectId;
        public string caseId;
        public string fullName;
        public int age;
        public string occupation;
        public string relationshipToVictim;
        public string narrativeRole;
        public string physicalDescription;
        public string distinctiveAppearance;
        public string clothing;
        public string personalityTraits;
        public string relevantBackground;
        public string knownWhereabouts;
        public string alibiClaim;
        public string alibiTimeWindow;
        public string motiveInformation;
        public string opportunityInformation;
        public SuspectStatus initialStatus = SuspectStatus.PersonOfInterest;
        public string portraitResourceKey;
        public string characterModelAssetPath;
        public string[] linkedEvidenceIds = Array.Empty<string>();
        public CharacterStatementRecord[] statements = Array.Empty<CharacterStatementRecord>();
        public SuspectContradictionRecord[] contradictions = Array.Empty<SuspectContradictionRecord>();
        public CharacterRelationshipRecord[] relationships = Array.Empty<CharacterRelationshipRecord>();
    }

    /// <summary>Human-readable label formatting for SuspectStatus and InformationConfidence badges.</summary>
    public static class SuspectLabelUtility
    {
        public static string FormatStatus(SuspectStatus status)
        {
            switch (status)
            {
                case SuspectStatus.PersonOfInterest: return "PERSON OF INTEREST";
                case SuspectStatus.Questioned: return "QUESTIONED";
                case SuspectStatus.AlibiUnverified: return "ALIBI UNVERIFIED";
                case SuspectStatus.ContradictionFound: return "CONTRADICTION FOUND";
                case SuspectStatus.Cleared: return "CLEARED";
                case SuspectStatus.UnderInvestigation: return "UNDER INVESTIGATION";
                default: return "PERSON OF INTEREST";
            }
        }

        public static string FormatConfidence(InformationConfidence confidence)
        {
            switch (confidence)
            {
                case InformationConfidence.EstablishedFact: return "ESTABLISHED FACT";
                case InformationConfidence.SuspectStatement: return "SUSPECT STATEMENT";
                case InformationConfidence.WitnessStatement: return "WITNESS STATEMENT";
                case InformationConfidence.CollectedEvidence: return "COLLECTED EVIDENCE";
                case InformationConfidence.PlayerDeduction: return "PLAYER DEDUCTION";
                case InformationConfidence.UnverifiedTheory: return "UNVERIFIED THEORY";
                default: return "UNVERIFIED";
            }
        }
    }
}
