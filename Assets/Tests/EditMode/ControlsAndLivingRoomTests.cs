using System;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Core.Input;
using VeritasMortis.Investigation;
using VeritasMortis.Investigation.Interaction;
using VeritasMortis.Persistence;
using VeritasMortis.UI;

namespace VeritasMortis.Tests.EditMode
{
    /// <summary>
    /// Pre-Case Production automated regression tests for centralized Controls/Input rebinding,
    /// UserSettings v2 backward compatibility, modular InteractionDetector/InteractableProp,
    /// FireplaceFlickerController, and Living Room / Fireplace Room scene integration.
    /// </summary>
    public sealed class ControlsAndLivingRoomTests
    {
        [Test]
        public void VeritasInputService_RebindsWithConflictSwapPersistsAndResetsCleanly()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasInputTests_" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(dir, "user_settings.json");
            try
            {
                var svc = new VeritasInputService(path);
                Assert.AreEqual(KeyCode.E, svc.GetBinding(VeritasInputAction.Interact));
                Assert.AreEqual(KeyCode.F, svc.GetBinding(VeritasInputAction.Inspect));
                Assert.IsTrue(svc.HasNoBindingConflicts());

                // Conflict swap: binding Interact to F must automatically move Inspect to E!
                Assert.IsTrue(svc.TryRebind(VeritasInputAction.Interact, KeyCode.F, persist: true));
                Assert.AreEqual(KeyCode.F, svc.GetBinding(VeritasInputAction.Interact));
                Assert.AreEqual(KeyCode.E, svc.GetBinding(VeritasInputAction.Inspect));
                Assert.IsTrue(svc.HasNoBindingConflicts(), "Automatic conflict swap must preserve unique bindings.");

                svc.SetMouseSensitivity(2.2f, persist: true);
                svc.SetInvertY(true, persist: true);

                // Reload in fresh service instance to prove atomic disk persistence
                var reloaded = new VeritasInputService(path);
                Assert.AreEqual(KeyCode.F, reloaded.GetBinding(VeritasInputAction.Interact));
                Assert.AreEqual(KeyCode.E, reloaded.GetBinding(VeritasInputAction.Inspect));
                Assert.AreEqual(2.2f, reloaded.MouseSensitivity, 0.001f);
                Assert.IsTrue(reloaded.InvertY);

                // Reset back to defaults
                reloaded.ResetControlsToDefaults(persist: true);
                Assert.AreEqual(KeyCode.E, reloaded.GetBinding(VeritasInputAction.Interact));
                Assert.AreEqual(KeyCode.F, reloaded.GetBinding(VeritasInputAction.Inspect));
                Assert.AreEqual(UserSettingsData.DefaultMouseSensitivity, reloaded.MouseSensitivity, 0.001f);
                Assert.IsFalse(reloaded.InvertY);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void VeritasInputService_RejectsEscapeConflictAndGatesContexts()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasInputCtx_" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(dir, "user_settings.json");
            try
            {
                var svc = new VeritasInputService(path);
                Assert.IsFalse(svc.TryRebind(VeritasInputAction.Interact, KeyCode.Escape, persist: false),
                    "Escape must remain reserved for Pause/Back.");
                Assert.IsFalse(svc.TryRebind(VeritasInputAction.PrimaryAction, KeyCode.Q, persist: false),
                    "Non-rebindable mouse action must be rejected.");

                svc.SetContext(InputContext.UI);
                Assert.AreEqual(Vector2.zero, svc.GetMovementInput());
                Assert.AreEqual(Vector2.zero, svc.GetLookDelta());
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void UserSettingsData_UpgradesV1PayloadWithSafeDefaultControls()
        {
            string dir = Path.Combine(Path.GetTempPath(), "VeritasV1Upgrade_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "user_settings.json");
            try
            {
                // Legacy v1 JSON lacking all v2 control keys & sensitivity
                File.WriteAllText(path, "{\"schemaVersion\":1,\"reducedMotion\":true,\"contrastMode\":1,\"masterVolume\":0.6}");
                var loaded = UserSettingsService.Load(path);
                Assert.IsTrue(loaded.reducedMotion);
                Assert.AreEqual(1, loaded.contrastMode);
                Assert.AreEqual(0.6f, loaded.masterVolume, 0.001f);
                Assert.AreEqual(UserSettingsData.DefaultMouseSensitivity, loaded.mouseSensitivity, 0.001f);
                Assert.AreEqual((int)KeyCode.E, loaded.keyInteract);
                Assert.AreEqual((int)KeyCode.F, loaded.keyInspect);
                Assert.AreEqual((int)KeyCode.Tab, loaded.keyJournal);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void InteractablePropAndDetector_FocusesHighestPriorityPropAndTriggersInteract()
        {
            var camGo = new GameObject("TestInteractionCam");
            var propLow = new GameObject("TestPropLow");
            var propHigh = new GameObject("TestPropHigh");
            try
            {
                // Place test objects at Y=+500m so colliders in whichever scene is open in the Editor cannot occlude them
                Vector3 testOrigin = new Vector3(0f, 500f, 0f);
                camGo.transform.position = testOrigin;
                camGo.transform.forward = Vector3.forward;
                var cam = camGo.AddComponent<Camera>();
                var detector = camGo.AddComponent<InteractionDetector>();
                detector.Configure(cam, 4.0f, 0.12f);

                propLow.transform.position = testOrigin + new Vector3(0f, 0f, 1.8f);
                propLow.AddComponent<BoxCollider>().size = Vector3.one * 0.4f;
                var pLow = propLow.AddComponent<InteractableProp>();
                pLow.Configure("low", "Low Priority Prop", "EXAMINE", "Note", InteractableCategory.Furniture, 3.0f, 5);

                propHigh.transform.position = testOrigin + new Vector3(0f, 0f, 2.0f);
                propHigh.AddComponent<BoxCollider>().size = Vector3.one * 0.5f;
                var pHigh = propHigh.AddComponent<InteractableProp>();
                pHigh.Configure("high", "Half-Burned Letter", "INSPECT CLUE", "Clue", InteractableCategory.InvestigationClue, 3.0f, 30);

                Physics.SyncTransforms();
                IInteractable focused = detector.ScanNow();
                Assert.AreSame(pHigh, focused, "Detector must prioritize higher InteractionPriority within range.");
                Assert.IsTrue(pHigh.IsFocused);

                bool callbackFired = false;
                pHigh.OnInteracted += _ => callbackFired = true;
                Assert.IsTrue(detector.TryInteractWithFocused());
                Assert.IsTrue(callbackFired);
                Assert.AreEqual(1, pHigh.InteractionCount);

                // Safe cancellation via SetInteractionLocked
                detector.SetInteractionLocked(true);
                Assert.IsFalse(detector.HasFocus);
                Assert.IsFalse(pHigh.IsFocused);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(camGo);
                UnityEngine.Object.DestroyImmediate(propLow);
                UnityEngine.Object.DestroyImmediate(propHigh);
            }
        }

        [Test]
        public void FireplaceFlickerController_HonorsReducedMotion()
        {
            var go = new GameObject("TestFireLight");
            try
            {
                var l = go.AddComponent<Light>();
                l.type = LightType.Point;
                l.shadows = LightShadows.None;
                var ctrl = go.AddComponent<FireplaceFlickerController>();
                ctrl.Configure(l, 1.5f, 0.25f);
                ctrl.SetReducedMotion(true);
                Assert.IsTrue(ctrl.IsReducedMotion);
                Assert.AreEqual(1.5f, l.intensity, 0.001f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void LivingRoomScene_IntegratesTenInteractablesAudioFlickerArthurAndControlsInMainMenu()
        {
            string prev = EditorSceneManager.GetActiveScene().path;
            try
            {
                // 1. Verify Living Room / Fireplace Room integration
                EditorSceneManager.OpenScene("Assets/Scenes/Sandbox/Pilot_VictorianDetectiveStudy.unity", OpenSceneMode.Single);
                var props = UnityEngine.Object.FindObjectsOfType<InteractableProp>(true);
                Assert.GreaterOrEqual(props.Length, 10, "Living Room must have >= 10 InteractableProp storytelling hooks.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<FireplaceFlickerController>(true), "FireplaceFlickerController missing.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<LivingRoomAudioController>(true), "LivingRoomAudioController missing.");
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<ExplorationPlayerController>(true), "ExplorationPlayerController missing.");
                Assert.IsNotNull(GameObject.Find("LR_Fireplace_CharredLogsAndEmbers"), "Bespoke charred firewood GLB missing.");
                Assert.IsNotNull(GameObject.Find("LR_Window_VelvetCurtains"), "Bespoke velvet curtains GLB missing.");
                Assert.IsNotNull(GameObject.Find("LR_Prop_HalfBurnedLetter"), "Bespoke half-burned letter clue missing.");

                // 2. Verify Main Menu Settings Controls column wired cleanly (SettingsPage is inactive by default)
                EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
                var mm = UnityEngine.Object.FindObjectOfType<MainMenuController>(true);
                Assert.IsNotNull(mm);
                bool foundControlsCol = false;
                foreach (var t in UnityEngine.Object.FindObjectsOfType<Transform>(true))
                {
                    if (t.name == "ControlsSettingsColumn") { foundControlsCol = true; break; }
                }
                Assert.IsTrue(foundControlsCol, "MainMenu SettingsPage must contain ControlsSettingsColumn.");
            }
            finally
            {
                if (!string.IsNullOrEmpty(prev) && File.Exists(Path.GetFullPath(prev)))
                {
                    EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
                }
            }
        }
    }
}
