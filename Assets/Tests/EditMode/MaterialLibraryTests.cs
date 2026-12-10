using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Editor.AssetPipeline;

namespace VeritasMortis.Tests.EditMode
{
    public sealed class MaterialLibraryTests
    {
        [Test]
        public void AllStandardAndTrimMaterials_ExistWithValidTexturesAndStandardShader()
        {
            foreach (var spec in VeritasMaterialLibraryBuilder.StandardSpecs)
            {
                string matPath = $"{VeritasMaterialLibraryBuilder.LibraryRoot}/{spec.Domain}/{spec.MaterialName}.mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                Assert.IsNotNull(mat, $"Missing material asset: {matPath}");
                Assert.AreEqual("Standard", mat.shader.name, $"Expected Standard shader on {spec.MaterialName}");
                Assert.IsTrue(mat.enableInstancing, $"GPU Instancing should be enabled on {spec.MaterialName}");
                Assert.IsNotNull(mat.GetTexture("_MainTex"), $"Missing _MainTex on {spec.MaterialName}");
                Assert.IsNotNull(mat.GetTexture("_BumpMap"), $"Missing _BumpMap on {spec.MaterialName}");
                Assert.IsNotNull(mat.GetTexture("_MetallicGlossMap"), $"Missing _MetallicGlossMap on {spec.MaterialName}");
                Assert.IsTrue(mat.IsKeywordEnabled("_NORMALMAP"), $"_NORMALMAP keyword missing on {spec.MaterialName}");
                Assert.IsTrue(mat.IsKeywordEnabled("_METALLICGLOSSMAP"), $"_METALLICGLOSSMAP keyword missing on {spec.MaterialName}");
            }
        }

        [Test]
        public void AntiqueGlassAndAllSixDecals_UseTransparentRenderingWithoutMissingMaps()
        {
            string glassPath = $"{VeritasMaterialLibraryBuilder.LibraryRoot}/Other/Mat_Other_AntiqueGlass.mat";
            Material glass = AssetDatabase.LoadAssetAtPath<Material>(glassPath);
            Assert.IsNotNull(glass, "Missing Mat_Other_AntiqueGlass.mat");
            Assert.AreEqual("Standard", glass.shader.name);
            Assert.AreEqual((int)UnityEngine.Rendering.RenderQueue.Transparent, glass.renderQueue);
            Assert.AreEqual(0, glass.GetInt("_ZWrite"));

            foreach (var dspec in VeritasMaterialLibraryBuilder.DecalSpecs)
            {
                string matPath = $"{VeritasMaterialLibraryBuilder.LibraryRoot}/Decals/{dspec.MaterialName}.mat";
                Material dmat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                Assert.IsNotNull(dmat, $"Missing decal material: {matPath}");
                Assert.AreEqual("VeritasMortis/StandardDecal", dmat.shader.name, $"Unexpected shader on {dspec.MaterialName}");
                Assert.IsNotNull(dmat.GetTexture("_MainTex"), $"Missing _MainTex on {dspec.MaterialName}");
                Assert.IsNotNull(dmat.GetTexture("_BumpMap"), $"Missing _BumpMap on {dspec.MaterialName}");
                Assert.GreaterOrEqual(dmat.renderQueue, 3000, $"Decal {dspec.MaterialName} must render in Transparent queue");
            }
        }

        [Test]
        public void AllLibraryTextures_HaveCorrectBuiltInPbrImportSettings()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { VeritasMaterialLibraryBuilder.LibraryRoot });
            Assert.GreaterOrEqual(guids.Length, 70, "Expected full Sub-Stage 1B library texture set.");

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing TextureImporter for {path}");
                string stem = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();

                if (stem.EndsWith("_nrm"))
                {
                    Assert.AreEqual(TextureImporterType.NormalMap, importer.textureType, $"NormalMap type required on {path}");
                    Assert.IsFalse(importer.sRGBTexture, $"NormalMap must be linear on {path}");
                }
                else if (stem.EndsWith("_ms") || stem.EndsWith("_ao"))
                {
                    Assert.IsFalse(importer.sRGBTexture, $"Data map (_ms/_ao) must be linear on {path}");
                }
                else if (stem.EndsWith("_albedo"))
                {
                    Assert.IsTrue(importer.sRGBTexture, $"Albedo map must be sRGB on {path}");
                }
            }
        }
    }
}
