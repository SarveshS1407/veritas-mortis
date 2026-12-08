using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Drives restrained 3D Main Menu environmental motion (rain scroll, gentle camera drift, warm lamp variation)
    /// while obeying the user's Reduced Motion accessibility setting.
    /// </summary>
    public sealed class MainMenuAtmosphereController : MonoBehaviour
    {
        [Header("Camera Drift")]
        [SerializeField] private Transform targetCamera;
        [SerializeField] private Vector3 cameraDriftAmplitude = new Vector3(0.035f, 0.018f, 0.015f);
        [SerializeField] private float cameraDriftSpeed = 0.28f;

        [Header("Rain Window")]
        [SerializeField] private Renderer rainOverlayRenderer;
        [SerializeField] private Vector2 rainScrollSpeed = new Vector2(-0.08f, 0.55f);

        [Header("Desk Lamp Subtle Flicker")]
        [SerializeField] private Light deskLampLight;
        [SerializeField] private float baseLampIntensity = 3.1f;
        [SerializeField] private float lampFlickerAmplitude = 0.14f;

        private Vector3 baseCameraPosition;
        private Quaternion baseCameraRotation;
        private bool hasBaseCameraPose;
        private MaterialPropertyBlock rainPropertyBlock;
        private Vector2 rainOffset;
        private bool reducedMotion;

        private void Awake()
        {
            CacheBaseCameraPose();
            rainPropertyBlock = new MaterialPropertyBlock();
            reducedMotion = UserSettingsService.Load().reducedMotion;
            ApplyReducedMotionState();
        }

        /// <summary>Updates the reduced motion flag immediately when toggled in Settings.</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            ApplyReducedMotionState();
        }

        private void CacheBaseCameraPose()
        {
            if (targetCamera == null && Camera.main != null)
            {
                targetCamera = Camera.main.transform;
            }

            if (targetCamera != null && !hasBaseCameraPose)
            {
                baseCameraPosition = targetCamera.localPosition;
                baseCameraRotation = targetCamera.localRotation;
                hasBaseCameraPose = true;
            }
        }

        private void ApplyReducedMotionState()
        {
            if (!reducedMotion)
            {
                return;
            }

            if (hasBaseCameraPose && targetCamera != null)
            {
                targetCamera.localPosition = baseCameraPosition;
                targetCamera.localRotation = baseCameraRotation;
            }

            if (deskLampLight != null)
            {
                deskLampLight.intensity = baseLampIntensity;
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion)
            {
                return;
            }

            float t = Time.unscaledTime;

            if (hasBaseCameraPose && targetCamera != null)
            {
                float sx = Mathf.Sin(t * cameraDriftSpeed);
                float sy = Mathf.Sin(t * cameraDriftSpeed * 0.73f + 1.1f);
                float sz = Mathf.Cos(t * cameraDriftSpeed * 0.52f);
                targetCamera.localPosition = baseCameraPosition + new Vector3(
                    sx * cameraDriftAmplitude.x,
                    sy * cameraDriftAmplitude.y,
                    sz * cameraDriftAmplitude.z);

                float yaw = Mathf.Sin(t * cameraDriftSpeed * 0.65f) * 0.42f;
                float pitch = Mathf.Cos(t * cameraDriftSpeed * 0.48f) * 0.22f;
                targetCamera.localRotation = baseCameraRotation * Quaternion.Euler(pitch, yaw, 0f);
            }

            if (rainOverlayRenderer != null)
            {
                rainOffset += rainScrollSpeed * Time.unscaledDeltaTime;
                rainOffset.x = Mathf.Repeat(rainOffset.x, 1f);
                rainOffset.y = Mathf.Repeat(rainOffset.y, 1f);
                rainOverlayRenderer.GetPropertyBlock(rainPropertyBlock);
                rainPropertyBlock.SetVector("_MainTex_ST", new Vector4(2.2f, 2.0f, rainOffset.x, rainOffset.y));
                rainOverlayRenderer.SetPropertyBlock(rainPropertyBlock);
            }

            if (deskLampLight != null)
            {
                float wave = Mathf.Sin(t * 2.1f) * 0.65f + Mathf.Sin(t * 5.7f) * 0.35f;
                deskLampLight.intensity = baseLampIntensity + wave * lampFlickerAmplitude;
            }
        }
    }
}
