using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Validates actual Unity-imported skinned character FBX assets and character Prefabs
    /// against Veritas Mortis production standards (Humanoid Avatar, required bones, triangle
    /// budget, max 4 bone influences per vertex, Built-in Render Pipeline shaders, blendshapes,
    /// realistic height, and grounded bounds).
    /// </summary>
    public static class VeritasCharacterValidator
    {
        public const int MaxCharacterTriangles = 45000;
        public const int MaxBoneInfluencesPerVertex = 4;
        public const int MaxMaterialSlots = 8;
        public const float MinHeightMeters = 1.72f;
        public const float MaxHeightMeters = 1.88f;
        public const float GroundToleranceMeters = 0.03f;

        /// <summary>Core Mecanim Humanoid bones required for reliable animation retargeting.</summary>
        public static readonly HumanBodyBones[] RequiredHumanoidBones =
        {
            HumanBodyBones.Hips,
            HumanBodyBones.Spine,
            HumanBodyBones.Chest,
            HumanBodyBones.Neck,
            HumanBodyBones.Head,
            HumanBodyBones.LeftUpperArm,
            HumanBodyBones.LeftLowerArm,
            HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm,
            HumanBodyBones.RightLowerArm,
            HumanBodyBones.RightHand,
            HumanBodyBones.LeftUpperLeg,
            HumanBodyBones.LeftLowerLeg,
            HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg,
            HumanBodyBones.RightLowerLeg,
            HumanBodyBones.RightFoot
        };

        /// <summary>Structured validation report returned for a character FBX or Prefab.</summary>
        [Serializable]
        public sealed class CharacterValidationReport
        {
            public string assetPath = string.Empty;
            public bool passed;
            public bool isHumanoid;
            public bool avatarValid;
            public int mappedRequiredBones;
            public int totalRequiredBones;
            public int totalMappedHumanoidBones;
            public int deformBoneCount;
            public int skinnedMeshRendererCount;
            public int totalTriangles;
            public int totalVertices;
            public int maxBoneInfluencesObserved;
            public int materialSlotCount;
            public int blendShapeCount;
            public float heightMeters;
            public float minYMeters;
            public Vector3 boundsSizeMeters;
            public List<string> blendShapeNames = new List<string>();
            public List<string> materialNames = new List<string>();
            public List<string> shaderNames = new List<string>();
            public List<string> missingRequiredBones = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        /// <summary>Validates an imported character FBX or character Prefab asset path in Unity.</summary>
        public static CharacterValidationReport ValidateCharacterAsset(string assetPath, bool requireBlendShapes = true)
        {
            var report = new CharacterValidationReport
            {
                assetPath = assetPath ?? string.Empty,
                totalRequiredBones = RequiredHumanoidBones.Length
            };

            if (string.IsNullOrWhiteSpace(assetPath))
            {
                report.errors.Add("asset_path_empty");
                return report;
            }

            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (asset == null)
            {
                report.errors.Add($"failed_to_load_gameobject:{assetPath}");
                return report;
            }

            // Inspect ModelImporter when validating an FBX directly
            var modelImporter = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (modelImporter != null)
            {
                if (modelImporter.animationType != ModelImporterAnimationType.Human)
                {
                    report.errors.Add($"model_importer_not_humanoid:{modelImporter.animationType}");
                }
                if (!modelImporter.importBlendShapes)
                {
                    report.warnings.Add("model_importer_blendshapes_disabled");
                }
            }

            // Instantiate temporarily in-memory (hidden) so SkinnedMeshRenderer & Animator bone maps evaluate cleanly
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            if (instance == null)
            {
                instance = UnityEngine.Object.Instantiate(asset);
            }

            try
            {
                instance.transform.position = Vector3.zero;
                instance.transform.rotation = Quaternion.identity;
                instance.transform.localScale = Vector3.one;

                Animator animator = instance.GetComponentInChildren<Animator>(true);
                if (animator == null)
                {
                    report.errors.Add("missing_animator_component");
                }
                else
                {
                    Avatar avatar = animator.avatar;
                    if (avatar == null)
                    {
                        report.errors.Add("missing_avatar");
                    }
                    else
                    {
                        report.avatarValid = avatar.isValid;
                        report.isHumanoid = avatar.isHuman;
                        if (!avatar.isValid)
                        {
                            report.errors.Add("avatar_invalid");
                        }
                        if (!avatar.isHuman)
                        {
                            report.errors.Add("avatar_not_humanoid");
                        }

                        if (avatar.isValid && avatar.isHuman)
                        {
                            foreach (HumanBodyBones bone in RequiredHumanoidBones)
                            {
                                Transform t = animator.GetBoneTransform(bone);
                                if (t != null)
                                {
                                    report.mappedRequiredBones++;
                                }
                                else
                                {
                                    report.missingRequiredBones.Add(bone.ToString());
                                }
                            }

                            if (report.missingRequiredBones.Count > 0)
                            {
                                report.errors.Add($"missing_required_humanoid_bones:{string.Join(",", report.missingRequiredBones)}");
                            }

                            // Count all mapped Humanoid bones including fingers/eyes/jaw
                            int mappedAll = 0;
                            for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
                            {
                                if (animator.GetBoneTransform((HumanBodyBones)b) != null)
                                {
                                    mappedAll++;
                                }
                            }
                            report.totalMappedHumanoidBones = mappedAll;
                        }
                    }
                }

                SkinnedMeshRenderer[] smrs = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                report.skinnedMeshRendererCount = smrs.Length;
                if (smrs.Length == 0)
                {
                    report.errors.Add("no_skinned_mesh_renderers_found");
                }

                var uniqueBones = new HashSet<Transform>();
                var uniqueBlendShapes = new HashSet<string>(StringComparer.Ordinal);
                var uniqueMaterials = new HashSet<Material>();
                var uniqueShaders = new HashSet<string>(StringComparer.Ordinal);

                Bounds combinedBounds = new Bounds();
                bool hasBounds = false;

                foreach (SkinnedMeshRenderer smr in smrs)
                {
                    Mesh mesh = smr.sharedMesh;
                    if (mesh == null)
                    {
                        report.errors.Add($"null_shared_mesh_on:{smr.name}");
                        continue;
                    }

                    report.totalVertices += mesh.vertexCount;
                    report.totalTriangles += mesh.triangles.Length / 3;

                    // Inspect actual bone influences per vertex via Unity's BonesPerVertex array
                    var bonesPerVertex = mesh.GetBonesPerVertex();
                    if (bonesPerVertex.Length > 0)
                    {
                        for (int i = 0; i < bonesPerVertex.Length; i++)
                        {
                            byte count = bonesPerVertex[i];
                            if (count > report.maxBoneInfluencesObserved)
                            {
                                report.maxBoneInfluencesObserved = count;
                            }
                        }
                    }
                    else if (mesh.boneWeights != null && mesh.boneWeights.Length > 0)
                    {
                        // Legacy BoneWeight struct supports up to 4 influences
                        int localMax = 0;
                        foreach (BoneWeight bw in mesh.boneWeights)
                        {
                            int c = (bw.weight0 > 0f ? 1 : 0) + (bw.weight1 > 0f ? 1 : 0) + (bw.weight2 > 0f ? 1 : 0) + (bw.weight3 > 0f ? 1 : 0);
                            if (c > localMax) localMax = c;
                        }
                        if (localMax > report.maxBoneInfluencesObserved)
                        {
                            report.maxBoneInfluencesObserved = localMax;
                        }
                    }
                    else
                    {
                        report.errors.Add($"unskinned_mesh_no_bone_weights:{smr.name}");
                    }

                    if (smr.bones != null)
                    {
                        foreach (Transform b in smr.bones)
                        {
                            if (b != null) uniqueBones.Add(b);
                        }
                    }

                    for (int bs = 0; bs < mesh.blendShapeCount; bs++)
                    {
                        uniqueBlendShapes.Add(mesh.GetBlendShapeName(bs));
                    }

                    // Compute accurate baked pose world bounds for height & ground check
                    Mesh baked = new Mesh();
                    try
                    {
                        smr.BakeMesh(baked, true);
                        Vector3[] verts = baked.vertices;
                        Matrix4x4 l2w = smr.transform.localToWorldMatrix;
                        for (int v = 0; v < verts.Length; v++)
                        {
                            Vector3 wp = l2w.MultiplyPoint3x4(verts[v]);
                            if (!hasBounds)
                            {
                                combinedBounds = new Bounds(wp, Vector3.zero);
                                hasBounds = true;
                            }
                            else
                            {
                                combinedBounds.Encapsulate(wp);
                            }
                        }
                    }
                    finally
                    {
                        UnityEngine.Object.DestroyImmediate(baked);
                    }

                    Material[] mats = smr.sharedMaterials;
                    if (mats == null || mats.Length == 0)
                    {
                        report.errors.Add($"missing_materials_on:{smr.name}");
                    }
                    else
                    {
                        for (int m = 0; m < mats.Length; m++)
                        {
                            Material mat = mats[m];
                            if (mat == null)
                            {
                                report.errors.Add($"null_material_slot:{smr.name}[{m}]");
                                continue;
                            }

                            uniqueMaterials.Add(mat);
                            if (mat.shader == null)
                            {
                                report.errors.Add($"null_shader_on_material:{mat.name}");
                            }
                            else
                            {
                                string shaderName = mat.shader.name;
                                uniqueShaders.Add(shaderName);
                                if (!IsAllowedBuiltInCharacterShader(shaderName))
                                {
                                    report.errors.Add($"disallowed_or_non_builtin_shader:{mat.name}->{shaderName}");
                                }
                            }
                        }
                    }
                }

                report.deformBoneCount = uniqueBones.Count;
                report.blendShapeNames = uniqueBlendShapes.OrderBy(s => s, StringComparer.Ordinal).ToList();
                report.blendShapeCount = report.blendShapeNames.Count;
                report.materialNames = uniqueMaterials.Select(m => m.name).OrderBy(s => s, StringComparer.Ordinal).ToList();
                report.materialSlotCount = uniqueMaterials.Count;
                report.shaderNames = uniqueShaders.OrderBy(s => s, StringComparer.Ordinal).ToList();

                if (hasBounds)
                {
                    report.boundsSizeMeters = combinedBounds.size;
                    report.heightMeters = combinedBounds.size.y;
                    report.minYMeters = combinedBounds.min.y;

                    if (report.heightMeters < MinHeightMeters || report.heightMeters > MaxHeightMeters)
                    {
                        report.errors.Add($"height_out_of_range:{report.heightMeters:F3}m (expected {MinHeightMeters:F2}-{MaxHeightMeters:F2}m)");
                    }

                    if (Mathf.Abs(report.minYMeters) > GroundToleranceMeters)
                    {
                        report.errors.Add($"character_not_grounded:minY={report.minYMeters:F4}m (tol={GroundToleranceMeters:F2}m)");
                    }
                }
                else
                {
                    report.errors.Add("empty_character_bounds");
                }

                if (report.totalTriangles <= 0 || report.totalTriangles > MaxCharacterTriangles)
                {
                    report.errors.Add($"triangle_count_out_of_budget:{report.totalTriangles} (max {MaxCharacterTriangles})");
                }

                if (report.maxBoneInfluencesObserved > MaxBoneInfluencesPerVertex)
                {
                    report.errors.Add($"bone_influences_exceed_limit:{report.maxBoneInfluencesObserved} (max {MaxBoneInfluencesPerVertex})");
                }

                if (report.materialSlotCount > MaxMaterialSlots)
                {
                    report.warnings.Add($"material_slot_count_high:{report.materialSlotCount} (recommended <= {MaxMaterialSlots})");
                }

                if (requireBlendShapes && report.blendShapeCount == 0)
                {
                    report.errors.Add("missing_facial_blendshapes");
                }

                // Check for leaf bones in deform hierarchy
                foreach (Transform b in uniqueBones)
                {
                    if (b.name.EndsWith("_end", StringComparison.OrdinalIgnoreCase)
                        || b.name.IndexOf("leaf", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        report.warnings.Add($"possible_leaf_bone:{b.name}");
                    }
                }

                report.passed = report.errors.Count == 0;
                return report;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        /// <summary>Returns true if the shader is a verified Built-in Render Pipeline character shader.</summary>
        public static bool IsAllowedBuiltInCharacterShader(string shaderName)
        {
            if (string.IsNullOrWhiteSpace(shaderName))
            {
                return false;
            }

            if (shaderName.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0
                || shaderName.IndexOf("Universal Render Pipeline", StringComparison.OrdinalIgnoreCase) >= 0
                || shaderName.IndexOf("HDRP", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            return string.Equals(shaderName, "Standard", StringComparison.Ordinal)
                   || string.Equals(shaderName, "Standard (Specular setup)", StringComparison.Ordinal)
                   || shaderName.StartsWith("VeritasMortis/", StringComparison.Ordinal);
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Validate Character Benchmark Assets")]
        public static void MenuValidateCharacterBenchmarkAssets()
        {
            string[] paths =
            {
                "Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Overcoat.prefab",
                "Assets/Prefabs/Characters/ArthurVance/PF_Char_ArthurVance_Indoor.prefab"
            };

            foreach (string p in paths)
            {
                var r = ValidateCharacterAsset(p);
                Debug.Log($"[VeritasCharacterValidator] {p} -> {(r.passed ? "PASSED" : "FAILED")} | tris={r.totalTriangles} height={r.heightMeters:F2}m minY={r.minYMeters:F3}m bones={r.mappedRequiredBones}/{r.totalRequiredBones} maxInf={r.maxBoneInfluencesObserved} blendshapes={r.blendShapeCount} errors=[{string.Join("; ", r.errors)}]");
            }
        }
    }
}
