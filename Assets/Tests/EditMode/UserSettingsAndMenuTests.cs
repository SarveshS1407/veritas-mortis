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

                // Corrupt or non-playable historical case should not enable Continue.
                File.WriteAllText(savePath, "{\"schemaVersion\":1,\"caseId\":\"case_04_marsh_ledger_closed\"}");
                controller.RefreshSaveAvailability();
                Assert.IsFalse(controller.HasValidSave);

                // Valid Case 02 save enables Continue.
                File.WriteAllText(savePath, "{\"schemaVersion\":1,\"caseId\":\"case_02_sealed\"}");
                controller.RefreshSaveAvailability();
                Assert.IsTrue(controller.HasValidSave);
                Assert.AreEqual("case_02_sealed", controller.ContinueCaseId);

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

        [Test]
        public void MainMenuScene_UsesApprovedEditorialFontsAndNoLegacyRuntimeFont()
        {
            var previousScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
            try
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
                var canvas = GameObject.Find("MainMenuCanvas")?.GetComponent<Canvas>();
                Assert.IsNotNull(canvas);

                var titleText = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/HeaderGroup/TitleText")?.GetComponent<UnityEngine.UI.Text>();
                var eyebrowText = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/HeaderGroup/ClassificationText")?.GetComponent<UnityEngine.UI.Text>();
                var taglineText = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/HeaderGroup/TaglineText")?.GetComponent<UnityEngine.UI.Text>();
                var caseBodyText = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_CaseFile/CaseFileBodyText")?.GetComponent<UnityEngine.UI.Text>();
                var footerText = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/FooterText")?.GetComponent<UnityEngine.UI.Text>();

                Assert.IsNotNull(titleText);
                Assert.IsNotNull(eyebrowText);
                Assert.IsNotNull(taglineText);
                Assert.IsNotNull(caseBodyText);
                Assert.IsNotNull(footerText);

                Assert.AreEqual("EBGaramond-SemiBold", titleText.font.name);
                Assert.AreEqual("IBMPlexMono-Medium", eyebrowText.font.name);
                Assert.AreEqual("EBGaramond-Italic", taglineText.font.name);
                Assert.AreEqual("IBMPlexSans-Regular", caseBodyText.font.name);
                Assert.AreEqual("IBMPlexMono-Regular", footerText.font.name);

                foreach (var txt in canvas.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                {
                    if (!txt.gameObject.activeSelf && txt.name == "MenuPromptText")
                    {
                        continue;
                    }

                    Assert.IsNotNull(txt.font, $"Missing font on {txt.name}");
                    Assert.AreNotEqual("LegacyRuntime", txt.font.name, $"LegacyRuntime font still assigned on {txt.name}");
                    Assert.AreNotEqual("Arial", txt.font.name, $"Arial font still assigned on {txt.name}");
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScene))
                {
                    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(previousScene, UnityEditor.SceneManagement.OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void MainMenuScene_ContinueDisplaysNoSaveTagAndSkipsKeyboardNavigationWithoutSave()
        {
            var previousScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
            try
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
                var menu = UnityEngine.Object.FindObjectOfType<MainMenuController>();
                Assert.IsNotNull(menu);

                var newBtn = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_NewInvestigation")?.GetComponent<UnityEngine.UI.Button>();
                var continueBtn = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_Continue")?.GetComponent<UnityEngine.UI.Button>();
                var caseBtn = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_CaseFiles")?.GetComponent<UnityEngine.UI.Button>();
                var statusTag = GameObject.Find("MainMenuCanvas/MainMenuPanel/ContentColumn/PagesContainer/Page_Menu/Btn_Continue/StatusTag")?.GetComponent<UnityEngine.UI.Text>();

                Assert.IsNotNull(newBtn);
                Assert.IsNotNull(continueBtn);
                Assert.IsNotNull(caseBtn);
                Assert.IsNotNull(statusTag);

                var tempSave = Path.Combine(tempDir, "save_nav_check.json");
                menu.ConfigureSavePath(tempSave);
                Assert.IsFalse(continueBtn.interactable);
                Assert.IsTrue(statusTag.gameObject.activeSelf);
                Assert.AreEqual("NO SAVE ON FILE", statusTag.text);
                Assert.AreEqual(UnityEngine.UI.Navigation.Mode.None, continueBtn.navigation.mode);
                Assert.AreEqual(caseBtn, newBtn.navigation.selectOnDown);

                File.WriteAllText(tempSave, "{\"schemaVersion\":1,\"caseId\":\"case_01_locked_annex\"}");
                menu.RefreshSaveAvailability();
                Assert.IsTrue(continueBtn.interactable);
                Assert.IsFalse(statusTag.gameObject.activeSelf);
                Assert.AreEqual(UnityEngine.UI.Navigation.Mode.Explicit, continueBtn.navigation.mode);
                Assert.AreEqual(continueBtn, newBtn.navigation.selectOnDown);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScene))
                {
                    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(previousScene, UnityEditor.SceneManagement.OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void EditorialTextTracking_PreservesCenterAnchorAndFallsBackOnRichOrWrappedText()
        {
            var font = UnityEditor.AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/EBGaramond-Medium.ttf");
            Assert.IsNotNull(font);

            var root = new GameObject("TestTrackingCanvas");
            try
            {
                root.AddComponent<Canvas>();
                var child = new GameObject("Sample");
                child.transform.SetParent(root.transform, false);
                var rt = child.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(400f, 120f);

                var text = child.AddComponent<UnityEngine.UI.Text>();
                text.font = font;
                text.fontSize = 20;
                text.alignment = TextAnchor.MiddleCenter;
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.supportRichText = false;
                text.text = "VERITAS MORTIS";

                var tracking = child.AddComponent<EditorialTextTracking>();
                tracking.TrackingPixels = 4f;

                var gen = text.cachedTextGenerator;
                gen.Populate(text.text, text.GetGenerationSettings(rt.rect.size));
                Assert.GreaterOrEqual(gen.vertexCount, 8);

                using (var vh = new UnityEngine.UI.VertexHelper())
                {
                    float baseMin = float.MaxValue;
                    float baseMax = float.MinValue;
                    for (int i = 0; i < gen.verts.Count; i++)
                    {
                        baseMin = Mathf.Min(baseMin, gen.verts[i].position.x);
                        baseMax = Mathf.Max(baseMax, gen.verts[i].position.x);
                        vh.AddVert(gen.verts[i]);
                        if ((i % 4) == 3)
                        {
                            int b = i - 3;
                            vh.AddTriangle(b, b + 1, b + 2);
                            vh.AddTriangle(b + 2, b + 3, b);
                        }
                    }

                    tracking.ModifyMesh(vh);
                    var tracked = new System.Collections.Generic.List<UIVertex>();
                    vh.GetUIVertexStream(tracked);
                    float trkMin = float.MaxValue;
                    float trkMax = float.MinValue;
                    for (int i = 0; i < tracked.Count; i++)
                    {
                        trkMin = Mathf.Min(trkMin, tracked[i].position.x);
                        trkMax = Mathf.Max(trkMax, tracked[i].position.x);
                    }

                    Assert.Greater(trkMax - trkMin, baseMax - baseMin + 10f);
                    Assert.AreEqual((baseMin + baseMax) * 0.5f, (trkMin + trkMax) * 0.5f, 0.05f);
                }

                // Rich text must safely fall back with zero distortion
                text.supportRichText = true;
                gen.Populate("<b>CASE</b> 01", text.GetGenerationSettings(rt.rect.size));
                using (var vhRich = new UnityEngine.UI.VertexHelper())
                {
                    float richBaseMax = float.MinValue;
                    for (int i = 0; i < gen.verts.Count; i++)
                    {
                        richBaseMax = Mathf.Max(richBaseMax, gen.verts[i].position.x);
                        vhRich.AddVert(gen.verts[i]);
                        if ((i % 4) == 3)
                        {
                            int b = i - 3;
                            vhRich.AddTriangle(b, b + 1, b + 2);
                            vhRich.AddTriangle(b + 2, b + 3, b);
                        }
                    }

                    tracking.ModifyMesh(vhRich);
                    var richOut = new System.Collections.Generic.List<UIVertex>();
                    vhRich.GetUIVertexStream(richOut);
                    float richAfterMax = float.MinValue;
                    for (int i = 0; i < richOut.Count; i++)
                    {
                        richAfterMax = Mathf.Max(richAfterMax, richOut[i].position.x);
                    }

                    Assert.AreEqual(richBaseMax, richAfterMax, 0.001f);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }
    }
}
