using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Investigation;
using VeritasMortis.Investigation.Case01;
using VeritasMortis.Investigation.Interaction;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Regression & structural verification suite for Part 2: Playable 3D Locked Annex
    /// (Assets/Scenes/Investigation_01_LockedAnnex.unity) and Case 01 forensic investigation systems.
    /// </summary>
    public sealed class LockedAnnexInvestigationTests
    {
        private const string LockedAnnexScenePath = "Assets/Scenes/Investigation_01_LockedAnnex.unity";

        [Test]
        public void EvidenceCatalog_HasTenCanonicalCluesEightCoreTwoRedHerringsAndValidDeductions()
        {
            var clues = LockedAnnexEvidenceCatalog.AllEvidence;
            var deductions = LockedAnnexEvidenceCatalog.AllDeductions;

            Assert.AreEqual(10, clues.Count, "Case 01 must define exactly 10 canonical evidence clues.");
            Assert.AreEqual(3, deductions.Count, "Case 01 must define exactly 3 canonical deductions.");

            int coreCount = 0;
            int redHerringCount = 0;
            var uniqueIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in clues)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.clueId));
                Assert.IsTrue(uniqueIds.Add(c.clueId), $"Duplicate clueId: {c.clueId}");
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.title));
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.shortSummary));
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.inspectionDetail));
                if (c.isRedHerring) redHerringCount++;
                else coreCount++;
            }

            Assert.AreEqual(8, coreCount, "Case 01 must have 8 core clues.");
            Assert.AreEqual(2, redHerringCount, "Case 01 must have 2 red herrings.");

            foreach (var d in deductions)
            {
                Assert.IsTrue(LockedAnnexEvidenceCatalog.TryGetEvidence(d.clueA, out _), $"Deduction {d.deductionId} references unknown clueA '{d.clueA}'.");
                Assert.IsTrue(LockedAnnexEvidenceCatalog.TryGetEvidence(d.clueB, out _), $"Deduction {d.deductionId} references unknown clueB '{d.clueB}'.");
                Assert.AreNotEqual(d.clueA, d.clueB);
            }
        }

        [Test]
        public void JournalState_SynthesizesAllThreeDeductionsAndEvaluatesAccusationTiers()
        {
            var journal = new LockedAnnexJournalState();
            int discoveryEvents = 0;
            int deductionEvents = 0;
            journal.OnClueDiscovered += _ => discoveryEvents++;
            journal.OnDeductionUnlocked += _ => deductionEvents++;

            // Examine Lead A pair -> unlocks ded_locked_from_outside
            Assert.IsTrue(journal.RecordClueExamined("ev_deadbolt_dust", out _, out var d1));
            Assert.IsNull(d1);
            Assert.IsTrue(journal.RecordClueExamined("ev_transom_fibers", out _, out var d2));
            Assert.IsNotNull(d2);
            Assert.AreEqual("ded_locked_from_outside", d2.deductionId);

            // Re-examining same clue is idempotent
            Assert.IsTrue(journal.RecordClueExamined("ev_deadbolt_dust", out _, out var dDup));
            Assert.IsNull(dDup);
            Assert.AreEqual(2, journal.DiscoveredCount);
            Assert.AreEqual(2, discoveryEvents);

            // With only 1 deduction, even correct culprit/method/motive yields Outcome B (partial)
            string partial = journal.EvaluateAccusationOutcome("char_hollis", "locked_via_transom", "coverup_1987_ledger");
            Assert.That(partial, Does.Contain("OUTCOME B"));

            // Examine Lead B pair -> unlocks ded_coverup_motive (now 2 deductions -> Outcome A!)
            Assert.IsTrue(journal.RecordClueExamined("ev_hinge_oil", out _, out _));
            Assert.IsTrue(journal.RecordClueExamined("ev_1987_ledger", out _, out var d3));
            Assert.IsNotNull(d3);
            Assert.AreEqual("ded_coverup_motive", d3.deductionId);

            // Examine Lead C pair -> unlocks ded_hollis_opportunity
            Assert.IsTrue(journal.RecordClueExamined("ev_carbon_punch", out _, out _));
            Assert.IsTrue(journal.RecordClueExamined("ev_stamp_weight", out _, out var d4));
            Assert.IsNotNull(d4);
            Assert.AreEqual("ded_hollis_opportunity", d4.deductionId);
            Assert.AreEqual(3, journal.DeductionCount);
            Assert.AreEqual(3, deductionEvents);

            string fullTruth = journal.EvaluateAccusationOutcome("char_hollis", "locked_via_transom", "coverup_1987_ledger");
            Assert.That(fullTruth, Does.Contain("OUTCOME A"));

            string wrongAccusation = journal.EvaluateAccusationOutcome("char_marrow", "locked_via_transom", "coverup_1987_ledger");
            Assert.That(wrongAccusation, Does.Contain("OUTCOME C"));
        }

        [Test]
        public void DoorController_HonorsReducedMotionAndBlockingColliderToggle()
        {
            var doorGo = new GameObject("TestHeavyOakDoor");
            var box = doorGo.AddComponent<BoxCollider>();
            try
            {
                var ctrl = doorGo.AddComponent<LockedAnnexDoorController>();
                ctrl.Configure(box, 88f);
                ctrl.SetReducedMotion(true);

                Assert.IsFalse(ctrl.IsOpen);
                Assert.IsTrue(box.enabled);

                Assert.IsTrue(ctrl.ToggleDoor());
                Assert.IsTrue(ctrl.IsOpen);
                Assert.AreEqual(1f, ctrl.OpenAmount, 0.001f, "Reduced Motion must snap door open immediately.");
                Assert.IsFalse(box.enabled, "Blocking collider must disable when Annex B-04 door opens.");
                Assert.AreEqual(88f, doorGo.transform.localEulerAngles.y, 0.5f);

                Assert.IsFalse(ctrl.ToggleDoor());
                Assert.IsFalse(ctrl.IsOpen);
                Assert.AreEqual(0f, ctrl.OpenAmount, 0.001f);
                Assert.IsTrue(box.enabled, "Blocking collider must re-enable when Annex B-04 door closes.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(doorGo);
            }
        }

        [Test]
        public void LockedAnnexScene_IsReal3DEnvironmentWithAllTenCluesZeroSpritesAndWithinLightBudget()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                Assert.IsTrue(File.Exists(Path.GetFullPath(LockedAnnexScenePath)), "Locked Annex scene missing.");
                var scene = EditorSceneManager.OpenScene(LockedAnnexScenePath, OpenSceneMode.Single);

                int spriteRenderers = 0;
                int meshRenderers = 0;
                int activeShadowLights = 0;
                int legacyFonts = 0;
                var foundClueIds = new HashSet<string>(StringComparer.Ordinal);
                bool hasDoorProp = false;

                foreach (var root in scene.GetRootGameObjects())
                {
                    spriteRenderers += root.GetComponentsInChildren<SpriteRenderer>(true).Length;
                    meshRenderers += root.GetComponentsInChildren<MeshRenderer>(true).Length;

                    foreach (var light in root.GetComponentsInChildren<Light>(true))
                    {
                        if (light.gameObject.activeInHierarchy && light.enabled && light.shadows != LightShadows.None)
                        {
                            activeShadowLights++;
                        }
                    }

                    foreach (var txt in root.GetComponentsInChildren<Text>(true))
                    {
                        if (txt.font == null || txt.font.name.IndexOf("Arial", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            txt.font.name.IndexOf("LegacyRuntime", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            legacyFonts++;
                        }
                    }

                    foreach (var prop in root.GetComponentsInChildren<InteractableProp>(true))
                    {
                        if (string.Equals(prop.PropId, "door_annex_b04", StringComparison.Ordinal))
                        {
                            hasDoorProp = true;
                        }
                        else if (!string.IsNullOrWhiteSpace(prop.PropId))
                        {
                            foundClueIds.Add(prop.PropId);
                        }
                    }
                }

                Assert.AreEqual(0, spriteRenderers, "2D top-down SpriteRenderer floor-plan must be completely replaced by 3D geometry.");
                Assert.GreaterOrEqual(meshRenderers, 100, "3D Locked Annex must contain rich 3D mesh architecture and props.");
                Assert.LessOrEqual(activeShadowLights, 2, "Locked Annex must respect <= 2 active real-time shadow lights.");
                Assert.AreEqual(0, legacyFonts, "Locked Annex UI must use verified OFL typography with zero Arial/LegacyRuntime fonts.");
                Assert.IsTrue(hasDoorProp, "Heavy Oak Door interactable prop ('door_annex_b04') must exist.");

                foreach (var clue in LockedAnnexEvidenceCatalog.AllEvidence)
                {
                    Assert.IsTrue(foundClueIds.Contains(clue.clueId), $"Scene missing InteractableProp for canonical clue '{clue.clueId}'.");
                }

                // Required runtime controllers present
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<ExplorationPlayerController>(true));
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<InteractionDetector>(true));
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<LockedAnnexExperienceController>(true));
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<LockedAnnexDoorController>(true));
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<LockedAnnexAudioController>(true));
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScene) && File.Exists(Path.GetFullPath(prevScene)))
                {
                    EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
                }
            }
        }
    }
}
