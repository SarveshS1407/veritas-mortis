using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Interaction;

namespace VeritasMortis.Tests.PlayMode
{
    /// <summary>
    /// End-to-end runtime PlayMode verification for the reconstructed 3D Locked Annex scene
    /// (Assets/Scenes/Investigation_01_LockedAnnex.unity): scene load, first-person grounding,
    /// door interaction, evidence inspection modal, deduction synthesis, and Case Selection handoff.
    /// </summary>
    public sealed class InvestigationPlayModeTests
    {
        [UnityTest]
        public IEnumerator LockedAnnex_Loads3DRuntimeAndSynthesizesDeductionInPlayMode()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("Investigation_01_LockedAnnex", LoadSceneMode.Single);
            Assert.IsNotNull(load, "Investigation_01_LockedAnnex must be registered in Build Settings.");
            while (!load.isDone)
            {
                yield return null;
            }

            // Allow one frame for Awake/Start and HUD initialization
            yield return null;

            Camera mainCam = Camera.main;
            Assert.IsNotNull(mainCam, "Main Camera must be active in Play Mode.");
            Assert.IsFalse(mainCam.orthographic, "Locked Annex Main Camera must be 3D perspective, not orthographic 2D.");

            var player = Object.FindObjectOfType<ExplorationPlayerController>();
            var experience = Object.FindObjectOfType<LockedAnnexExperienceController>();
            var door = Object.FindObjectOfType<LockedAnnexDoorController>();
            Assert.IsNotNull(player, "ExplorationPlayerController must be active.");
            Assert.IsNotNull(experience, "LockedAnnexExperienceController must be active.");
            Assert.IsNotNull(door, "LockedAnnexDoorController must be active.");

            // Verify zero legacy 2D sprites in runtime
            Assert.AreEqual(0, Object.FindObjectsOfType<SpriteRenderer>().Length, "No 2D SpriteRenderers may remain in 3D Locked Annex.");

            // Test live heavy oak door unbolting
            Assert.IsFalse(door.IsOpen);
            bool opened = door.ToggleDoor();
            Assert.IsTrue(opened, "Annex B-04 door must unbolt and open cleanly.");
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.Greater(door.OpenAmount, 0.2f, "Door hinge must smoothly animate open in Play Mode.");

            // Test live player pose movement into Annex B-04 & dynamic zone label update
            experience.SetPlayerPoseForPreview(new Vector3(1.8f, 0.05f, 1.0f), 90f, 0f);
            yield return null;
            Assert.That(experience.CurrentZoneLabel, Does.Contain("ANNEX B-04"), "Zone badge must dynamically update upon entering Annex B-04.");

            // Test live clue inspection modal & deduction synthesis
            experience.InspectClueById("ev_deadbolt_dust", playAudio: false);
            yield return null;
            Assert.IsTrue(experience.IsInspectionOpen, "Evidence inspection modal must open on clue inspection.");
            Assert.AreEqual(1, experience.Journal.DiscoveredCount);

            experience.CloseInspection();
            yield return null;
            Assert.IsFalse(experience.IsInspectionOpen);

            experience.InspectClueById("ev_transom_fibers", playAudio: false);
            yield return null;
            Assert.AreEqual(2, experience.Journal.DiscoveredCount);
            Assert.AreEqual(1, experience.Journal.DeductionCount, "Examining linked transom & deadbolt clues must synthesize Lead A deduction.");
            Assert.IsTrue(experience.Journal.HasUnlockedDeduction("ded_locked_from_outside"));

            // Test Journal & Deduction Board toggle
            experience.CloseInspection();
            experience.SetJournalOpen(true);
            yield return null;
            Assert.IsTrue(experience.IsJournalOpen, "Case Journal & Deduction Board must open cleanly in Play Mode.");
            experience.SetJournalOpen(false);
            yield return null;
            Assert.IsFalse(experience.IsJournalOpen);

            // Test live Archival Suspect List & Dossier UI + clue-driven contradiction status transition
            Assert.IsNotNull(experience.SuspectDossier, "LockedAnnex must have a wired SuspectDossierPanelController.");
            experience.InspectClueById("ev_carbon_punch", playAudio: false);
            experience.CloseInspection();
            experience.SetSuspectsOpen(true);
            yield return null;
            Assert.IsTrue(experience.IsSuspectsOpen, "Archival Suspect Dossier overlay must open cleanly in Play Mode.");
            experience.SuspectDossier.SelectSuspectById("char_hollis");
            experience.SuspectDossier.SelectTab(VeritasMortis.Investigation.Suspects.SuspectDossierPanelController.DossierTab.StatementsAndContradictions);
            yield return null;
            var hollisSnap = experience.SuspectService.EvaluateSuspect("char_hollis", experience.Journal.DiscoveredClueIds);
            Assert.AreEqual(VeritasMortis.Investigation.Suspects.SuspectStatus.ContradictionFound, hollisSnap.CurrentStatus);
            experience.SetSuspectsOpen(false);
            yield return null;
            Assert.IsFalse(experience.IsSuspectsOpen);
        }

        [UnityTest]
        public IEnumerator CaseSelectionScene_LoadsCleanlyInPlayModeWithZeroMissingCamera()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync("CaseSelection", LoadSceneMode.Single);
            Assert.IsNotNull(load, "CaseSelection must be registered in Build Settings.");
            while (!load.isDone)
            {
                yield return null;
            }

            yield return null;

            Camera mainCam = Camera.main;
            Assert.IsNotNull(mainCam, "CaseSelection Main Camera must be active in Play Mode.");
            Assert.IsFalse(mainCam.orthographic, "CaseSelection must render as 3D Case Archive.");
            Assert.GreaterOrEqual(Object.FindObjectsOfType<MeshRenderer>().Length, 40, "Case Archive 3D room meshes must be loaded.");
        }
    }
}
