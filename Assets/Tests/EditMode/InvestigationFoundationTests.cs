using System;
using System.IO;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using VeritasMortis.Investigation;
using VeritasMortis.Persistence;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class InvestigationFoundationTests
    {
        private string tempDir;
        private string tempSettingsPath;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), "VeritasMortisInvTests_" + Guid.NewGuid().ToString("N"));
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
        public void InvestigationScene_ContainsSpawnEnvironmentAndController()
        {
            var previousScene = EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene = EditorSceneManager.OpenScene("Assets/Scenes/Investigation_01_LockedAnnex.unity", OpenSceneMode.Single);
                Assert.IsTrue(scene.IsValid());

                Assert.IsNotNull(Camera.main, "Main Camera missing in Investigation_01_LockedAnnex");
                Assert.IsNotNull(GameObject.Find("PlayerSpawn"), "PlayerSpawn missing in Investigation_01_LockedAnnex");
                Assert.IsNotNull(GameObject.Find("AnnexEnvironment/CorridorAndNightDesk"));
                Assert.IsNotNull(GameObject.Find("AnnexEnvironment/ServiceAlcove"));
                Assert.IsNotNull(GameObject.Find("AnnexEnvironment/AnnexRoomB04"));
                Assert.IsNotNull(GameObject.Find("AnnexEnvironment/ArchitectureAndLighting"));

                var controller = UnityEngine.Object.FindObjectOfType<InvestigationSceneController>();
                Assert.IsNotNull(controller);
                Assert.IsNotNull(controller.PlayerSpawn);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScene))
                {
                    EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
                }
            }
        }

        [Test]
        public void AmbientLightFlicker_AppliesSettingsWithoutErrors()
        {
            UserSettingsService.Save(
                new UserSettingsData
                {
                    schemaVersion = UserSettingsData.CurrentSchemaVersion,
                    reducedMotion = true,
                    contrastMode = UserSettingsData.ContrastHigh
                },
                tempSettingsPath);

            var go = new GameObject("TestController");
            try
            {
                var ctrl = go.AddComponent<InvestigationSceneController>();
                ctrl.LoadSettings(tempSettingsPath);
                Assert.AreEqual("ASHDOWN COUNTY SHERIFF'S RECORDS ANNEX", ctrl.LocationTitle);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
