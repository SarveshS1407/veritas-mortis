using UnityEngine;

namespace VeritasMortis.UI.CaseArchive
{
    /// <summary>
    /// Controls an individual physical 3D steel filing-cabinet drawer with physics-weighted slide animation,
    /// locked-drawer brass latch rattle feedback, and mouse-hover highlight cues.
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class CaseArchiveDrawer : MonoBehaviour
    {
        [SerializeField] private int drawerIndex;
        [SerializeField] private string linkedCaseId = string.Empty;
        [SerializeField] private Vector3 pullDirectionLocal = new Vector3(0f, 0f, 1f);
        [SerializeField] private float pullDistanceMeters = 0.34f;
        [SerializeField] private float slideSpeed = 6.5f;
        [SerializeField] private Renderer highlightRenderer;

        private Vector3 closedLocalPos;
        private bool initializedPos;
        private float currentOpen;
        private float targetOpen;
        private float rattleTimer;
        private bool isHovered;
        private bool reducedMotion;
        private Color baseEmission = Color.black;
        private MaterialPropertyBlock propBlock;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public int DrawerIndex => drawerIndex;
        public string LinkedCaseId => linkedCaseId;
        public float OpenAmount => currentOpen;
        public bool IsOpen => targetOpen > 0.5f;
        public bool IsHovered => isHovered;

        private void Awake()
        {
            CacheRestPose();
        }

        /// <summary>Configures drawer binding and motion parameters from the scene builder or runtime host.</summary>
        public void Configure(
            int index,
            string caseId,
            Vector3 localPullDir,
            float pullDistMeters = 0.34f,
            Renderer targetHighlightRenderer = null)
        {
            drawerIndex = index;
            linkedCaseId = caseId ?? string.Empty;
            pullDirectionLocal = localPullDir.sqrMagnitude > 0.001f ? localPullDir.normalized : Vector3.forward;
            pullDistanceMeters = Mathf.Clamp(pullDistMeters, 0.10f, 0.55f);
            highlightRenderer = targetHighlightRenderer != null ? targetHighlightRenderer : GetComponentInChildren<Renderer>();
            CacheRestPose();
        }

        /// <summary>Applies Reduced Motion accessibility mode (snaps transitions cleanly without rattle shake).</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                rattleTimer = 0f;
                currentOpen = targetOpen;
                ApplyTransform();
            }
        }

        /// <summary>Sets whether this filing drawer is pulled out or seated closed.</summary>
        public void SetOpen(bool open, bool instant = false)
        {
            CacheRestPose();
            targetOpen = open ? 1f : 0f;
            if (instant || reducedMotion)
            {
                currentOpen = targetOpen;
                ApplyTransform();
            }
        }

        /// <summary>Triggers a brief locked-latch rattle micro-impulse for sealed case drawers.</summary>
        public void TriggerLockedRattle()
        {
            if (reducedMotion)
            {
                return;
            }

            rattleTimer = 0.32f;
        }

        /// <summary>Applies subtle warm brass hover feedback to the drawer handle/face without allocating materials.</summary>
        public void SetHovered(bool hovered)
        {
            if (isHovered == hovered)
            {
                return;
            }

            isHovered = hovered;
            if (highlightRenderer == null)
            {
                return;
            }

            if (propBlock == null)
            {
                propBlock = new MaterialPropertyBlock();
            }

            highlightRenderer.GetPropertyBlock(propBlock);
            Color tint = hovered ? new Color(0.16f, 0.11f, 0.05f, 1f) : baseEmission;
            propBlock.SetColor(EmissionColorId, tint);
            highlightRenderer.SetPropertyBlock(propBlock);
        }

        private void Update()
        {
            if (!initializedPos)
            {
                CacheRestPose();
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
                    float t = 1f - Mathf.Exp(-slideSpeed * dt);
                    currentOpen = Mathf.Lerp(currentOpen, targetOpen, t);
                    if (Mathf.Abs(currentOpen - targetOpen) <= 0.001f)
                    {
                        currentOpen = targetOpen;
                    }
                }
                dirty = true;
            }

            if (rattleTimer > 0f)
            {
                rattleTimer = Mathf.Max(0f, rattleTimer - dt);
                dirty = true;
            }

            if (dirty)
            {
                ApplyTransform();
            }
        }

        private void CacheRestPose()
        {
            if (initializedPos)
            {
                return;
            }

            closedLocalPos = transform.localPosition;
            initializedPos = true;
        }

        private void ApplyTransform()
        {
            // Smooth ease-out curve for physical steel drawer inertia
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(currentOpen), 2.2f);
            float rattleOffset = 0f;
            if (rattleTimer > 0f && !reducedMotion)
            {
                rattleOffset = Mathf.Sin(rattleTimer * 58f) * 0.011f * (rattleTimer / 0.32f);
            }

            transform.localPosition = closedLocalPos + pullDirectionLocal * (eased * pullDistanceMeters + rattleOffset);
        }
    }
}
