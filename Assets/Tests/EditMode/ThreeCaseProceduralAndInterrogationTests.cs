using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using VeritasMortis.Core;
using VeritasMortis.Investigation.Procedural;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Comprehensive automated verification for Veritas Mortis's offline Three-Case Procedural Mystery
    /// Generator, Mystery Validator, CaseSaveService, InterrogationSessionService, and ConclusionEvaluationService.
    /// </summary>
    public sealed class ThreeCaseProceduralAndInterrogationTests
    {
        private static readonly string[] AllThreeCaseIds =
        {
            CaseCatalog.Case01Id,
            CaseCatalog.Case02Id,
            CaseCatalog.Case03Id
        };

        [Test]
        public void ProceduralGenerator_AllThreeCasesValidateAcrossManySeedsAndProduceDistinctVariants()
        {
            foreach (string caseId in AllThreeCaseIds)
            {
                // Canonical fixed mode
                var canonical = ProceduralMysteryGenerator.Generate(
                    caseId,
                    ProceduralMysteryGenerator.GetDefaultCanonicalSeed(caseId),
                    CaseGenerationMode.FixedCanonical,
                    out var canonicalVal);

                Assert.IsTrue(canonicalVal.IsValid, $"Canonical {caseId} failed validation: {string.Join("; ", canonicalVal.Errors)}");
                Assert.AreEqual(caseId, canonical.caseId);

                // Seeded procedural diversity across 18 seeds
                var seenVariants = new HashSet<string>();
                var seenCulprits = new HashSet<string>();
                for (int s = 1001; s <= 1018; s++)
                {
                    var gen = ProceduralMysteryGenerator.Generate(caseId, s, CaseGenerationMode.SeededProcedural, out var val);
                    Assert.IsTrue(val.IsValid, $"Seed {s} for {caseId} failed validation: {string.Join("; ", val.Errors)}");
                    seenVariants.Add(gen.variantId);
                    seenCulprits.Add(gen.solution.culpritSuspectId);

                    // Deterministic replay check
                    var replay = ProceduralMysteryGenerator.Generate(caseId, s, CaseGenerationMode.ReplayFromSeed, out var replayVal);
                    Assert.IsTrue(replayVal.IsValid);
                    Assert.AreEqual(gen.variantId, replay.variantId);
                    Assert.AreEqual(gen.solution.culpritSuspectId, replay.solution.culpritSuspectId);
                    Assert.AreEqual(gen.solution.motiveCategory, replay.solution.motiveCategory);
                }

                Assert.GreaterOrEqual(seenVariants.Count, 3, $"{caseId} should produce all 3 distinct narrative variants across seeds.");
                Assert.GreaterOrEqual(seenCulprits.Count, 3, $"{caseId} should produce all 3 distinct culprit identities across seeds.");
            }
        }

        [Test]
        public void CaseSaveService_IsolatesAllThreeCasesAndReproducesSeededMysteryExactly()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "VeritasThreeCaseSave_" + Guid.NewGuid().ToString("N"));
            try
            {
                var saved01 = CaseSaveService.LoadOrCreate(CaseCatalog.Case01Id, true, CaseGenerationMode.SeededProcedural, 4201, tempDir);
                var saved02 = CaseSaveService.LoadOrCreate(CaseCatalog.Case02Id, true, CaseGenerationMode.SeededProcedural, 4202, tempDir);
                var saved03 = CaseSaveService.LoadOrCreate(CaseCatalog.Case03Id, true, CaseGenerationMode.SeededProcedural, 4203, tempDir);

                saved01.collectedEvidenceIds.Add(saved01.generatedStory.evidence[0].evidenceId);
                saved02.collectedEvidenceIds.Add(saved02.generatedStory.evidence[1].evidenceId);
                saved03.collectedEvidenceIds.Add(saved03.generatedStory.evidence[2].evidenceId);

                Assert.IsTrue(CaseSaveService.Save(saved01, tempDir));
                Assert.IsTrue(CaseSaveService.Save(saved02, tempDir));
                Assert.IsTrue(CaseSaveService.Save(saved03, tempDir));

                // Reload each independently and ensure zero cross-case clobbering
                Assert.IsTrue(CaseSaveService.TryLoad(CaseCatalog.Case01Id, out var r01, tempDir));
                Assert.IsTrue(CaseSaveService.TryLoad(CaseCatalog.Case02Id, out var r02, tempDir));
                Assert.IsTrue(CaseSaveService.TryLoad(CaseCatalog.Case03Id, out var r03, tempDir));

                Assert.AreEqual(4201, r01.seed);
                Assert.AreEqual(4202, r02.seed);
                Assert.AreEqual(4203, r03.seed);
                Assert.AreEqual(saved01.generatedStory.solution.culpritSuspectId, r01.generatedStory.solution.culpritSuspectId);
                Assert.AreEqual(saved02.generatedStory.solution.culpritSuspectId, r02.generatedStory.solution.culpritSuspectId);
                Assert.AreEqual(saved03.generatedStory.solution.culpritSuspectId, r03.generatedStory.solution.culpritSuspectId);
                Assert.AreEqual(1, r01.collectedEvidenceIds.Count);
                Assert.AreEqual(1, r02.collectedEvidenceIds.Count);
                Assert.AreEqual(1, r03.collectedEvidenceIds.Count);
                Assert.AreNotEqual(r01.collectedEvidenceIds[0], r02.collectedEvidenceIds[0]);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void InterrogationAndConclusion_FullLoopWorksAcrossAllThreeCasesAndThreeVerdictTiers()
        {
            foreach (string caseId in AllThreeCaseIds)
            {
                var story = ProceduralMysteryGenerator.Generate(
                    caseId,
                    ProceduralMysteryGenerator.GetDefaultCanonicalSeed(caseId),
                    CaseGenerationMode.FixedCanonical,
                    out var val);
                Assert.IsTrue(val.IsValid);

                var save = new CaseSaveRecord { caseId = caseId, seed = story.seed, generatedStory = story };
                var suspectSvc = story.BuildSuspectInvestigationService();
                var interrogation = new InterrogationSessionService(story, save, suspectSvc);

                var culprit = story.FindSuspect(story.solution.culpritSuspectId);
                Assert.IsNotNull(culprit);
                Assert.GreaterOrEqual(culprit.contradictions.Length, 1);

                // Begin interrogation & ask first question
                Assert.IsNotNull(interrogation.BeginInterrogation(culprit.suspectId));
                var askOutcome = interrogation.AskTopic(culprit.suspectId, culprit.interrogationTopics[0].topicId);
                Assert.IsTrue(askOutcome.Success);
                Assert.IsFalse(string.IsNullOrWhiteSpace(askOutcome.ResponseText));

                // Cannot present uncollected evidence
                string triggerEvidence = culprit.contradictions[0].requiredEvidenceId;
                var blocked = interrogation.PresentEvidence(culprit.suspectId, triggerEvidence, Array.Empty<string>());
                Assert.IsFalse(blocked.Success);

                // Collect supporting evidence and present contradicting clue
                var collected = new List<string>(story.solution.requiredSupportingEvidenceIds);
                if (!collected.Contains(triggerEvidence)) collected.Add(triggerEvidence);

                var presentOutcome = interrogation.PresentEvidence(culprit.suspectId, triggerEvidence, collected);
                Assert.IsTrue(presentOutcome.Success);
                Assert.IsTrue(presentOutcome.TriggeredContradiction, $"{caseId} contradiction should trigger for {triggerEvidence}.");
                Assert.GreaterOrEqual(interrogation.DiscoveredContradictionIds.Count, 1);

                // 1. Solved full conviction
                var solved = ConclusionEvaluationService.Evaluate(
                    story,
                    story.solution.culpritSuspectId,
                    story.solution.motiveCategory,
                    collected,
                    interrogation.DiscoveredContradictionIds);
                Assert.AreEqual(ConclusionOutcomeTier.SolvedFullConviction, solved.OutcomeTier);
                Assert.IsTrue(solved.CulpritMatched && solved.MotiveMatched);

                // 2. Partial truth (right culprit, insufficient evidence)
                var partial = ConclusionEvaluationService.Evaluate(
                    story,
                    story.solution.culpritSuspectId,
                    story.solution.motiveCategory,
                    Array.Empty<string>(),
                    Array.Empty<string>());
                Assert.AreEqual(ConclusionOutcomeTier.PartialTruthProvisional, partial.OutcomeTier);

                // 3. Wrongful accusation (wrong suspect)
                string innocentId = story.suspects[0].suspectId == story.solution.culpritSuspectId
                    ? story.suspects[1].suspectId
                    : story.suspects[0].suspectId;
                var wrongful = ConclusionEvaluationService.Evaluate(
                    story,
                    innocentId,
                    story.solution.motiveCategory,
                    collected,
                    interrogation.DiscoveredContradictionIds);
                Assert.AreEqual(ConclusionOutcomeTier.WrongfulAccusation, wrongful.OutcomeTier);
                Assert.IsFalse(wrongful.CulpritMatched);
            }
        }
    }
}
