using System;
using System.Collections.Generic;
using VeritasMortis.Investigation.Suspects;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>Structured transcript outcome produced when asking a topic or presenting evidence during interrogation.</summary>
    public sealed class InterrogationActionOutcome
    {
        public bool Success { get; set; }
        public bool TriggeredContradiction { get; set; }
        public bool ImplicatesCulprit { get; set; }
        public string SpeakerName { get; set; } = string.Empty;
        public string DemeanorTag { get; set; } = string.Empty;
        public string ResponseText { get; set; } = string.Empty;
        public string RecordedDiscovery { get; set; } = string.Empty;
        public string ContradictionId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Stateful evidence-based interrogation engine connected directly to the active GeneratedCaseInstance
    /// and SuspectInvestigationService. Tracks asked questions, validates presented physical clues against
    /// generated contradictions, records discoveries, and never spoils answers prematurely.
    /// </summary>
    public sealed class InterrogationSessionService
    {
        private readonly GeneratedCaseInstance story;
        private readonly CaseSaveRecord saveRecord;
        private readonly SuspectInvestigationService suspectService;
        private readonly HashSet<string> askedTopics = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> discoveredContradictions = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> sessionTranscript = new List<string>();

        private string activeSuspectId = string.Empty;

        public string ActiveSuspectId => activeSuspectId;
        public IReadOnlyList<string> Transcript => sessionTranscript;
        public IReadOnlyCollection<string> AskedTopicIds => askedTopics;
        public IReadOnlyCollection<string> DiscoveredContradictionIds => discoveredContradictions;

        public InterrogationSessionService(
            GeneratedCaseInstance story,
            CaseSaveRecord saveRecord,
            SuspectInvestigationService suspectService = null)
        {
            this.story = story ?? throw new ArgumentNullException(nameof(story));
            this.saveRecord = saveRecord;
            this.suspectService = suspectService;

            if (saveRecord != null)
            {
                if (saveRecord.askedTopicIds != null)
                {
                    for (int i = 0; i < saveRecord.askedTopicIds.Count; i++)
                        askedTopics.Add(saveRecord.askedTopicIds[i]);
                }

                if (saveRecord.discoveredContradictionIds != null)
                {
                    for (int i = 0; i < saveRecord.discoveredContradictionIds.Count; i++)
                        discoveredContradictions.Add(saveRecord.discoveredContradictionIds[i]);
                }
            }
        }

        public GeneratedSuspectProfile BeginInterrogation(string suspectId)
        {
            var profile = story.FindSuspect(suspectId);
            if (profile == null) return null;

            activeSuspectId = profile.suspectId;
            sessionTranscript.Clear();
            sessionTranscript.Add($"[INTERROGATION OPENED — {profile.fullName.ToUpperInvariant()}  •  {profile.occupation.ToUpperInvariant()}]");
            sessionTranscript.Add($"{profile.fullName}: \"{profile.openingStatement}\"");

            suspectService?.MarkQuestioned(profile.suspectId);
            if (saveRecord != null && !saveRecord.questionedSuspectIds.Contains(profile.suspectId))
            {
                saveRecord.questionedSuspectIds.Add(profile.suspectId);
            }

            return profile;
        }

        public void EndInterrogation()
        {
            if (!string.IsNullOrEmpty(activeSuspectId))
            {
                sessionTranscript.Add("[INTERROGATION SUSPENDED — RECORD FILED]");
            }
            activeSuspectId = string.Empty;
        }

        public InterrogationActionOutcome AskTopic(string suspectId, string topicId)
        {
            var profile = story.FindSuspect(suspectId);
            if (profile == null || profile.interrogationTopics == null)
            {
                return new InterrogationActionOutcome { Success = false, ResponseText = "Suspect record unavailable." };
            }

            GeneratedInterrogationTopic topic = null;
            for (int i = 0; i < profile.interrogationTopics.Length; i++)
            {
                if (string.Equals(profile.interrogationTopics[i].topicId, topicId, StringComparison.Ordinal))
                {
                    topic = profile.interrogationTopics[i];
                    break;
                }
            }

            if (topic == null)
            {
                return new InterrogationActionOutcome { Success = false, ResponseText = "Question topic unavailable." };
            }

            askedTopics.Add(topic.topicId);
            if (saveRecord != null && !saveRecord.askedTopicIds.Contains(topic.topicId))
            {
                saveRecord.askedTopicIds.Add(topic.topicId);
            }

            suspectService?.MarkQuestioned(profile.suspectId);
            if (saveRecord != null && !saveRecord.questionedSuspectIds.Contains(profile.suspectId))
            {
                saveRecord.questionedSuspectIds.Add(profile.suspectId);
            }

            sessionTranscript.Add($"VANCE: {topic.promptLabel}");
            sessionTranscript.Add($"{profile.fullName} [{topic.demeanorTag}]: \"{topic.responseText}\"");
            if (!string.IsNullOrWhiteSpace(topic.unlocksNote))
            {
                sessionTranscript.Add($"  NOTE LOGGED: {topic.unlocksNote}");
            }

            return new InterrogationActionOutcome
            {
                Success = true,
                SpeakerName = profile.fullName,
                DemeanorTag = topic.demeanorTag,
                ResponseText = topic.responseText,
                RecordedDiscovery = topic.unlocksNote
            };
        }

        public InterrogationActionOutcome PresentEvidence(
            string suspectId,
            string evidenceId,
            IEnumerable<string> collectedEvidenceIds)
        {
            var profile = story.FindSuspect(suspectId);
            var evidence = story.FindEvidence(evidenceId);
            if (profile == null || evidence == null)
            {
                return new InterrogationActionOutcome { Success = false, ResponseText = "Invalid suspect or evidence selection." };
            }

            var collected = collectedEvidenceIds != null
                ? new HashSet<string>(collectedEvidenceIds, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            if (!collected.Contains(evidenceId))
            {
                return new InterrogationActionOutcome
                {
                    Success = false,
                    SpeakerName = profile.fullName,
                    ResponseText = "You have not collected that physical evidence yet."
                };
            }

            sessionTranscript.Add($"VANCE PRESENTS EXHIBIT: [{evidence.title}]");

            if (profile.contradictions != null)
            {
                for (int i = 0; i < profile.contradictions.Length; i++)
                {
                    var rule = profile.contradictions[i];
                    if (rule != null && string.Equals(rule.requiredEvidenceId, evidenceId, StringComparison.Ordinal))
                    {
                        discoveredContradictions.Add(rule.contradictionId);
                        if (saveRecord != null && !saveRecord.discoveredContradictionIds.Contains(rule.contradictionId))
                        {
                            saveRecord.discoveredContradictionIds.Add(rule.contradictionId);
                        }

                        string demeanor = rule.implicatesCulprit ? "SHAKEN / CONTRADICTION EXPOSED" : "GUARDED / CLARIFICATION";
                        sessionTranscript.Add($"{profile.fullName} [{demeanor}]: \"{rule.confrontationDialogue}\"");
                        sessionTranscript.Add($"  ★ {rule.recordedDiscovery}");

                        return new InterrogationActionOutcome
                        {
                            Success = true,
                            TriggeredContradiction = true,
                            ImplicatesCulprit = rule.implicatesCulprit,
                            SpeakerName = profile.fullName,
                            DemeanorTag = demeanor,
                            ResponseText = rule.confrontationDialogue,
                            RecordedDiscovery = rule.recordedDiscovery,
                            ContradictionId = rule.contradictionId
                        };
                    }
                }
            }

            string deflection = string.IsNullOrWhiteSpace(profile.deflectEvidenceDialogue)
                ? "That exhibit has nothing to do with my statement, Detective."
                : profile.deflectEvidenceDialogue;
            sessionTranscript.Add($"{profile.fullName} [Unfazed]: \"{deflection}\"");

            return new InterrogationActionOutcome
            {
                Success = true,
                TriggeredContradiction = false,
                ImplicatesCulprit = false,
                SpeakerName = profile.fullName,
                DemeanorTag = "Unfazed",
                ResponseText = deflection,
                RecordedDiscovery = $"No direct contradiction recorded when presenting '{evidence.title}' to {profile.fullName}."
            };
        }
    }
}
