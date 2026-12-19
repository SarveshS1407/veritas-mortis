using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeritasMortis.Core;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Procedural;

namespace VeritasMortis.Tests.PlayMode
{
    /// <summary>
    /// End-to-end Unity PlayMode acceptance suite verifying all three Veritas Mortis cases
    /// (Case 01 Locked Annex, Case 02 St. Jude Ward C, Case 03 North Parish Belfry) from scene load
    /// through evidence collection, live interrogation contradiction, conclusion verdict, and save persistence.
    /// </summary>
    public sealed class ThreeCasePlayModeTests
    {
        [UnityTest]
        public IEnumerator Case01_FullPlayModeLoop_EvidenceInterrogationAndSolvedConclusion()
        {
            CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case01Id);
            yield return SceneManager.LoadSceneAsync(GameScenes.Investigation01LockedAnnex, LoadSceneMode.Single);
            yield return null;

            var ctrl = UnityEngine.Object.FindObjectOfType<LockedAnnexExperienceController>();
            Assert.IsNotNull(ctrl, "LockedAnnexExperienceController must exist in Case 01.");
            Assert.IsNotNull(ctrl.InterrogationOverlay, "Case 01 must initialize InterrogationAndConclusionOverlay.");
            Assert.IsNotNull(ctrl.Case01Story, "Case 01 procedural story instance must be loaded.");

            Assert.IsTrue(ctrl.InspectClueById("ev_carbon_punch", playAudio: false));
            Assert.IsTrue(ctrl.InspectClueById("ev_transom_fibers", playAudio: false));
            Assert.IsTrue(ctrl.InspectClueById("ev_1987_ledger", playAudio: false));

            ctrl.OpenInterrogation("char_hollis");
            yield return null;
            Assert.IsTrue(ctrl.InterrogationOverlay.IsInterrogationOpen);

            var present = ctrl.InterrogationOverlay.PresentEvidenceById("ev_carbon_punch");
            Assert.IsTrue(present.Success && present.TriggeredContradiction, "Presenting Badge #04 stub must trigger Hollis contradiction.");

            ctrl.OpenConclusionBoard();
            yield return null;
            var verdict = ctrl.InterrogationOverlay.SubmitAccusation("char_hollis", MotiveCategory.FinancialCoverUp);
            Assert.AreEqual(ConclusionOutcomeTier.SolvedFullConviction, verdict.OutcomeTier);
            StringAssert.Contains("LOCKED ROOM BROKEN", verdict.EndingTitle);
        }

        [UnityTest]
        public IEnumerator Case02_StJudeWardC_FullPlayModeLoop_EvidenceInterrogationConclusionAndSave()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "VeritasPM_Case02_" + Guid.NewGuid().ToString("N"));
            try
            {
                CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case02Id);
                yield return SceneManager.LoadSceneAsync(GameScenes.Investigation02StJudeWardC, LoadSceneMode.Single);
                yield return null;

                var ctrl = UnityEngine.Object.FindObjectOfType<ThreeCaseInvestigationController>();
                Assert.IsNotNull(ctrl, "ThreeCaseInvestigationController must exist in Case 02.");
                ctrl.InitializeCaseSession(tempDir, true, CaseGenerationMode.FixedCanonical, null);
                yield return null;

                Assert.AreEqual(CaseCatalog.Case02Id, ctrl.CaseId);
                Assert.AreEqual("char_lindholm", ctrl.CurrentStory.solution.culpritSuspectId);

                Assert.IsTrue(ctrl.DiscoverEvidenceById("c02_ev_intake_clipboard", showInspectionModal: false));
                Assert.IsTrue(ctrl.DiscoverEvidenceById("c02_ev_tape_deck", showInspectionModal: false));
                Assert.IsTrue(ctrl.DiscoverEvidenceById("c02_ev_hydro_valve", showInspectionModal: false));

                ctrl.OpenInterrogation("char_lindholm");
                yield return null;
                var outcome = ctrl.InterrogationOverlay.PresentEvidenceById("c02_ev_tape_deck");
                Assert.IsTrue(outcome.Success && outcome.TriggeredContradiction, "Presenting spliced tape must expose Dr. Lindholm contradiction.");

                ctrl.OpenConclusionBoard();
                yield return null;
                var verdict = ctrl.InterrogationOverlay.SubmitAccusation("char_lindholm", MotiveCategory.ConcealedIdentity);
                Assert.AreEqual(ConclusionOutcomeTier.SolvedFullConviction, verdict.OutcomeTier);
                StringAssert.Contains("ORDER #98-114 OVERTURNED", verdict.EndingTitle);

                // Verify save persisted on disk with exact seed & clues
                Assert.IsTrue(CaseSaveService.TryLoad(CaseCatalog.Case02Id, out var reloaded, tempDir));
                Assert.AreEqual(ctrl.CurrentStory.seed, reloaded.seed);
                Assert.AreEqual(3, reloaded.collectedEvidenceIds.Count);
                Assert.IsTrue(reloaded.hasSubmittedConclusion);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }

        [UnityTest]
        public IEnumerator Case03_NorthParishBelfry_FullPlayModeLoop_EvidenceInterrogationConclusionAndSave()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "VeritasPM_Case03_" + Guid.NewGuid().ToString("N"));
            try
            {
                CaseLaunchContext.RequestCanonicalReset(CaseCatalog.Case03Id);
                yield return SceneManager.LoadSceneAsync(GameScenes.Investigation03NorthParishBelfry, LoadSceneMode.Single);
                yield return null;

                var ctrl = UnityEngine.Object.FindObjectOfType<ThreeCaseInvestigationController>();
                Assert.IsNotNull(ctrl, "ThreeCaseInvestigationController must exist in Case 03.");
                ctrl.InitializeCaseSession(tempDir, true, CaseGenerationMode.FixedCanonical, null);
                yield return null;

                Assert.AreEqual(CaseCatalog.Case03Id, ctrl.CaseId);
                Assert.AreEqual("char_cross", ctrl.CurrentStory.solution.culpritSuspectId);

                Assert.IsTrue(ctrl.DiscoverEvidenceById("c03_ev_mute_wedge", showInspectionModal: false));
                Assert.IsTrue(ctrl.DiscoverEvidenceById("c03_ev_cassette_loop", showInspectionModal: false));
                Assert.IsTrue(ctrl.DiscoverEvidenceById("c03_ev_endowment_deed", showInspectionModal: false));

                ctrl.OpenInterrogation("char_cross");
                yield return null;
                var outcome = ctrl.InterrogationOverlay.PresentEvidenceById("c03_ev_mute_wedge");
                Assert.IsTrue(outcome.Success && outcome.TriggeredContradiction, "Presenting leather mute wedge must expose Deacon Cross contradiction.");

                ctrl.OpenConclusionBoard();
                yield return null;
                var verdict = ctrl.InterrogationOverlay.SubmitAccusation("char_cross", MotiveCategory.FinancialCoverUp);
                Assert.AreEqual(ConclusionOutcomeTier.SolvedFullConviction, verdict.OutcomeTier);
                StringAssert.Contains("SILENT TENOR BELL", verdict.EndingTitle);

                Assert.IsTrue(CaseSaveService.TryLoad(CaseCatalog.Case03Id, out var reloaded, tempDir));
                Assert.AreEqual(ctrl.CurrentStory.seed, reloaded.seed);
                Assert.AreEqual(3, reloaded.collectedEvidenceIds.Count);
                Assert.IsTrue(reloaded.hasSubmittedConclusion);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }
    }
}
