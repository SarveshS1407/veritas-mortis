using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Investigation.Suspects;

namespace VeritasMortis.Editor.Suspects
{
    /// <summary>
    /// Authoring utility that generates and synchronizes canonical Case 01 SuspectProfileAsset
    /// and CaseInvestigationGraphAsset ScriptableObjects under Assets/Data/Suspects/.
    /// </summary>
    public static class VeritasSuspectAssetBuilder
    {
        public const string DataRoot = "Assets/Data/Suspects";
        public const string GraphAssetPath = DataRoot + "/SO_Case01_InvestigationGraph.asset";

        [MenuItem("Veritas Mortis/Investigation/Build Case 01 Suspect & Graph Assets")]
        public static string BuildCase01SuspectAssets()
        {
            EnsureFolder(DataRoot);

            var profiles = Case01SuspectCatalog.CreateSuspectProfiles();
            var suspectAssets = new List<SuspectProfileAsset>(profiles.Length);

            foreach (var p in profiles)
            {
                string fileName = p.suspectId == Case01SuspectCatalog.HollisId ? "SO_Suspect_MartinHollis.asset"
                    : p.suspectId == Case01SuspectCatalog.ClaraId ? "SO_Suspect_ClaraFinch.asset"
                    : "SO_Suspect_EvelynWard.asset";

                string assetPath = $"{DataRoot}/{fileName}";
                var asset = AssetDatabase.LoadAssetAtPath<SuspectProfileAsset>(assetPath);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<SuspectProfileAsset>();
                    AssetDatabase.CreateAsset(asset, assetPath);
                }
                asset.SetProfile(p);
                EditorUtility.SetDirty(asset);
                suspectAssets.Add(asset);
            }

            var graph = AssetDatabase.LoadAssetAtPath<CaseInvestigationGraphAsset>(GraphAssetPath);
            if (graph == null)
            {
                graph = ScriptableObject.CreateInstance<CaseInvestigationGraphAsset>();
                AssetDatabase.CreateAsset(graph, GraphAssetPath);
            }

            graph.Configure(
                Case01SuspectCatalog.CaseId,
                "FILE 01 — THE ROOM THAT WAS LOCKED",
                Case01SuspectCatalog.CreateVictimRecord(),
                suspectAssets.ToArray(),
                Case01SuspectCatalog.CreateLocations(),
                Case01SuspectCatalog.CreateTimelineEvents());
            EditorUtility.SetDirty(graph);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            string msg = $"Built {suspectAssets.Count} SuspectProfileAssets and {GraphAssetPath}.";
            Debug.Log("[VeritasSuspectAssetBuilder] " + msg);
            return msg;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(cur, parts[i]);
                }
                cur = next;
            }
        }
    }
}
