using System;
using System.Collections.Generic;
using UnityEngine;

namespace VeritasMortis.Core.Assets
{
    /// <summary>
    /// Serializable sidecar metadata emitted by Tools/AssetPipeline/veritas_asset_pipeline.py
    /// (<asset>.assetmeta.json) and consumed by VeritasPrefabFactory and AssetCatalogDatabase.
    /// </summary>
    [Serializable]
    public sealed class AssetSidecarMetadata
    {
        public string schemaVersion = "1.0";
        public string assetId = string.Empty;
        public string displayName = string.Empty;
        public string category = "prop";
        public string sourceTool = "sculta";
        public string[] environmentFamilies = Array.Empty<string>();
        public string[] roomTags = Array.Empty<string>();
        public string modelFile = string.Empty;
        public string[] lodFiles = Array.Empty<string>();
        public string colliderMode = "box";
        public string colliderFile = string.Empty;
        public float[] boundsSizeMeters = new float[3];
        public float[] boundsMinMeters = new float[3];
        public int triCountLod0;
        public string[] materials = Array.Empty<string>();
        public bool isStatic = true;
        public bool generateLightmapUv2 = true;
        public string licenseSource = "ProjectOriginal";
        public string budgetExceptionReason = string.Empty;
        public string verifiedUtc = string.Empty;
    }

    /// <summary>
    /// Single registered production asset record stored inside AssetCatalogDatabase
    /// and mirrored to Assets/Data/AssetCatalog/asset_catalog.json.
    /// </summary>
    [Serializable]
    public sealed class AssetCatalogEntry
    {
        public string assetId = string.Empty;
        public string displayName = string.Empty;
        public string category = "prop";
        public string sourceTool = "sculta";
        public List<string> environmentFamilies = new List<string>();
        public List<string> roomTags = new List<string>();
        public string modelAssetPath = string.Empty;
        public string prefabAssetPath = string.Empty;
        public string prefabGuid = string.Empty;
        public Vector3 boundsSizeMeters = Vector3.zero;
        public int triCountLod0;
        public int lodCount = 1;
        public string colliderMode = "box";
        public List<string> materialIds = new List<string>();
        public bool hasLightmapUv2;
        public string licenseSource = "ProjectOriginal";
        public string budgetExceptionReason = string.Empty;
        public string verifiedUtc = string.Empty;
    }

    /// <summary>
    /// JSON serialization wrapper for asset_catalog.json.
    /// </summary>
    [Serializable]
    public sealed class AssetCatalogJsonDocument
    {
        public string schemaVersion = "1.0";
        public string updatedUtc = string.Empty;
        public List<AssetCatalogEntry> entries = new List<AssetCatalogEntry>();
    }
}
