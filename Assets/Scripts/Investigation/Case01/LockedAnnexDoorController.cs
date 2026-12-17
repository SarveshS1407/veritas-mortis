using UnityEngine;

namespace VeritasMortis.Investigation.Case01
{
    /// <summary>
    /// Controls Annex Room B-04's heavy solid-oak door hinge swing and lock state.
    /// Smoothly swings open (+88 degrees around Y) into Annex B-04 when Arthur Vance unbolts it,
    /// allowing seamless first-person entry into the crime scene while respecting Reduced Motion.
    /// </summary>
    public sealed class LockedAnnexDoorController : MonoBehaviour
    {
        [SerializeField] private float openAngleDegrees = 88f;
        [SerializeField] private float swingSpeed = 4.8f;
        [SerializeField] private Collider blockingCollider;

        private Quaternion closedRot;
        private float currentOpen;
        private float targetOpen;
        private bool initialized;
        private bool reducedMotion;

        public bool IsOpen => targetOpen > 0.5f;
        public float OpenAmount => currentOpen;

        private void Awake()
        {
            CachePose();
        }

        public void Configure(Collider doorCollider, float openDegrees = 88f)
        {
            blockingCollider = doorCollider;
            openAngleDegrees = openDegrees;
            CachePose();
        }

        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                currentOpen = targetOpen;
                ApplyRotation();
            }
        }

        public void SetOpen(bool open, bool instant = false)
        {
            CachePose();
            targetOpen = open ? 1f : 0f;
            if (blockingCollider != null)
            {
                blockingCollider.enabled = !open;
            }

            if (instant || reducedMotion)
            {
                currentOpen = targetOpen;
                ApplyRotation();
            }
        }

        public bool ToggleDoor()
        {
            SetOpen(!IsOpen, instant: false);
            return IsOpen;
        }

        private void Update()
        {
            if (!initialized) CachePose();
            if (Mathf.Abs(currentOpen - targetOpen) <= 0.0005f) return;

            if (reducedMotion)
            {
                currentOpen = targetOpen;
            }
            else
            {
                float t = 1f - Mathf.Exp(-swingSpeed * Time.unscaledDeltaTime);
                currentOpen = Mathf.Lerp(currentOpen, targetOpen, t);
                if (Mathf.Abs(currentOpen - targetOpen) <= 0.001f) currentOpen = targetOpen;
            }

            ApplyRotation();
        }

        private void CachePose()
        {
            if (initialized) return;
            closedRot = transform.localRotation;
            initialized = true;
        }

        private void ApplyRotation()
        {
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(currentOpen), 2.2f);
            transform.localRotation = closedRot * Quaternion.Euler(0f, openAngleDegrees * eased, 0f);
        }
    }
}
