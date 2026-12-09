using UnityEngine;
using UnityEngine.UI;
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
        [SerializeField] private float baseLampIntensity = 2.85f;
        [SerializeField] private float lampFlickerAmplitude = 0.22f;

        [Header("Horror Atmosphere Layers")]
        [SerializeField] private ParticleSystem dustMotes;
        [SerializeField] private RawImage filmGrainOverlay;
        [SerializeField] private Image bloodSeepageOverlay;
        [SerializeField] private Image transitionFlashOverlay;
        [SerializeField] private float mouseParallaxStrength = 0.045f;

        private Vector3 baseCameraPosition;
        private Quaternion baseCameraRotation;
        private bool hasBaseCameraPose;
        private MaterialPropertyBlock rainPropertyBlock;
        private Vector2 rainOffset;
        private bool reducedMotion;
        private bool filmGrainEnabled = true;
        private float transitionDistortionTimer;
        private float seepageProgress;
        private Vector2 smoothedParallax;

        private void Awake()
        {
            CacheBaseCameraPose();
            rainPropertyBlock = new MaterialPropertyBlock();
            var settings = UserSettingsService.Load();
            reducedMotion = settings.reducedMotion;
            filmGrainEnabled = settings.filmGrainEnabled;
            ApplyReducedMotionState();
            ApplyFilmGrainVisibility();
        }

        /// <summary>Updates the reduced motion flag immediately when toggled in Settings.</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            ApplyReducedMotionState();
        }

        /// <summary>Toggles subtle animated 35mm film grain overlay.</summary>
        public void SetFilmGrainEnabled(bool enabled)
        {
            filmGrainEnabled = enabled;
            ApplyFilmGrainVisibility();
        }

        /// <summary>Triggers a brief dark crimson distortion pulse during menu page transitions.</summary>
        public void TriggerPageDistortion()
        {
            if (reducedMotion || transitionFlashOverlay == null)
            {
                return;
            }

            transitionDistortionTimer = 0.22f;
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

        private void ApplyFilmGrainVisibility()
        {
            if (filmGrainOverlay != null)
            {
                filmGrainOverlay.enabled = filmGrainEnabled;
            }
        }

        private void ApplyReducedMotionState()
        {
            if (dustMotes != null)
            {
                if (reducedMotion) dustMotes.Pause(true);
                else if (!dustMotes.isPlaying && Application.isPlaying) dustMotes.Play(true);
            }

            if (transitionFlashOverlay != null && reducedMotion)
            {
                var c = transitionFlashOverlay.color;
                c.a = 0f;
                transitionFlashOverlay.color = c;
                transitionDistortionTimer = 0f;
            }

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

            if (bloodSeepageOverlay != null)
            {
                var c = bloodSeepageOverlay.color;
                c.a = 0.34f;
                bloodSeepageOverlay.color = c;
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion)
            {
                return;
            }

            float t = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;

            if (hasBaseCameraPose && targetCamera != null)
            {
                float nx = Screen.width > 0 ? Mathf.Clamp((Input.mousePosition.x / Screen.width) * 2f - 1f, -1f, 1f) : 0f;
                float ny = Screen.height > 0 ? Mathf.Clamp((Input.mousePosition.y / Screen.height) * 2f - 1f, -1f, 1f) : 0f;
                smoothedParallax = Vector2.Lerp(smoothedParallax, new Vector2(nx, ny), Mathf.Clamp01(dt * 2.2f));

                float sx = Mathf.Sin(t * cameraDriftSpeed);
                float sy = Mathf.Sin(t * cameraDriftSpeed * 0.73f + 1.1f);
                float sz = Mathf.Cos(t * cameraDriftSpeed * 0.52f);
                targetCamera.localPosition = baseCameraPosition + new Vector3(
                    sx * cameraDriftAmplitude.x + smoothedParallax.x * mouseParallaxStrength,
                    sy * cameraDriftAmplitude.y + smoothedParallax.y * mouseParallaxStrength * 0.5f,
                    sz * cameraDriftAmplitude.z);

                float yaw = Mathf.Sin(t * cameraDriftSpeed * 0.65f) * 0.42f + smoothedParallax.x * 0.65f;
                float pitch = Mathf.Cos(t * cameraDriftSpeed * 0.48f) * 0.22f - smoothedParallax.y * 0.35f;
                targetCamera.localRotation = baseCameraRotation * Quaternion.Euler(pitch, yaw, 0f);
            }

            if (rainOverlayRenderer != null)
            {
                rainOffset += rainScrollSpeed * dt;
                rainOffset.x = Mathf.Repeat(rainOffset.x, 1f);
                rainOffset.y = Mathf.Repeat(rainOffset.y, 1f);
                rainOverlayRenderer.GetPropertyBlock(rainPropertyBlock);
                rainPropertyBlock.SetVector("_MainTex_ST", new Vector4(2.2f, 2.0f, rainOffset.x, rainOffset.y));
                rainOverlayRenderer.SetPropertyBlock(rainPropertyBlock);
            }

            if (deskLampLight != null)
            {
                float wave = Mathf.Sin(t * 2.1f) * 0.60f + Mathf.Sin(t * 6.3f) * 0.40f;
                // Ominous periodic voltage dip every ~7.5s
                float dipPhase = Mathf.Repeat(t, 7.5f);
                float dip = (dipPhase > 6.95f && dipPhase < 7.18f) ? -0.55f * Mathf.Sin((dipPhase - 6.95f) / 0.23f * Mathf.PI) : 0f;
                deskLampLight.intensity = Mathf.Max(1.2f, baseLampIntensity + wave * lampFlickerAmplitude + dip);
            }

            if (filmGrainOverlay != null && filmGrainEnabled)
            {
                var r = filmGrainOverlay.uvRect;
                r.x = Mathf.Repeat(r.x + dt * 3.7f, 1f);
                r.y = Mathf.Repeat(r.y + dt * 5.3f, 1f);
                filmGrainOverlay.uvRect = r;
            }

            if (bloodSeepageOverlay != null)
            {
                seepageProgress = Mathf.Min(1f, seepageProgress + dt * 0.045f);
                float breath = 0.05f * Mathf.Sin(t * 0.42f);
                var c = bloodSeepageOverlay.color;
                c.a = Mathf.Clamp01(0.26f + 0.24f * seepageProgress + breath);
                bloodSeepageOverlay.color = c;
            }

            if (transitionFlashOverlay != null && transitionDistortionTimer > 0f)
            {
                transitionDistortionTimer = Mathf.Max(0f, transitionDistortionTimer - dt);
                float u = transitionDistortionTimer / 0.22f;
                var c = transitionFlashOverlay.color;
                c.a = u * u * 0.28f;
                transitionFlashOverlay.color = c;
            }
        }
    }
}
