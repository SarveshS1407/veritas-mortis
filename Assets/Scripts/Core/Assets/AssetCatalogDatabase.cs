using System;
using System.Collections.Generic;
using UnityEngine;

namespace VeritasMortis.Core.Assets
{
    /// <summary>
    /// Central ScriptableObject registry of verified 3D production assets for Veritas Mortis.
    /// Supports deterministic querying by environment family, room tag, and asset category
    /// for procedural mystery environment assembly.
    /// </summary>
    [CreateAssetMenu(
        fileName = "SO_AssetCatalog",
        menuName = "Veritas Mortis/Asset Pipeline/Asset Catalog Database")]
    public sealed class AssetCatalogDatabase : ScriptableObject
    {
        [SerializeField]
        private string schemaVersion = "1.0";

        [SerializeField]
        private List<AssetCatalogEntry> entries = new List<AssetCatalogEntry>();

        /// <summary>Schema version of this catalog asset.</summary>
        public string SchemaVersion => schemaVersion;

        /// <summary>Read-only view of all registered asset entries.</summary>
        public IReadOnlyList<AssetCatalogEntry> Entries => entries;

        /// <summary>Finds a registered asset entry by its unique assetId (case-insensitive).</summary>
        public AssetCatalogEntry FindById(string assetId)
        {
            if (string.IsNullOrWhiteSpace(assetId))
            {
                return null;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].assetId, assetId, StringComparison.OrdinalIgnoreCase))
                {
                    return entries[i];
                }
            }

            return null;
        }

        /// <summary>Inserts a new entry or replaces an existing entry with the same assetId.</summary>
        public void Upsert(AssetCatalogEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.assetId))
            {
                throw new ArgumentException("AssetCatalogEntry must have a non-empty assetId.", nameof(entry));
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].assetId, entry.assetId, StringComparison.OrdinalIgnoreCase))
                {
                    entries[i] = entry;
                    return;
                }
            }

            entries.Add(entry);
        }

        /// <summary>Removes an entry by assetId. Returns true if an entry was removed.</summary>
        public bool Remove(string assetId)
        {
            if (string.IsNullOrWhiteSpace(assetId))
            {
                return false;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].assetId, assetId, StringComparison.OrdinalIgnoreCase))
                {
                    entries.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        /// <summary>Populates results with all entries matching optional family, room tag, and category filters.</summary>
        public void Query(
            List<AssetCatalogEntry> results,
            string environmentFamily = null,
            string roomTag = null,
            string category = null)
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            results.Clear();
            bool filterFamily = !string.IsNullOrWhiteSpace(environmentFamily);
            bool filterRoom = !string.IsNullOrWhiteSpace(roomTag);
            bool filterCategory = !string.IsNullOrWhiteSpace(category);

            for (int i = 0; i < entries.Count; i++)
            {
                AssetCatalogEntry e = entries[i];
                if (filterCategory && !string.Equals(e.category, category, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (filterFamily && !ContainsIgnoreCase(e.environmentFamilies, environmentFamily))
                {
                    continue;
                }

                if (filterRoom && !ContainsIgnoreCase(e.roomTags, roomTag))
                {
                    continue;
                }

                results.Add(e);
            }
        }

        /// <summary>Serializes this catalog to formatted JSON.</summary>
        public string ToJson()
        {
            var doc = new AssetCatalogJsonDocument
            {
                schemaVersion = schemaVersion,
                updatedUtc = DateTime.UtcNow.ToString("O"),
                entries = new List<AssetCatalogEntry>(entries)
            };
            return JsonUtility.ToJson(doc, true);
        }

        /// <summary>Replaces catalog entries from a JSON string produced by ToJson().</summary>
        public void LoadFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                entries.Clear();
                return;
            }

            AssetCatalogJsonDocument doc = JsonUtility.FromJson<AssetCatalogJsonDocument>(json);
            if (doc == null)
            {
                throw new InvalidOperationException("Failed to deserialize AssetCatalogJsonDocument.");
            }

            schemaVersion = string.IsNullOrEmpty(doc.schemaVersion) ? "1.0" : doc.schemaVersion;
            entries = doc.entries ?? new List<AssetCatalogEntry>();
        }

        private static bool ContainsIgnoreCase(List<string> list, string target)
        {
            if (list == null)
            {
                return false;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], target, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
