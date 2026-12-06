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

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }
    }
}
