using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Core;
using VeritasMortis.UI.CaseArchive;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Comprehensive Stage 4 automated verification suite for The Case Archive (CaseSelection.unity):
    /// dossier data integrity, all 4 CaseStatus states, atomic CaseProgressService persistence,
    /// filtering/sorting, page/photo inspection, locked-case launch gating, Reduced Motion snapping,
    /// procedural audio lifecycle, and live scene/lighting/typography guardrails.
    /// </summary>
    public sealed class CaseArchiveTests
    {
        private const string CaseSelectionScenePath = "Assets/Scenes/CaseSelection.unity";

        [Test]
        public void CaseCatalog_HasUniqueIdsRichDossiersAndNoCase01Spoilers()
        {
            var cases = CaseCatalog.GetAllCases();
            Assert.GreaterOrEqual(cases.Count, 4, "CaseCatalog should expose at least 4 distinct archival cases.");

            var seenIds = new HashSet<string>();
            foreach (var c in cases)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.CaseId));
                Assert.IsTrue(seenIds.Add(c.CaseId), $"Duplicate CaseId found: {c.CaseId}");
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.Title));
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.Classification));
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.Summary));
                Assert.IsFalse(string.IsNullOrWhiteSpace(c.Circumstances));
                Assert.Greater(c.Documents.Count, 0, $"Case {c.CaseId} must have at least 1 document page.");
                Assert.Greater(c.Photographs.Count, 0, $"Case {c.CaseId} must have at least 1 evidence photograph.");
                Assert.Greater(c.EvidencePreviews.Count, 0, $"Case {c.CaseId} must have at least 1 evidence preview.");
            }

            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case01Id, out var c01));
            Assert.AreEqual(3, c01.Documents.Count);
            Assert.AreEqual(3, c01.Photographs.Count);
            Assert.IsFalse(c01.IsPrototypeDestination, "Case 01 now launches the reconstructed playable 3D Locked Annex crime scene.");
            StringAssert.Contains("3D CRIME SCENE", c01.DestinationStatusNotice);
            StringAssert.DoesNotContain("hollis", c01.Summary.ToLowerInvariant());
            StringAssert.DoesNotContain("twine", c01.Summary.ToLowerInvariant());
        }

        [Test]
        public void CaseCatalog_RepresentsAllThreePlayableAvailableCasesAndHistoricalCompletedCase()
        {
            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case01Id, out var c01));
            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case02Id, out var c02));
            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case03Id, out var c03));
            Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case04Id, out var c04));

            Assert.AreEqual(CaseStatus.Available, c01.DefaultStatus);
            Assert.AreEqual(CaseStatus.Available, c02.DefaultStatus);
            Assert.AreEqual(CaseStatus.Available, c03.DefaultStatus);
            Assert.AreEqual(CaseStatus.Completed, c04.DefaultStatus);

            Assert.AreEqual(GameScenes.Investigation01LockedAnnex, c01.TargetSceneName);
            Assert.AreEqual(GameScenes.Investigation02StJudeWardC, c02.TargetSceneName);
            Assert.AreEqual(GameScenes.Investigation03NorthParishBelfry, c03.TargetSceneName);
        }

        [Test]
        public void CaseProgressService_AtomicSaveRoundTripsAndPreservesCompletedStatusOnInspect()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasCaseProgressTest_" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(dir, "case_archive_progress.json");
            try
            {
                var store = new CaseProgressStoreData();
                CaseProgressService.SetCaseStatus(store, CaseCatalog.Case01Id, CaseStatus.InProgress, "Annex entry logged.");
                CaseProgressService.RecordDocumentInspected(store, CaseCatalog.Case01Id, "c01_doc_intake");
                CaseProgressService.RecordDocumentInspected(store, CaseCatalog.Case01Id, "c01_doc_intake"); // idempotent
                CaseProgressService.RecordPhotoInspected(store, CaseCatalog.Case01Id, "c01_photo_door");

                // Inspecting historical Case 04 must preserve its Completed default status (regression test for Iter 1 fix!)
                CaseProgressService.RecordDocumentInspected(store, CaseCatalog.Case04Id, "c04_doc_closure");

                Assert.IsTrue(CaseProgressService.Save(store, path));
                Assert.IsFalse(File.Exists(path + ".tmp"), "Atomic save must not leave .tmp artifacts behind.");

                var reloaded = CaseProgressService.Load(path);
                Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case01Id, out var c01));
                Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case04Id, out var c04));

                Assert.AreEqual(CaseStatus.InProgress, CaseProgressService.ResolveStatus(c01, reloaded));
                Assert.AreEqual(CaseStatus.Completed, CaseProgressService.ResolveStatus(c04, reloaded));

                var rec01 = CaseProgressService.FindRecord(reloaded, CaseCatalog.Case01Id);
                Assert.IsNotNull(rec01);
                Assert.AreEqual(1, rec01.inspectedDocumentCount);
                Assert.AreEqual(1, rec01.inspectedPhotoCount);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CaseProgressService_PromotesAvailableCaseToInProgressWhenValidSaveExists()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasSavePromoteTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string savePath = Path.Combine(dir, "save_case01.json");
            try
            {
                File.WriteAllText(savePath, "{\"schemaVersion\":1,\"caseId\":\"case_01_locked_annex\"}");
                Assert.IsTrue(CaseCatalog.TryGetCase(CaseCatalog.Case01Id, out var c01));

                var emptyStore = new CaseProgressStoreData();
                Assert.AreEqual(CaseStatus.InProgress, CaseProgressService.ResolveStatus(c01, emptyStore, savePath));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CaseStatusUtility_BlocksLockedLaunchAndAllowsPlayableLaunch()
        {
            Assert.IsFalse(CaseStatusUtility.CanLaunchCase(CaseStatus.Locked, GameScenes.Investigation01LockedAnnex, false));
            Assert.IsFalse(CaseStatusUtility.CanLaunchCase(CaseStatus.Locked, GameScenes.Investigation01LockedAnnex, true));
            Assert.IsFalse(CaseStatusUtility.CanLaunchCase(CaseStatus.Available, string.Empty, true));
            Assert.IsTrue(CaseStatusUtility.CanLaunchCase(CaseStatus.Available, GameScenes.Investigation01LockedAnnex, true));
            Assert.IsTrue(CaseStatusUtility.CanLaunchCase(CaseStatus.InProgress, GameScenes.Investigation01LockedAnnex, true));
        }

        [Test]
        public void CaseArchiveExperience_FiltersSortsAndRejectsLockedConfirmation()
        {
            var host = new GameObject("TestArchiveExperience");
            string dir = Path.Combine(Path.GetTempPath(), "VeritasExpTest_" + Guid.NewGuid().ToString("N"));
            string progPath = Path.Combine(dir, "progress.json");
            try
            {
                var ctrl = host.AddComponent<CaseArchiveExperienceController>();
                ctrl.LoadProgressAndCases(progPath);
                ctrl.SetFilterMode(CaseFilterMode.All);

                Assert.AreEqual(4, ctrl.VisibleCases.Count);

                // Filter Available -> Cases 01, 02, and 03 are all independently selectable!
                ctrl.SetFilterMode(CaseFilterMode.Available);
                Assert.AreEqual(3, ctrl.VisibleCases.Count);

                // Filter Completed -> Case 04 (historical closed case cannot be launched as active field deployment)
                ctrl.SetFilterMode(CaseFilterMode.Completed);
                Assert.AreEqual(1, ctrl.VisibleCases.Count);
                Assert.AreEqual(CaseCatalog.Case04Id, ctrl.ActiveCase.CaseId);
                Assert.IsFalse(ctrl.TryOpenConfirmation(instant: true), "Historical closed case without target scene must reject field launch.");

                // Sort by Classification & restore All
                ctrl.SetFilterMode(CaseFilterMode.All);
                ctrl.SetSortMode(CaseSortMode.Classification);
                Assert.AreEqual(4, ctrl.VisibleCases.Count);

                // Select Case 01, Case 02, and Case 03 -> confirmation allowed for all three!
                Assert.IsTrue(ctrl.SelectCaseById(CaseCatalog.Case02Id, openDrawer: true, playAudio: false));
                Assert.IsTrue(ctrl.TryOpenConfirmation(instant: true), "Available Case 02 confirmation must succeed.");
                ctrl.HandleBackAction();

                Assert.IsTrue(ctrl.SelectCaseById(CaseCatalog.Case03Id, openDrawer: true, playAudio: false));
                Assert.IsTrue(ctrl.TryOpenConfirmation(instant: true), "Available Case 03 confirmation must succeed.");
                ctrl.HandleBackAction();

                Assert.IsTrue(ctrl.SelectCaseById(CaseCatalog.Case01Id, openDrawer: true, playAudio: false));
                Assert.IsTrue(ctrl.TryOpenConfirmation(instant: true), "Available Case 01 confirmation must succeed.");

                // Page & photo stepping wraps cleanly
                ctrl.StepDocumentPage(1);
                Assert.AreEqual(1, ctrl.ActivePageIndex);
                ctrl.StepEvidencePhoto(1);
                Assert.AreEqual(1, ctrl.ActivePhotoIndex);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CaseArchiveDrawerAndFolder_HonorReducedMotionInstantSnap()
        {
            var drawerGo = new GameObject("TestDrawer");
            var folderGo = new GameObject("TestFolder");
            var coverGo = new GameObject("TestCoverPivot");
            coverGo.transform.SetParent(folderGo.transform, false);

            try
            {
                var drawer = drawerGo.AddComponent<CaseArchiveDrawer>();
                drawer.Configure(0, CaseCatalog.Case01Id, Vector3.forward, 0.34f);
                drawer.SetReducedMotion(true);
                drawer.SetOpen(true, instant: false);
                Assert.AreEqual(1f, drawer.OpenAmount, 0.001f);
                Assert.AreEqual(0.34f, drawerGo.transform.localPosition.z, 0.002f);

                var folder = folderGo.AddComponent<CaseArchiveFolder>();
                folder.Configure(coverGo.transform, null, null, null, Vector3.forward, -172f);
                folder.SetReducedMotion(true);
                folder.SetOpen(true, instant: false);
                Assert.AreEqual(1f, folder.OpenAmount, 0.001f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(drawerGo);
                UnityEngine.Object.DestroyImmediate(folderGo);
            }
        }

        [Test]
        public void CaseArchiveAudioController_InitializesAllProceduralClipsCleanly()
        {
            var go = new GameObject("TestArchiveAudio");
            try
            {
                var audio = go.AddComponent<CaseArchiveAudioController>();
                audio.InitializeIfNeeded();
                Assert.IsTrue(audio.IsInitialized);
                Assert.AreEqual(2, go.GetComponents<AudioSource>().Length);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void CaseSelectionScene_MeetsIntegrityLightingTypographyAndInteractiveAssetGuardrails()
        {
            string prevScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                Assert.IsTrue(File.Exists(Path.GetFullPath(CaseSelectionScenePath)));
                var scene = EditorSceneManager.OpenScene(CaseSelectionScenePath, OpenSceneMode.Single);

                int missingScripts = 0;
                int missingMaterials = 0;
                int activeShadowLights = 0;
                int badFonts = 0;

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    {
                        foreach (Component c in t.GetComponents<Component>())
                        {
                            if (c == null) missingScripts++;
                        }

                        var mr = t.GetComponent<MeshRenderer>();
                        if (mr != null)
                        {
                            foreach (Material m in mr.sharedMaterials)
                            {
                                if (m == null) missingMaterials++;
                            }
                        }

                        var l = t.GetComponent<Light>();
                        if (l != null && l.gameObject.activeInHierarchy && l.enabled && l.shadows != LightShadows.None)
                        {
                            activeShadowLights++;
                        }

                        var txt = t.GetComponent<Text>();
                        if (txt != null)
                        {
                            if (txt.font == null || txt.font.name.Contains("Arial") || txt.font.name.Contains("LegacyRuntime"))
                            {
                                badFonts++;
                            }
                        }
                    }
                }

                Assert.AreEqual(0, missingScripts, "CaseSelection.unity must have zero missing scripts.");
                Assert.AreEqual(0, missingMaterials, "CaseSelection.unity must have zero missing materials.");
                Assert.LessOrEqual(activeShadowLights, 2, "CaseSelection.unity must stay within 2 active real-time shadow lights.");
                Assert.AreEqual(0, badFonts, "CaseSelection.unity must use verified SIL OFL fonts only (no Arial/LegacyRuntime).");

                Assert.AreEqual(4, UnityEngine.Object.FindObjectsOfType<CaseArchiveDrawer>(true).Length, "Expected 4 interactive cabinet drawers.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<CaseArchiveFolder>(true), "Missing physical CaseArchiveFolder.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<CaseArchiveCameraController>(true), "Missing CaseArchiveCameraController.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<CaseArchiveAudioController>(true), "Missing CaseArchiveAudioController.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<CaseArchiveExperienceController>(true), "Missing CaseArchiveExperienceController.");

                // Verify all 11 runtime Resources document/photo textures resolve cleanly
                string[] requiredResources =
                {
                    "CaseArchive/tex_ca_doc_case01_p1",
                    "CaseArchive/tex_ca_doc_case01_p2",
                    "CaseArchive/tex_ca_doc_case01_p3",
                    "CaseArchive/tex_ca_doc_sealed",
                    "CaseArchive/tex_ca_doc_case04_p1",
                    "CaseArchive/tex_ca_doc_case04_p2",
                    "CaseArchive/tex_ca_photo_case01_door",
                    "CaseArchive/tex_ca_photo_case01_desk",
                    "CaseArchive/tex_ca_photo_case01_window",
                    "CaseArchive/tex_ca_photo_sealed",
                    "CaseArchive/tex_ca_photo_case04_mill"
                };

                foreach (string resKey in requiredResources)
                {
                    Assert.IsNotNull(Resources.Load<Texture2D>(resKey), $"Missing runtime archival texture in Resources: {resKey}");
                }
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
