using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Core.Assets;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Builds verified gameplay Prefabs from imported .glb assets and optional .assetmeta.json sidecars:
    ///   1. Ensures glTFast secondary UV2 lightmaps are generated for static assets.
    ///   2. Remaps materials to canonical Built-in Render Pipeline Standard materials (searching
    ///      Assets/Art/Materials/Library/ and Assets/Art/Materials/, or converting fallback glTF
    ///      materials cleanly to Standard).
    ///   3. Configures LODGroup when sibling _LOD1.glb / _LOD2.glb assets exist.
    ///   4. Attaches BoxCollider or UCX_* convex MeshColliders from sibling _COL.glb.
    ///   5. Applies static GI/batching/occluder flags and registers the Prefab in AssetCatalogDatabase.
    /// </summary>
    public static class VeritasPrefabFactory
    {
        public sealed class BuildOptions
        {
            public string PrefabOutputPath;
            public string GeneratedMaterialFolder = "Assets/Art/Materials/Library/Generated";
            public bool RegisterInCatalog = true;
            public string CatalogAssetPath = VeritasAssetCatalogSync.CatalogAssetPath;
            public string CatalogJsonPath = VeritasAssetCatalogSync.CatalogJsonPath;
            public string ColliderModeOverride;
            public bool? IsStaticOverride;
        }

        public sealed class BuildResult
        {
            public string ModelAssetPath;
            public string PrefabAssetPath;
            public string PrefabGuid;
            public int RemappedRendererCount;
            public int StandardMaterialCount;
            public int LodCount;
            public int ColliderCount;
            public string ColliderMode;
            public bool HasLightmapUv2;
            public int TriangleCountLod0;
            public Vector3 BoundsSizeMeters;
            public List<string> MaterialNames = new List<string>();
        }

        private static readonly string[] MaterialSearchFolders =
        {
            "Assets/Art/Materials/Library",
            "Assets/Art/Materials"
        };

        /// <summary>Builds (or updates) a standardized Prefab from an imported .glb model asset.</summary>
        public static BuildResult BuildPrefabFromModel(string modelAssetPath, BuildOptions options = null)
        {
            options = options ?? new BuildOptions();
            string normalizedModelPath = modelAssetPath.Replace('\\', '/');

            // Read optional sibling .assetmeta.json emitted by veritas_asset_pipeline.py
            AssetSidecarMetadata meta = TryLoadSidecarMetadata(normalizedModelPath);

            bool shouldEnsureUv2 = meta != null
                ? meta.generateLightmapUv2
                : VeritasAssetPostprocessor.ShouldGenerateLightmapUv2(normalizedModelPath);
            if (shouldEnsureUv2)
            {
                VeritasAssetPostprocessor.EnsureGltfSecondaryUv2(normalizedModelPath);
            }

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(normalizedModelPath);
            if (modelAsset == null)
            {
                throw new InvalidOperationException($"Failed to load imported model asset at: {normalizedModelPath}");
            }

            string stem = Path.GetFileNameWithoutExtension(normalizedModelPath);
            string prefabName = stem.StartsWith("SM_", StringComparison.OrdinalIgnoreCase)
                ? "PF_" + stem.Substring(3)
                : "PF_" + stem;

            string prefabPath = !string.IsNullOrWhiteSpace(options.PrefabOutputPath)
                ? options.PrefabOutputPath.Replace('\\', '/')
                : $"Assets/Prefabs/Generated/{prefabName}.prefab";

            string prefabDir = Path.GetDirectoryName(prefabPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(prefabDir))
            {
                VeritasAssetCatalogSync.EnsureAssetFolder(prefabDir);
            }

            string modelDir = Path.GetDirectoryName(normalizedModelPath)?.Replace('\\', '/') ?? "Assets";
            string modelExt = Path.GetExtension(normalizedModelPath);

            // Detect sibling LOD1/LOD2 assets and ensure their UV2 lightmaps match LOD0
            string lod1Path = $"{modelDir}/{stem}_LOD1{modelExt}";
            string lod2Path = $"{modelDir}/{stem}_LOD2{modelExt}";
            if (shouldEnsureUv2)
            {
                if (File.Exists(Path.GetFullPath(lod1Path))) VeritasAssetPostprocessor.EnsureGltfSecondaryUv2(lod1Path);
                if (File.Exists(Path.GetFullPath(lod2Path))) VeritasAssetPostprocessor.EnsureGltfSecondaryUv2(lod2Path);
            }
            GameObject lod1Asset = AssetDatabase.LoadAssetAtPath<GameObject>(lod1Path);
            GameObject lod2Asset = AssetDatabase.LoadAssetAtPath<GameObject>(lod2Path);
            bool hasLods = lod1Asset != null;

            GameObject root = new GameObject(prefabName);
            try
            {
                var result = new BuildResult
                {
                    ModelAssetPath = normalizedModelPath,
                    PrefabAssetPath = prefabPath
                };

                var seenMatNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Instantiate LOD0
                GameObject lod0Go = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
                lod0Go.name = hasLods ? $"{prefabName}_LOD0" : "VisualRoot";
                lod0Go.transform.SetParent(root.transform, false);
                RemapMaterialsToStandard(lod0Go, options.GeneratedMaterialFolder, result, seenMatNames);

                // Measure LOD0 metrics from actual imported meshes
                InspectVisualMetrics(lod0Go, out int trisLod0, out bool hasUv2, out Bounds combinedBounds);
                result.TriangleCountLod0 = trisLod0;
                result.HasLightmapUv2 = hasUv2;
                result.BoundsSizeMeters = combinedBounds.size;

                // Configure LODGroup if sibling LODs exist
                if (hasLods)
                {
                    var lodList = new List<LOD>
                    {
                        new LOD(0.45f, lod0Go.GetComponentsInChildren<Renderer>(true))
                    };

                    GameObject lod1Go = (GameObject)PrefabUtility.InstantiatePrefab(lod1Asset);
                    lod1Go.name = $"{prefabName}_LOD1";
                    lod1Go.transform.SetParent(root.transform, false);
                    RemapMaterialsToStandard(lod1Go, options.GeneratedMaterialFolder, result, seenMatNames);
                    lodList.Add(new LOD(lod2Asset != null ? 0.18f : 0.04f, lod1Go.GetComponentsInChildren<Renderer>(true)));

                    if (lod2Asset != null)
                    {
                        GameObject lod2Go = (GameObject)PrefabUtility.InstantiatePrefab(lod2Asset);
                        lod2Go.name = $"{prefabName}_LOD2";
                        lod2Go.transform.SetParent(root.transform, false);
                        RemapMaterialsToStandard(lod2Go, options.GeneratedMaterialFolder, result, seenMatNames);
                        lodList.Add(new LOD(0.04f, lod2Go.GetComponentsInChildren<Renderer>(true)));
                    }

                    LODGroup lodGroup = root.AddComponent<LODGroup>();
                    lodGroup.SetLODs(lodList.ToArray());
                    lodGroup.RecalculateBounds();
                    result.LodCount = lodList.Count;
                }
                else
                {
                    result.LodCount = 1;
                }

                // Configure Colliders
                string colliderMode = !string.IsNullOrWhiteSpace(options.ColliderModeOverride)
                    ? options.ColliderModeOverride.ToLowerInvariant()
                    : (meta != null && !string.IsNullOrWhiteSpace(meta.colliderMode) ? meta.colliderMode.ToLowerInvariant() : "box");

                string colPath = $"{modelDir}/{stem}_COL{modelExt}";
                GameObject colAsset = AssetDatabase.LoadAssetAtPath<GameObject>(colPath);
                if (colliderMode == "convex" && colAsset != null)
                {
                    int addedHulls = AttachConvexHulls(root, colAsset);
                    if (addedHulls > 0)
                    {
                        result.ColliderMode = "convex";
                        result.ColliderCount = addedHulls;
                    }
                    else
                    {
                        AttachBoxCollider(root, combinedBounds);
                        result.ColliderMode = "box_fallback";
                        result.ColliderCount = 1;
                    }
                }
                else if (colliderMode == "box" || (colliderMode == "convex" && colAsset == null))
                {
                    AttachBoxCollider(root, combinedBounds);
                    result.ColliderMode = "box";
                    result.ColliderCount = 1;
                }
                else
                {
                    result.ColliderMode = "none";
                    result.ColliderCount = 0;
                }

                // Apply static editor flags where appropriate
                bool isStatic = options.IsStaticOverride ?? (meta != null ? meta.isStatic : true);
                if (isStatic)
                {
                    StaticEditorFlags flags = StaticEditorFlags.ContributeGI
                                              | StaticEditorFlags.BatchingStatic
                                              | StaticEditorFlags.OccluderStatic;
                    SetStaticFlagsRecursive(root, flags);
                }

                GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                if (savedPrefab == null)
                {
                    throw new InvalidOperationException($"PrefabUtility.SaveAsPrefabAsset failed for {prefabPath}");
                }

                result.PrefabGuid = AssetDatabase.AssetPathToGUID(prefabPath);

                if (options.RegisterInCatalog)
                {
                    var entry = new AssetCatalogEntry
                    {
                        assetId = meta != null && !string.IsNullOrWhiteSpace(meta.assetId) ? meta.assetId : stem,
                        displayName = meta != null && !string.IsNullOrWhiteSpace(meta.displayName) ? meta.displayName : stem.Replace("_", " "),
                        category = meta != null ? meta.category : "prop",
                        sourceTool = meta != null ? meta.sourceTool : "sculta",
                        environmentFamilies = meta != null && meta.environmentFamilies != null
                            ? new List<string>(meta.environmentFamilies)
                            : new List<string>(),
                        roomTags = meta != null && meta.roomTags != null
                            ? new List<string>(meta.roomTags)
                            : new List<string>(),
                        modelAssetPath = normalizedModelPath,
                        prefabAssetPath = prefabPath,
                        prefabGuid = result.PrefabGuid,
                        boundsSizeMeters = result.BoundsSizeMeters,
                        triCountLod0 = result.TriangleCountLod0,
                        lodCount = result.LodCount,
                        colliderMode = result.ColliderMode,
                        materialIds = new List<string>(result.MaterialNames),
                        hasLightmapUv2 = result.HasLightmapUv2,
                        licenseSource = meta != null ? meta.licenseSource : "ProjectOriginal",
                        budgetExceptionReason = meta != null ? meta.budgetExceptionReason : string.Empty,
                        verifiedUtc = DateTime.UtcNow.ToString("O")
                    };

                    VeritasAssetCatalogSync.RegisterEntry(entry, options.CatalogAssetPath, options.CatalogJsonPath);
                }

                return result;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static AssetSidecarMetadata TryLoadSidecarMetadata(string modelAssetPath)
        {
            string metaPath = Path.ChangeExtension(modelAssetPath, ".assetmeta.json");
            string fullPath = Path.GetFullPath(metaPath);
            if (!File.Exists(fullPath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(fullPath);
                return JsonUtility.FromJson<AssetSidecarMetadata>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[VeritasPrefabFactory] Could not parse sidecar metadata {metaPath}: {ex.Message}");
                return null;
            }
        }

        private static void RemapMaterialsToStandard(
            GameObject target,
            string generatedMaterialFolder,
            BuildResult result,
            HashSet<string> seenMatNames)
        {
            MeshRenderer[] renderers = target.GetComponentsInChildren<MeshRenderer>(true);
            for (int r = 0; r < renderers.Length; r++)
            {
                MeshRenderer mr = renderers[r];
                Material[] mats = mr.sharedMaterials;
                bool changed = false;

                for (int i = 0; i < mats.Length; i++)
                {
                    Material srcMat = mats[i];
                    if (srcMat == null)
                    {
                        continue;
                    }

                    Material resolved = ResolveOrConvertStandardMaterial(srcMat, generatedMaterialFolder);
                    if (resolved != null)
                    {
                        if (resolved != srcMat)
                        {
                            mats[i] = resolved;
                            changed = true;
                        }

                        if (resolved.shader != null && resolved.shader.name == "Standard")
                        {
                            result.StandardMaterialCount++;
                        }

                        if (seenMatNames.Add(resolved.name))
                        {
                            result.MaterialNames.Add(resolved.name);
                        }
                    }
                }

                if (changed)
                {
                    mr.sharedMaterials = mats;
                    result.RemappedRendererCount++;
                }
            }
        }

        private static Material ResolveOrConvertStandardMaterial(Material sourceMat, string generatedFolder)
        {
            if (sourceMat.shader != null && sourceMat.shader.name == "Standard")
            {
                return sourceMat;
            }

            string cleanName = SanitizeFileName(sourceMat.name);
            string canonicalName = cleanName.StartsWith("Mat_", StringComparison.OrdinalIgnoreCase)
                ? cleanName
                : "Mat_" + cleanName;

            // 1. Search existing Built-in Standard materials in project library
            Material existing = FindExistingStandardMaterial(cleanName) ?? FindExistingStandardMaterial(canonicalName);
            if (existing != null)
            {
                return existing;
            }

            // 2. Convert glTF PBR material into a reusable Built-in Standard .mat asset
            VeritasAssetCatalogSync.EnsureAssetFolder(generatedFolder);
            string matPath = $"{generatedFolder.TrimEnd('/')}/{canonicalName}.mat";
            Material cached = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (cached != null)
            {
                return cached;
            }

            Shader stdShader = Shader.Find("Standard");
            if (stdShader == null)
            {
                return sourceMat;
            }

            var stdMat = new Material(stdShader)
            {
                name = canonicalName,
                enableInstancing = true
            };

            // Transfer core PBR properties from glTF/PbrMetallicRoughness
            Color baseColor = Color.white;
            if (sourceMat.HasProperty("baseColorFactor"))
            {
                baseColor = sourceMat.GetColor("baseColorFactor");
            }
            else if (sourceMat.HasProperty("_Color"))
            {
                baseColor = sourceMat.GetColor("_Color");
            }

            stdMat.SetColor("_Color", baseColor);

            float metallic = sourceMat.HasProperty("metallicFactor")
                ? sourceMat.GetFloat("metallicFactor")
                : (sourceMat.HasProperty("_Metallic") ? sourceMat.GetFloat("_Metallic") : 0f);
            stdMat.SetFloat("_Metallic", Mathf.Clamp01(metallic));

            float smoothness = 0.45f;
            if (sourceMat.HasProperty("roughnessFactor"))
            {
                smoothness = 1f - Mathf.Clamp01(sourceMat.GetFloat("roughnessFactor"));
            }
            else if (sourceMat.HasProperty("_Glossiness"))
            {
                smoothness = Mathf.Clamp01(sourceMat.GetFloat("_Glossiness"));
            }

            stdMat.SetFloat("_Glossiness", smoothness);

            if (sourceMat.HasProperty("baseColorTexture"))
            {
                Texture tex = sourceMat.GetTexture("baseColorTexture");
                if (tex != null)
                {
                    stdMat.SetTexture("_MainTex", tex);
                }
            }

            if (sourceMat.HasProperty("normalTexture"))
            {
                Texture nrm = sourceMat.GetTexture("normalTexture");
                if (nrm != null)
                {
                    stdMat.SetTexture("_BumpMap", nrm);
                    stdMat.EnableKeyword("_NORMALMAP");
                }
            }

            if (sourceMat.HasProperty("emissiveFactor"))
            {
                Color em = sourceMat.GetColor("emissiveFactor");
                if (em.maxColorComponent > 0.001f)
                {
                    stdMat.SetColor("_EmissionColor", em);
                    stdMat.EnableKeyword("_EMISSION");
                }
            }

            AssetDatabase.CreateAsset(stdMat, matPath);
            return stdMat;
        }

        private static Material FindExistingStandardMaterial(string materialName)
        {
            if (string.IsNullOrWhiteSpace(materialName))
            {
                return null;
            }

            var validFolders = new List<string>();
            for (int i = 0; i < MaterialSearchFolders.Length; i++)
            {
                if (AssetDatabase.IsValidFolder(MaterialSearchFolders[i]))
                {
                    validFolders.Add(MaterialSearchFolders[i]);
                }
            }

            if (validFolders.Count == 0)
            {
                return null;
            }

            string[] guids = AssetDatabase.FindAssets($"{materialName} t:Material", validFolders.ToArray());
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (!string.Equals(Path.GetFileNameWithoutExtension(path), materialName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat != null && mat.shader != null && mat.shader.name == "Standard")
                {
                    return mat;
                }
            }

            return null;
        }

        private static void InspectVisualMetrics(
            GameObject visualRoot,
            out int totalTris,
            out bool allHaveUv2,
            out Bounds combinedBounds)
        {
            totalTris = 0;
            allHaveUv2 = true;
            bool hasBounds = false;
            combinedBounds = new Bounds(Vector3.zero, Vector3.zero);

            MeshFilter[] filters = visualRoot.GetComponentsInChildren<MeshFilter>(true);
            if (filters.Length == 0)
            {
                allHaveUv2 = false;
                return;
            }

            for (int i = 0; i < filters.Length; i++)
            {
                Mesh mesh = filters[i].sharedMesh;
                if (mesh == null)
                {
                    allHaveUv2 = false;
                    continue;
                }

                totalTris += mesh.triangles.Length / 3;
                if (mesh.uv2 == null || mesh.uv2.Length == 0)
                {
                    allHaveUv2 = false;
                }

                // Transform mesh bounds into root local space
                Renderer r = filters[i].GetComponent<Renderer>();
                Bounds b = r != null ? r.bounds : mesh.bounds;
                if (!hasBounds)
                {
                    combinedBounds = b;
                    hasBounds = true;
                }
                else
                {
                    combinedBounds.Encapsulate(b);
                }
            }
        }

        private static int AttachConvexHulls(GameObject root, GameObject colAsset)
        {
            MeshFilter[] colFilters = colAsset.GetComponentsInChildren<MeshFilter>(true);
            int added = 0;
            for (int i = 0; i < colFilters.Length; i++)
            {
                MeshFilter mf = colFilters[i];
                if (mf.sharedMesh == null)
                {
                    continue;
                }

                if (!mf.gameObject.name.StartsWith("UCX_", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var colChild = new GameObject($"Collider_{mf.gameObject.name}");
                colChild.transform.SetParent(root.transform, false);
                colChild.transform.localPosition = mf.transform.localPosition;
                colChild.transform.localRotation = mf.transform.localRotation;
                colChild.transform.localScale = mf.transform.localScale;

                MeshCollider mc = colChild.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                mc.convex = true;
                added++;
            }

            return added;
        }

        private static void AttachBoxCollider(GameObject root, Bounds worldBounds)
        {
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.center = root.transform.InverseTransformPoint(worldBounds.center);
            bc.size = worldBounds.size;
        }

        private static void SetStaticFlagsRecursive(GameObject go, StaticEditorFlags flags)
        {
            GameObjectUtility.SetStaticEditorFlags(go, flags);
            for (int i = 0; i < go.transform.childCount; i++)
            {
                SetStaticFlagsRecursive(go.transform.GetChild(i).gameObject, flags);
            }
        }

        private static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Default";
            }

            char[] invalid = Path.GetInvalidFileNameChars();
            string s = name.Trim().Replace(' ', '_');
            for (int i = 0; i < invalid.Length; i++)
            {
                s = s.Replace(invalid[i], '_');
            }

            return s;
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Build Prefab From Selected GLB")]
        public static void MenuBuildFromSelected()
        {
            UnityEngine.Object selected = Selection.activeObject;
            if (selected == null)
            {
                Debug.LogWarning("[VeritasPrefabFactory] Select a .glb asset in the Project window first.");
                return;
            }

            string path = AssetDatabase.GetAssetPath(selected);
            if (!path.EndsWith(".glb", StringComparison.OrdinalIgnoreCase)
                && !path.EndsWith(".gltf", StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning($"[VeritasPrefabFactory] Selected asset is not a .glb/.gltf: {path}");
                return;
            }

            BuildResult res = BuildPrefabFromModel(path);
            Debug.Log($"[VeritasPrefabFactory] Built {res.PrefabAssetPath} (LODs={res.LodCount}, Colliders={res.ColliderCount} [{res.ColliderMode}], UV2={res.HasLightmapUv2}, StdMats={res.StandardMaterialCount})");
        }
    }
}
