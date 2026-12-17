using System;
using UnityEngine;

namespace VeritasMortis.UI.CaseArchive
{
    /// <summary>Purposeful diegetic camera framing presets inside the 3D Case Archive vault.</summary>
    public enum CaseArchiveViewMode
    {
        RoomOverview = 0,
        FilingCabinetBrowse = 1,
        DrawerInspect = 2,
        DossierDeskView = 3,
        DocumentZoom = 4,
        PhotoZoom = 5,
        ConfirmAssignment = 6
    }

    /// <summary>Serialized camera pose definition for a Case Archive framing state.</summary>
    [Serializable]
    public struct CaseArchiveCameraPose
    {
        public CaseArchiveViewMode mode;
        public Vector3 position;
        public Vector3 lookAtTarget;
        public float fieldOfView;
    }

    /// <summary>
    /// Smooth, physics-weighted camera choreography controller for the 3D Case Archive.
    /// Transitions cleanly between wide room overview, cabinet browsing, drawer inspection,
    /// open desk dossier reading, document/photo zoom, and case confirmation.
    /// Strictly honors Reduced Motion (instant framing snaps and zero breathing sway).
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class CaseArchiveCameraController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float transitionSpeed = 5.2f;
        [SerializeField] private float swayAmplitudeMeters = 0.008f;
        [SerializeField] private float swayFrequency = 0.35f;
        [SerializeField] private CaseArchiveCameraPose[] poses = new CaseArchiveCameraPose[0];

        private CaseArchiveViewMode currentMode = CaseArchiveViewMode.FilingCabinetBrowse;
        private Vector3 targetPos;
        private Quaternion targetRot = Quaternion.identity;
        private float targetFov = 46f;
        private Vector3 smoothedPos;
        private Quaternion smoothedRot = Quaternion.identity;
        private float smoothedFov = 46f;
        private bool initialized;
        private bool reducedMotion;

        public CaseArchiveViewMode CurrentMode => currentMode;
        public bool IsReducedMotion => reducedMotion;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = GetComponent<Camera>();
            }

            ApplyViewTarget(currentMode, instant: true);
        }

        /// <summary>Configures the camera reference and all 7 diegetic framing poses from the scene builder.</summary>
        public void Configure(Camera cam, CaseArchiveCameraPose[] authoredPoses)
        {
            targetCamera = cam != null ? cam : GetComponent<Camera>();
            poses = authoredPoses ?? new CaseArchiveCameraPose[0];
            initialized = false;
            ApplyViewTarget(currentMode, instant: true);
        }

        /// <summary>Toggles Reduced Motion accessibility mode (snaps pose cleanly and zeroes sway).</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                SnapToTarget();
            }
        }

        /// <summary>Transitions the archive camera to the requested framing mode.</summary>
        public void SetView(CaseArchiveViewMode mode, bool instant = false)
        {
            currentMode = mode;
            ApplyViewTarget(mode, instant || reducedMotion);
        }

        /// <summary>Immediately snaps the camera transform and FOV to the current target pose (used by QA capture).</summary>
        public void SnapToTarget()
        {
            ApplyViewTarget(currentMode, instant: true);
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                return;
            }

            if (!initialized)
            {
                ApplyViewTarget(currentMode, instant: true);
                return;
            }

            float dt = Time.unscaledDeltaTime;
            if (reducedMotion)
            {
                smoothedPos = targetPos;
                smoothedRot = targetRot;
                smoothedFov = targetFov;
            }
            else
            {
                float t = 1f - Mathf.Exp(-transitionSpeed * dt);
                smoothedPos = Vector3.Lerp(smoothedPos, targetPos, t);
                smoothedRot = Quaternion.Slerp(smoothedRot, targetRot, t);
                smoothedFov = Mathf.Lerp(smoothedFov, targetFov, t);
            }

            Vector3 finalPos = smoothedPos;
            if (!reducedMotion && swayAmplitudeMeters > 0.0001f)
            {
                float time = Time.unscaledTime * swayFrequency;
                float swayScale = (currentMode == CaseArchiveViewMode.DocumentZoom || currentMode == CaseArchiveViewMode.PhotoZoom) ? 0.20f : 1.0f;
                finalPos.x += Mathf.Sin(time * 1.13f) * swayAmplitudeMeters * swayScale;
                finalPos.y += Mathf.Cos(time * 0.87f) * swayAmplitudeMeters * 0.65f * swayScale;
            }

            targetCamera.transform.position = finalPos;
            targetCamera.transform.rotation = smoothedRot;
            targetCamera.fieldOfView = smoothedFov;
        }

        private void ApplyViewTarget(CaseArchiveViewMode mode, bool instant)
        {
            if (TryFindPose(mode, out CaseArchiveCameraPose pose))
            {
                targetPos = pose.position;
                Vector3 dir = pose.lookAtTarget - pose.position;
                targetRot = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir.normalized, Vector3.up) : Quaternion.identity;
                targetFov = Mathf.Clamp(pose.fieldOfView, 24f, 68f);
            }

            if (instant || !initialized)
            {
                smoothedPos = targetPos;
                smoothedRot = targetRot;
                smoothedFov = targetFov;
                initialized = true;

                if (targetCamera != null)
                {
                    targetCamera.transform.position = smoothedPos;
                    targetCamera.transform.rotation = smoothedRot;
                    targetCamera.fieldOfView = smoothedFov;
                }
            }
        }

        private bool TryFindPose(CaseArchiveViewMode mode, out CaseArchiveCameraPose found)
        {
            if (poses != null)
            {
                for (int i = 0; i < poses.Length; i++)
                {
                    if (poses[i].mode == mode)
                    {
                        found = poses[i];
                        return true;
                    }
                }
            }

            found = default;
            return false;
        }
    }
}
