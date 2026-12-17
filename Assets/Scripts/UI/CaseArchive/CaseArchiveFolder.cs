using System.Collections.Generic;
using UnityEngine;
using VeritasMortis.Core;

namespace VeritasMortis.UI.CaseArchive
{
    /// <summary>
    /// Controls the physical articulated manila case folder on the oak examination desk:
    /// smooth spine-hinged cover opening/closing, case-swap lift motion, dynamic typed document &
    /// silver-gelatin crime-scene photo textures, and status-colored archival wax seal.
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class CaseArchiveFolder : MonoBehaviour
    {
        [SerializeField] private Transform frontCoverPivot;
        [SerializeField] private Renderer documentPageRenderer;
        [SerializeField] private Renderer photoPrintRenderer;
        [SerializeField] private Renderer frontCoverRenderer;
        [SerializeField] private float openCoverAngleDegrees = 172f;
        [SerializeField] private Vector3 hingeAxisLocal = new Vector3(0f, 0f, 1f);
        [SerializeField] private float openSpeed = 6.0f;

        private Quaternion closedCoverRot;
        private Vector3 restDeskLocalPos;
        private bool initialized;
        private float currentOpen;
        private float targetOpen;
        private float swapBounceTimer;
        private bool reducedMotion;
        private Material runtimeDocMat;
        private Material runtimePhotoMat;
        private Material runtimeSealMat;
        private readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>();

        public float OpenAmount => currentOpen;
        public bool IsOpen => targetOpen > 0.5f;

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void OnDestroy()
        {
            DestroyRuntimeMaterial(ref runtimeDocMat);
            DestroyRuntimeMaterial(ref runtimePhotoMat);
            DestroyRuntimeMaterial(ref runtimeSealMat);
        }

        /// <summary>Wires sub-mesh transforms and renderers from the scene builder.</summary>
        public void Configure(
            Transform coverPivot,
            Renderer docRenderer,
            Renderer photoRenderer,
            Renderer coverRenderer,
            Vector3 localHingeAxis,
            float openDegrees = 172f)
        {
            frontCoverPivot = coverPivot;
            documentPageRenderer = docRenderer;
            photoPrintRenderer = photoRenderer;
            frontCoverRenderer = coverRenderer;
            hingeAxisLocal = localHingeAxis.sqrMagnitude > 0.001f ? localHingeAxis.normalized : Vector3.forward;
            openCoverAngleDegrees = openDegrees;
            initialized = false;
            InitializeIfNeeded();
        }

        /// <summary>Enables or disables Reduced Motion (snaps folder cover & disables swap bounce).</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                swapBounceTimer = 0f;
                currentOpen = targetOpen;
                ApplyTransform();
            }
        }

        /// <summary>Opens or closes the physical manila dossier cover flat onto the oak desk blotter.</summary>
        public void SetOpen(bool open, bool instant = false)
        {
            InitializeIfNeeded();
            targetOpen = open ? 1f : 0f;
            if (instant || reducedMotion)
            {
                currentOpen = targetOpen;
                ApplyTransform();
            }
        }

        /// <summary>Triggers a subtle physical settle motion when a new folder is placed onto the desk blotter.</summary>
        public void TriggerFolderPlaceMotion()
        {
            InitializeIfNeeded();
            if (!reducedMotion)
            {
                swapBounceTimer = 0.28f;
            }
        }

        /// <summary>Updates the 3D folder's live typed document sheet, clipped evidence photo, and wax seal color.</summary>
        public void ApplyCaseVisuals(CaseDescriptor descriptor, CaseStatus effectiveStatus, int pageIndex, int photoIndex)
        {
            InitializeIfNeeded();
            if (descriptor == null)
            {
                return;
            }

            string docKey = descriptor.Documents.Count > 0
                ? descriptor.Documents[Mathf.Clamp(pageIndex, 0, descriptor.Documents.Count - 1)].textureResourceKey
                : "tex_ca_doc_sealed";
            string photoKey = descriptor.Photographs.Count > 0
                ? descriptor.Photographs[Mathf.Clamp(photoIndex, 0, descriptor.Photographs.Count - 1)].textureResourceKey
                : "tex_ca_photo_sealed";

            ApplyTextureToRenderer(documentPageRenderer, ref runtimeDocMat, LoadCachedTexture(docKey), 0.08f, new Color(0.84f, 0.81f, 0.76f, 1f), flipUv180: false);
            ApplyTextureToRenderer(photoPrintRenderer, ref runtimePhotoMat, LoadCachedTexture(photoKey), 0.36f, new Color(0.88f, 0.86f, 0.82f, 1f), flipUv180: true);

            // Tint the embossed archival wax seal on the front cover by status
            if (frontCoverRenderer != null)
            {
                Material[] mats = frontCoverRenderer.sharedMaterials;
                if (mats != null && mats.Length >= 3 && mats[2] != null)
                {
                    if (runtimeSealMat == null)
                    {
                        runtimeSealMat = new Material(mats[2]) { hideFlags = HideFlags.HideAndDontSave };
                        mats[2] = runtimeSealMat;
                        frontCoverRenderer.sharedMaterials = mats;
                    }

                    runtimeSealMat.color = GetSealColor(effectiveStatus);
                }
            }
        }

        /// <summary>Loads and caches an archival document or crime-scene photo texture from Resources/CaseArchive.</summary>
        public Texture2D LoadCachedTexture(string resourceKey)
        {
            if (string.IsNullOrWhiteSpace(resourceKey))
            {
                return null;
            }

            if (textureCache.TryGetValue(resourceKey, out Texture2D cached))
            {
                return cached;
            }

            var loaded = Resources.Load<Texture2D>("CaseArchive/" + resourceKey);
            textureCache[resourceKey] = loaded;
            return loaded;
        }

        private void Update()
        {
            if (!initialized)
            {
                InitializeIfNeeded();
            }

            bool dirty = false;
            float dt = Time.unscaledDeltaTime;

            if (Mathf.Abs(currentOpen - targetOpen) > 0.0005f)
            {
                if (reducedMotion)
                {
                    currentOpen = targetOpen;
                }
                else
                {
                    float t = 1f - Mathf.Exp(-openSpeed * dt);
                    currentOpen = Mathf.Lerp(currentOpen, targetOpen, t);
                    if (Mathf.Abs(currentOpen - targetOpen) <= 0.001f)
                    {
                        currentOpen = targetOpen;
                    }
                }
                dirty = true;
            }

            if (swapBounceTimer > 0f)
            {
                swapBounceTimer = Mathf.Max(0f, swapBounceTimer - dt);
                dirty = true;
            }

            if (dirty)
            {
                ApplyTransform();
            }
        }

        private void InitializeIfNeeded()
        {
            if (initialized)
            {
                return;
            }

            restDeskLocalPos = transform.localPosition;
            if (frontCoverPivot != null)
            {
                closedCoverRot = frontCoverPivot.localRotation;
            }

            initialized = true;
        }

        private void ApplyTransform()
        {
            if (frontCoverPivot != null)
            {
                float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(currentOpen), 2.4f);
                Quaternion delta = Quaternion.AngleAxis(openCoverAngleDegrees * eased, hingeAxisLocal);
                frontCoverPivot.localRotation = closedCoverRot * delta;
            }

            float liftY = 0f;
            if (swapBounceTimer > 0f && !reducedMotion)
            {
                float norm = swapBounceTimer / 0.28f;
                liftY = Mathf.Sin(norm * Mathf.PI) * 0.045f;
            }

            transform.localPosition = restDeskLocalPos + new Vector3(0f, liftY, 0f);
        }

        private static void ApplyTextureToRenderer(Renderer target, ref Material matSlot, Texture2D tex, float smoothness, Color tint, bool flipUv180)
        {
            if (target == null || tex == null)
            {
                return;
            }

            if (matSlot == null)
            {
                Shader std = Shader.Find("Standard");
                matSlot = std != null ? new Material(std) : new Material(target.sharedMaterial);
                matSlot.hideFlags = HideFlags.HideAndDontSave;
                matSlot.SetFloat("_Glossiness", smoothness);
                matSlot.SetFloat("_Metallic", 0f);
                target.sharedMaterial = matSlot;
            }

            matSlot.mainTexture = tex;
            matSlot.color = tint;
            matSlot.mainTextureScale = flipUv180 ? new Vector2(-1f, 1f) : Vector2.one;
            matSlot.mainTextureOffset = flipUv180 ? new Vector2(1f, 0f) : Vector2.zero;
        }

        private static Color GetSealColor(CaseStatus status)
        {
            switch (status)
            {
                case CaseStatus.Available: return new Color(0.68f, 0.50f, 0.19f, 1f);
                case CaseStatus.InProgress: return new Color(0.58f, 0.10f, 0.08f, 1f);
                case CaseStatus.Completed: return new Color(0.24f, 0.44f, 0.33f, 1f);
                default: return new Color(0.26f, 0.22f, 0.22f, 1f);
            }
        }

        private static void DestroyRuntimeMaterial(ref Material mat)
        {
            if (mat == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(mat);
            }
            else
            {
                DestroyImmediate(mat);
            }

            mat = null;
        }
    }
}
