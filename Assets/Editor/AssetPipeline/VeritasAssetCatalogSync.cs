using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using VeritasMortis.Core.Assets;

namespace VeritasMortis.Editor.AssetPipeline
{
    /// <summary>
    /// Synchronizes Assets/Data/AssetCatalog/SO_AssetCatalog.asset and asset_catalog.json.
    /// </summary>
    public static class VeritasAssetCatalogSync
    {
        public const string CatalogDirectory = "Assets/Data/AssetCatalog";
        public const string CatalogAssetPath = "Assets/Data/AssetCatalog/SO_AssetCatalog.asset";
        public const string CatalogJsonPath = "Assets/Data/AssetCatalog/asset_catalog.json";

        /// <summary>Loads or creates the project's authoritative AssetCatalogDatabase asset.</summary>
        public static AssetCatalogDatabase GetOrCreateCatalog(string assetPath = CatalogAssetPath)
        {
            AssetCatalogDatabase db = AssetDatabase.LoadAssetAtPath<AssetCatalogDatabase>(assetPath);
            if (db != null)
            {
                return db;
            }

            string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(dir))
            {
                EnsureAssetFolder(dir);
            }

            db = ScriptableObject.CreateInstance<AssetCatalogDatabase>();
            AssetDatabase.CreateAsset(db, assetPath);
            AssetDatabase.SaveAssets();
            return db;
        }

        /// <summary>Writes the ScriptableObject catalog contents to asset_catalog.json.</summary>
        public static void ExportCatalogJson(AssetCatalogDatabase db, string jsonAssetPath = CatalogJsonPath)
        {
            if (db == null)
            {
                throw new ArgumentNullException(nameof(db));
            }

            string fullPath = Path.GetFullPath(jsonAssetPath);
            string dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.WriteAllText(fullPath, db.ToJson() + "\n");
            AssetDatabase.ImportAsset(jsonAssetPath);
        }

        /// <summary>Upserts an entry into the catalog asset and updates the mirrored JSON file.</summary>
        public static void RegisterEntry(
            AssetCatalogEntry entry,
            string catalogAssetPath = CatalogAssetPath,
            string jsonAssetPath = CatalogJsonPath)
        {
            AssetCatalogDatabase db = GetOrCreateCatalog(catalogAssetPath);
            db.Upsert(entry);
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            ExportCatalogJson(db, jsonAssetPath);
        }

        /// <summary>Ensures a nested Assets/... folder path exists in Unity's AssetDatabase.</summary>
        public static void EnsureAssetFolder(string assetFolderPath)
        {
            string normalized = assetFolderPath.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(normalized))
            {
                return;
            }

            string[] parts = normalized.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        [MenuItem("Veritas Mortis/Asset Pipeline/Sync Catalog to JSON")]
        public static void MenuSyncCatalogToJson()
        {
            AssetCatalogDatabase db = GetOrCreateCatalog();
            ExportCatalogJson(db);
            Debug.Log($"[VeritasAssetCatalog] Exported {db.Entries.Count} entries to {CatalogJsonPath}");
        }
    }
}
