using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Enforces Veritas Mortis Built-in Render Pipeline import standards automatically:
    ///   - Textures under Assets/Art/Materials/Library/: _nrm (NormalMap), _ms/_ao (Linear), _albedo (sRGB).
    ///   - Character FBX under Assets/Art/Characters/: Humanoid Avatar, blendshapes enabled, no cameras/lights.
    ///   - Static GLB/GLTF under Assets/Art/Models/ (excluding legacy Office1998/ and _COL/_LOD helpers):
    ///     enables GLTFast.Editor.GltfImporter's generateSecondaryUVSet for baked lightmapping.
    ///
    /// Preserves existing MainMenu / Office1998 assets untouched.
    /// </summary>
    public sealed class VeritasAssetPostprocessor : AssetPostprocessor
    {
        private const string GltfImporterTypeName = "GLTFast.Editor.GltfImporter";
        private const string SecondaryUvPropertyPath = "editorImportSettings.generateSecondaryUVSet";
        private const string MaterialLibraryPrefix = "Assets/Art/Materials/Library/";
        private const string CharacterRootPrefix = "Assets/Art/Characters/";
        private const string ModelsRootPrefix = "Assets/Art/Models/";
        private const string EnvironmentsRootPrefix = "Assets/Art/Environments/";
        private const string LegacyMainMenuModelsPrefix = "Assets/Art/Models/Office1998/";

        /// <summary>Returns true if the asset path should receive automatic glTFast secondary UV2 generation.</summary>
        public static bool ShouldGenerateLightmapUv2(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string normalized = path.Replace('\\', '/');
            bool inManagedModels = normalized.StartsWith(ModelsRootPrefix, StringComparison.OrdinalIgnoreCase)
                                   || normalized.StartsWith(EnvironmentsRootPrefix, StringComparison.OrdinalIgnoreCase);
            if (!inManagedModels)
            {
                return false;
            }

            // Never alter existing Main Menu 1998 office models
            if (normalized.StartsWith(LegacyMainMenuModelsPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string ext = Path.GetExtension(normalized).ToLowerInvariant();
            if (ext != ".glb" && ext != ".gltf")
            {
                return false;
            }

            string stem = Path.GetFileNameWithoutExtension(normalized);
            // Skip collision-only hulls and characters
            if (stem.EndsWith("_COL", StringComparison.OrdinalIgnoreCase)
                || stem.StartsWith("SK_", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

        /// <summary>Returns true if the path is a managed Built-in Standard PBR texture in the shared library or character tree.</summary>
        public static bool IsManagedLibraryTexture(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string normalized = path.Replace('\\', '/');
            return normalized.StartsWith(MaterialLibraryPrefix, StringComparison.OrdinalIgnoreCase)
                   || normalized.StartsWith(CharacterRootPrefix, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Returns true if the path is a character FBX under Assets/Art/Characters/.</summary>
        public static bool IsManagedCharacterFbx(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string normalized = path.Replace('\\', '/');
            return normalized.StartsWith(CharacterRootPrefix, StringComparison.OrdinalIgnoreCase)
                   && normalized.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);
        }

        private void OnPreprocessTexture()
        {
            if (!IsManagedLibraryTexture(assetPath))
            {
                return;
            }

            var importer = assetImporter as TextureImporter;
            if (importer == null)
            {
                return;
            }

            string stem = Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.textureCompression = TextureImporterCompression.Compressed;
            if (assetPath.Replace('\\', '/').StartsWith(CharacterRootPrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (stem.EndsWith("_skin_albedo") || stem.EndsWith("_skin_nrm"))
                {
                    importer.maxTextureSize = 2048;
                }
                else if (stem.Contains("_eyes_") || stem.Contains("_teeth_") || stem.Contains("_brows_") || stem.Contains("_tie_")
                         || stem.Contains("_leather_") || stem.Contains("_waistcoat_")
                         || (!stem.Contains("_skin_") && (stem.EndsWith("_ms") || stem.EndsWith("_ao"))))
                {
                    importer.maxTextureSize = 512;
                }
                else
                {
                    importer.maxTextureSize = 1024;
                }
            }

            if (stem.EndsWith("_nrm") || stem.EndsWith("_normal"))
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.sRGBTexture = false;
            }
            else if (stem.EndsWith("_ms") || stem.EndsWith("_ao") || stem.EndsWith("_rough") || stem.EndsWith("_metal") || stem.EndsWith("_cavity") || stem.EndsWith("_mask"))
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = false;
            }
            else if (stem.EndsWith("_albedo") || stem.EndsWith("_color") || stem.EndsWith("_diff"))
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
            }
        }

        private void OnPreprocessModel()
        {
            if (!IsManagedCharacterFbx(assetPath))
            {
                return;
            }

            var importer = assetImporter as ModelImporter;
            if (importer == null)
            {
                return;
            }

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importBlendShapes = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.isReadable = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
        }

        /// <summary>
        /// Ensures glTFast ScriptedImporter enables secondary UV2 lightmap generation on newly imported
        /// static production models (verified against com.atteneder.gltfast@5.0.4).
        /// </summary>
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (importedAssets == null || importedAssets.Length == 0)
            {
                return;
            }

            for (int i = 0; i < importedAssets.Length; i++)
            {
                string path = importedAssets[i];
                if (!ShouldGenerateLightmapUv2(path))
                {
                    continue;
                }

                EnsureGltfSecondaryUv2(path);
            }
        }

        /// <summary>
        /// Enables generateSecondaryUVSet on a GLTFast.Editor.GltfImporter asset via SerializedObject
        /// and reimports once if it was previously disabled. Returns true if UV2 is enabled.
        /// </summary>
        public static bool EnsureGltfSecondaryUv2(string glbAssetPath)
        {
            AssetImporter importer = AssetImporter.GetAtPath(glbAssetPath);
            if (importer == null || importer.GetType().FullName != GltfImporterTypeName)
            {
                return false;
            }

            using (var so = new SerializedObject(importer))
            {
                SerializedProperty prop = so.FindProperty(SecondaryUvPropertyPath);
                if (prop == null)
                {
                    return false;
                }

                if (!prop.boolValue)
                {
                    prop.boolValue = true;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    importer.SaveAndReimport();
                }

                return true;
            }
        }
    }
}
