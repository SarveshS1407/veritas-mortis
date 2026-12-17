using System;
using UnityEngine;
using VeritasMortis.Core.Input;

namespace VeritasMortis.Investigation.Interaction
{
    /// <summary>
    /// Modular camera raycast detector with range clamping, LayerMask filtering, priority resolution,
    /// focus enter/exit events, and safe interaction cancellation. Zero per-frame heap allocations.
    /// </summary>
    public sealed class InteractionDetector : MonoBehaviour
    {
        private const int MaxHits = 16;

        [Header("Detection Settings")]
        [SerializeField] private Camera sourceCamera;
        [SerializeField] private float defaultMaxDistance = 3.0f;
        [SerializeField] private float sphereCastRadius = 0.08f;
        [SerializeField] private LayerMask interactableLayers = ~0;
        [SerializeField] private LayerMask occlusionLayers = ~0;

        private readonly RaycastHit[] hitBuffer = new RaycastHit[MaxHits];
        private IInteractable currentFocus;
        private bool interactionLocked;

        public IInteractable CurrentFocus => currentFocus;
        public bool HasFocus => currentFocus != null;

        public event Action<IInteractable> OnFocusChanged;
        public event Action<IInteractable, InteractionPromptData> OnInteractionTriggered;

        /// <summary>Injects camera and mask settings programmatically (for exploration rig & tests).</summary>
        public void Configure(Camera cam, float maxDist = 3.0f, float radius = 0.08f, LayerMask? layers = null)
        {
            sourceCamera = cam;
            defaultMaxDistance = Mathf.Max(0.5f, maxDist);
            sphereCastRadius = Mathf.Max(0f, radius);
            if (layers.HasValue)
            {
                interactableLayers = layers.Value;
            }
        }

        /// <summary>Safely cancels current focus and locks detection during inspection overlays or pause.</summary>
        public void SetInteractionLocked(bool locked)
        {
            interactionLocked = locked;
            if (interactionLocked)
            {
                ClearFocus();
            }
        }

        /// <summary>Performs a deterministic ray/sphere sweep and updates focused interactable by priority and distance.</summary>
        public IInteractable ScanNow()
        {
            if (interactionLocked)
            {
                ClearFocus();
                return null;
            }

            Camera cam = sourceCamera != null ? sourceCamera : Camera.main;
            if (cam == null)
            {
                ClearFocus();
                return null;
            }

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            int hitCount = sphereCastRadius > 0.001f
                ? Physics.SphereCastNonAlloc(ray, sphereCastRadius, hitBuffer, defaultMaxDistance, interactableLayers, QueryTriggerInteraction.Collide)
                : Physics.RaycastNonAlloc(ray, hitBuffer, defaultMaxDistance, interactableLayers, QueryTriggerInteraction.Collide);

            IInteractable best = null;
            int bestPriority = int.MinValue;
            float bestDist = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = hitBuffer[i];
                if (hit.collider == null) continue;

                IInteractable candidate = hit.collider.GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract) continue;

                float allowedDist = Mathf.Min(defaultMaxDistance, candidate.MaxInteractionDistance);
                if (hit.distance > allowedDist) continue;

                // Ensure solid walls do not allow interacting through architecture
                if (IsOccluded(ray.origin, hit.point, hit.collider)) continue;

                int prio = candidate.InteractionPriority;
                if (best == null || prio > bestPriority || (prio == bestPriority && hit.distance < bestDist))
                {
                    best = candidate;
                    bestPriority = prio;
                    bestDist = hit.distance;
                }
            }

            SetFocus(best);
            return currentFocus;
        }

        /// <summary>Attempts to trigger interaction on the currently focused object.</summary>
        public bool TryInteractWithFocused()
        {
            if (interactionLocked || currentFocus == null || !currentFocus.CanInteract)
            {
                return false;
            }

            if (currentFocus.Interact(gameObject))
            {
                OnInteractionTriggered?.Invoke(currentFocus, currentFocus.GetPromptData());
                return true;
            }

            return false;
        }

        public void ClearFocus()
        {
            SetFocus(null);
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (VeritasInputService.Instance.CurrentContext != InputContext.Gameplay)
            {
                ClearFocus();
                return;
            }

            ScanNow();

            if (currentFocus != null &&
                (VeritasInputService.Instance.GetActionDown(VeritasInputAction.Interact)
                 || VeritasInputService.Instance.GetActionDown(VeritasInputAction.Inspect)))
            {
                TryInteractWithFocused();
            }
        }

        private void OnDisable()
        {
            ClearFocus();
        }

        private void SetFocus(IInteractable next)
        {
            if (ReferenceEquals(currentFocus, next))
            {
                return;
            }

            if (currentFocus != null)
            {
                currentFocus.OnFocusExit();
            }

            currentFocus = next;
            if (currentFocus != null)
            {
                currentFocus.OnFocusEnter();
            }

            OnFocusChanged?.Invoke(currentFocus);
        }

        private bool IsOccluded(Vector3 origin, Vector3 targetPoint, Collider targetCollider)
        {
            Vector3 delta = targetPoint - origin;
            float dist = delta.magnitude;
            if (dist <= 0.05f) return false;

            if (Physics.Raycast(origin, delta / dist, out RaycastHit occ, dist - 0.03f, occlusionLayers, QueryTriggerInteraction.Ignore))
            {
                if (occ.collider != null && occ.collider != targetCollider && !occ.collider.transform.IsChildOf(targetCollider.transform.root))
                {
                    return occ.collider.GetComponentInParent<IInteractable>() == null;
                }
            }

            return false;
        }
    }
}
