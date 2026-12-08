using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using VeritasMortis.Persistence;
using VeritasMortis.UI;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class UserSettingsAndMenuTests
    {
        private string tempDir;
        private string tempSettingsPath;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), "VeritasMortisTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            tempSettingsPath = Path.Combine(tempDir, "user_settings.json");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }

        [Test]
        public void Load_ReturnsDefaults_WhenFileIsMissing()
        {
            var data = UserSettingsService.Load(tempSettingsPath);

            Assert.AreEqual(UserSettingsData.CurrentSchemaVersion, data.schemaVersion);
            Assert.IsFalse(data.reducedMotion);
            Assert.AreEqual(UserSettingsData.ContrastStandard, data.contrastMode);
        }

        [Test]
        public void SaveAndLoad_RoundTripsSettingsAcrossSessions()
        {
            var saved = new UserSettingsData
            {
                schemaVersion = UserSettingsData.CurrentSchemaVersion,
                reducedMotion = true,
                contrastMode = UserSettingsData.ContrastHigh
            };

            Assert.IsTrue(UserSettingsService.Save(saved, tempSettingsPath));
            Assert.IsTrue(File.Exists(tempSettingsPath));

            var reloaded = UserSettingsService.Load(tempSettingsPath);
            Assert.AreEqual(UserSettingsData.CurrentSchemaVersion, reloaded.schemaVersion);
            Assert.IsTrue(reloaded.reducedMotion);
            Assert.AreEqual(UserSettingsData.ContrastHigh, reloaded.contrastMode);
        }

        [Test]
        public void Load_FallsBackToDefaults_WhenJsonIsCorrupt()
        {
            File.WriteAllText(tempSettingsPath, "{not valid json");
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Failed to parse settings"));

            var data = UserSettingsService.Load(tempSettingsPath);

            Assert.IsFalse(data.reducedMotion);
            Assert.AreEqual(UserSettingsData.ContrastStandard, data.contrastMode);
        }

        [Test]
        public void Save_ClampsOutOfRangeContrastMode()
        {
            var data = new UserSettingsData
            {
                schemaVersion = 0,
                reducedMotion = false,
                contrastMode = 99
            };

            Assert.IsTrue(UserSettingsService.Save(data, tempSettingsPath));
            var reloaded = UserSettingsService.Load(tempSettingsPath);

            Assert.AreEqual(UserSettingsData.CurrentSchemaVersion, reloaded.schemaVersion);
            Assert.AreEqual(UserSettingsData.ContrastHigh, reloaded.contrastMode);
        }

        [Test]
        public void VisualProfile_HighContrastIncreasesTextToBackdropSeparation()
        {
            var standard = MainMenuVisualProfile.ForContrastMode(UserSettingsData.ContrastStandard);
            var high = MainMenuVisualProfile.ForContrastMode(UserSettingsData.ContrastHigh);

            float standardDelta = Luminance(standard.BodyColor) - Luminance(standard.PanelColor);
            float highDelta = Luminance(high.BodyColor) - Luminance(high.PanelColor);

            Assert.Greater(highDelta, standardDelta);
            Assert.Greater(Luminance(high.TitleColor), Luminance(standard.TitleColor));
        }

        [Test]
        public void VisualProfile_ReducedMotionFreezesAlphaOverTime()
        {
            float baseAlpha = 0.14f;
            float reducedT0 = MainMenuVisualProfile.EvaluateGlowAlpha(true, 0.2f, baseAlpha);
            float reducedT1 = MainMenuVisualProfile.EvaluateGlowAlpha(true, 1.8f, baseAlpha);
            Assert.AreEqual(baseAlpha, reducedT0, 0.0001f);
            Assert.AreEqual(reducedT0, reducedT1, 0.0001f);

            float borderT0 = MainMenuVisualProfile.EvaluateBorderAlpha(true, 0.2f);
            float borderT1 = MainMenuVisualProfile.EvaluateBorderAlpha(true, 2.5f);
            Assert.AreEqual(1f, borderT0, 0.0001f);
            Assert.AreEqual(borderT0, borderT1, 0.0001f);

            float motionT0 = MainMenuVisualProfile.EvaluateGlowAlpha(false, 0.0f, baseAlpha);
            float motionT1 = MainMenuVisualProfile.EvaluateGlowAlpha(false, 1.3f, baseAlpha);
            Assert.AreNotEqual(motionT0, motionT1);
        }

        [Test]
        public void MainMenuController_PersistsSettingsAndNavigatesPages()
        {
            var host = new GameObject("TestMainMenu");
            try
            {
                var controller = host.AddComponent<MainMenuController>();
                controller.ConfigureSettingsPath(tempSettingsPath);

                Assert.AreEqual(MainMenuController.MenuPage.Menu, controller.CurrentScreen);
                Assert.IsFalse(controller.ReducedMotion);
                Assert.AreEqual(UserSettingsData.ContrastStandard, controller.ContrastMode);

                controller.NavigateTo(MainMenuController.MenuPage.CaseFile);
                Assert.AreEqual(MainMenuController.MenuPage.CaseFile, controller.CurrentScreen);

                controller.NavigateTo(MainMenuController.MenuPage.Settings);
                controller.SetReducedMotion(true);
                controller.SetContrastMode(UserSettingsData.ContrastHigh);

                controller.NavigateTo(MainMenuController.MenuPage.Credits);
                Assert.AreEqual(MainMenuController.MenuPage.Credits, controller.CurrentScreen);

                var hostReloaded = new GameObject("TestMainMenuReloaded");
                try
                {
                    var reloadedController = hostReloaded.AddComponent<MainMenuController>();
                    reloadedController.ConfigureSettingsPath(tempSettingsPath);

                    Assert.IsTrue(reloadedController.ReducedMotion);
                    Assert.AreEqual(UserSettingsData.ContrastHigh, reloadedController.ContrastMode);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(hostReloaded);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void MainMenuController_ContinueOnlyEnabledWhenValidSaveExists()
        {
            var savePath = Path.Combine(tempDir, "save_case01.json");
            var host = new GameObject("TestMainMenuContinue");
            try
            {
                var controller = host.AddComponent<MainMenuController>();
                controller.ConfigureSettingsPath(tempSettingsPath);
                controller.ConfigureSavePath(savePath);

                Assert.IsFalse(controller.HasValidSave);
                Assert.IsEmpty(controller.ContinueCaseId);

                // Corrupt or locked case should not enable Continue.
                File.WriteAllText(savePath, "{\"schemaVersion\":1,\"caseId\":\"case_02_sealed\"}");
                controller.RefreshSaveAvailability();
                Assert.IsFalse(controller.HasValidSave);

                // Valid Case 01 save enables Continue.
                File.WriteAllText(savePath, "{\"schemaVersion\":1,\"caseId\":\"case_01_locked_annex\"}");
                controller.RefreshSaveAvailability();
                Assert.IsTrue(controller.HasValidSave);
                Assert.AreEqual("case_01_locked_annex", controller.ContinueCaseId);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void VisualProfile_AmbientDriftAndPageFadeRespectReducedMotion()
        {
            float staticDrift0 = MainMenuVisualProfile.EvaluateAmbientDrift(true, 0f, 0.2f, 0.35f);
            float staticDrift1 = MainMenuVisualProfile.EvaluateAmbientDrift(true, 12.5f, 0.2f, 0.35f);
            Assert.AreEqual(0.35f, staticDrift0, 0.0001f);
            Assert.AreEqual(staticDrift0, staticDrift1, 0.0001f);

            float fadeReduced = MainMenuVisualProfile.EvaluatePageFadeAlpha(true, 0.01f, 0.18f);
            Assert.AreEqual(1f, fadeReduced, 0.0001f);

            float fadeAnimated = MainMenuVisualProfile.EvaluatePageFadeAlpha(false, 0.09f, 0.18f);
            Assert.AreEqual(0.5f, fadeAnimated, 0.0001f);
        }

        [Test]
        public void MainMenuScene_Has3DOfficePerspectiveCameraAndInspectableUgUI()
        {
            var previousScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
                Assert.IsTrue(scene.IsValid());

                var cam = Camera.main;
                Assert.IsNotNull(cam);
                Assert.IsFalse(cam.orthographic, "MainMenu camera must be perspective for 2.5D depth.");

                var office = GameObject.Find("OfficeEnvironment");
                Assert.IsNotNull(office);
                var meshes = office.GetComponentsInChildren<MeshRenderer>(true);
                Assert.GreaterOrEqual(meshes.Length, 25, "MainMenu should contain genuine 3D detective office geometry.");
                Assert.IsNotNull(office.GetComponent<MainMenuAtmosphereController>());

                var canvas = GameObject.Find("MainMenuCanvas")?.GetComponent<Canvas>();
                Assert.IsNotNull(canvas);
                Assert.IsNotNull(canvas.GetComponent<UnityEngine.UI.CanvasScaler>());
                Assert.IsNotNull(UnityEngine.Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>());

                var menu = UnityEngine.Object.FindObjectOfType<MainMenuController>();
                Assert.IsNotNull(menu);
                Assert.IsNotNull(GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_NewInvestigation")?.GetComponent<UnityEngine.UI.Button>());
                var continueBtn = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_Continue")?.GetComponent<UnityEngine.UI.Button>();
                Assert.IsNotNull(continueBtn);

                var tempSave = Path.Combine(tempDir, "save_case01.json");
                menu.ConfigureSavePath(tempSave);
                Assert.IsFalse(menu.HasValidSave);
                Assert.IsFalse(continueBtn.interactable);

                File.WriteAllText(tempSave, "{\"schemaVersion\":1,\"caseId\":\"case_01_locked_annex\"}");
                menu.RefreshSaveAvailability();
                Assert.IsTrue(menu.HasValidSave);
                Assert.IsTrue(continueBtn.interactable);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScene))
                {
                    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(previousScene, UnityEditor.SceneManagement.OpenSceneMode.Single);
                }
            }
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }
    }
}
