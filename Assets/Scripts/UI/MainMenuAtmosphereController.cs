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
        [SerializeField] private ParticleSystem bloodDripParticles;
        [SerializeField] private Transform spreadingBloodPool;
        [SerializeField] private Light windowMoonlightLight;
        [SerializeField] private float baseWindowIntensity = 1.75f;
        [SerializeField] private MainMenuAudioController audioController;
        [SerializeField] private RawImage filmGrainOverlay;
        [SerializeField] private Image bloodSeepageOverlay;
        [SerializeField] private Image transitionFlashOverlay;
        [SerializeField] private float mouseParallaxStrength = 0.045f;
        [SerializeField] private Transform hangingLampTransform;
        [SerializeField] private float hangingLampSwayAngle = 2.4f;
        [SerializeField] private float hangingLampSwaySpeed = 0.68f;

        [Header("Cinematic Title Reveal")]
        [SerializeField] private Image introFadeOverlay;
        [SerializeField] private CanvasGroup titleCanvasGroup;
        [SerializeField] private CanvasGroup navCanvasGroup;
        [SerializeField] private Image titleBloodDripOverlay;

        private Vector3 baseCameraPosition;
        private Quaternion baseCameraRotation;
        private bool hasBaseCameraPose;
        private Quaternion baseHangingLampRotation;
        private bool hasBaseLampPose;
        private Vector3 baseBloodPoolScale;
        private bool hasBaseBloodPoolScale;
        private float revealElapsed;
        private bool revealComplete;
        private bool revealStingPlayed;
        private float nextLightningTime = 11.5f;
        private float lightningElapsed = -1f;
        private bool thunderQueued;
        private float thunderTriggerTime;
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

            if (hangingLampTransform != null && !hasBaseLampPose)
            {
                baseHangingLampRotation = hangingLampTransform.localRotation;
                hasBaseLampPose = true;
            }

            if (spreadingBloodPool != null && !hasBaseBloodPoolScale)
            {
                baseBloodPoolScale = spreadingBloodPool.localScale;
                hasBaseBloodPoolScale = true;
            }

            if (audioController == null && Application.isPlaying)
            {
                audioController = FindObjectOfType<MainMenuAudioController>();
            }
        }

        private void ApplyFilmGrainVisibility()
        {
            if (filmGrainOverlay != null)
            {
                filmGrainOverlay.enabled = filmGrainEnabled;
            }
        }

        /// <summary>Immediately finishes the opening title reveal (called on skip or Reduced Motion).</summary>
        public void CompleteRevealImmediately()
        {
            revealComplete = true;
            revealElapsed = 3f;
            if (introFadeOverlay != null)
            {
                var c = introFadeOverlay.color;
                c.a = 0f;
                introFadeOverlay.color = c;
                introFadeOverlay.raycastTarget = false;
            }
            if (titleCanvasGroup != null) titleCanvasGroup.alpha = 1f;
            if (navCanvasGroup != null) navCanvasGroup.alpha = 1f;
            if (titleBloodDripOverlay != null) titleBloodDripOverlay.fillAmount = 1f;
        }

        private void ApplyReducedMotionState()
        {
            if (dustMotes != null)
            {
                if (reducedMotion) dustMotes.Pause(true);
                else if (!dustMotes.isPlaying && Application.isPlaying) dustMotes.Play(true);
            }

            if (bloodDripParticles != null)
            {
                if (reducedMotion) bloodDripParticles.Pause(true);
                else if (!bloodDripParticles.isPlaying && Application.isPlaying) bloodDripParticles.Play(true);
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

            CompleteRevealImmediately();

            if (hasBaseCameraPose && targetCamera != null)
            {
                targetCamera.localPosition = baseCameraPosition;
                targetCamera.localRotation = baseCameraRotation;
            }

            if (deskLampLight != null)
            {
                deskLampLight.intensity = baseLampIntensity;
            }

            if (windowMoonlightLight != null)
            {
                windowMoonlightLight.intensity = baseWindowIntensity;
            }

            if (hasBaseLampPose && hangingLampTransform != null)
            {
                hangingLampTransform.localRotation = baseHangingLampRotation;
            }

            if (hasBaseBloodPoolScale && spreadingBloodPool != null)
            {
                spreadingBloodPool.localScale = baseBloodPoolScale;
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

            // Skippable cinematic opening title & blood-drip reveal (~1.6s total)
            if (!revealComplete)
            {
                if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
                {
                    CompleteRevealImmediately();
                }
                else
                {
                    if (!revealStingPlayed && audioController != null)
                    {
                        revealStingPlayed = true;
                        audioController.PlayRevealSting();
                    }

                    revealElapsed += dt;
                    if (introFadeOverlay != null)
                    {
                        var c = introFadeOverlay.color;
                        c.a = Mathf.Clamp01(1f - revealElapsed / 0.55f);
                        introFadeOverlay.color = c;
                        introFadeOverlay.raycastTarget = c.a > 0.05f;
                    }
                    if (titleCanvasGroup != null)
                    {
                        titleCanvasGroup.alpha = Mathf.Clamp01((revealElapsed - 0.22f) / 0.75f);
                    }
                    if (titleBloodDripOverlay != null)
                    {
                        titleBloodDripOverlay.fillAmount = Mathf.Clamp01((revealElapsed - 0.52f) / 1.05f);
                    }
                    if (navCanvasGroup != null)
                    {
                        navCanvasGroup.alpha = Mathf.Clamp01((revealElapsed - 0.85f) / 0.65f);
                    }
                    if (revealElapsed >= 1.65f)
                    {
                        CompleteRevealImmediately();
                    }
                }
            }

            // Slowly spreading blood stain decal on the workstation
            if (hasBaseBloodPoolScale && spreadingBloodPool != null)
            {
                float spread = Mathf.Lerp(0.86f, 1.12f, Mathf.Clamp01(t / 32f));
                float pulse = 1f + 0.012f * Mathf.Sin(t * 0.55f);
                spreadingBloodPool.localScale = new Vector3(
                    baseBloodPoolScale.x * spread * pulse,
                    baseBloodPoolScale.y * spread * pulse,
                    baseBloodPoolScale.z);
            }

            // Periodic distant lightning flash through the rainy window + delayed distant thunder
            if (windowMoonlightLight != null)
            {
                if (lightningElapsed < 0f && t >= nextLightningTime)
                {
                    lightningElapsed = 0f;
                    nextLightningTime = t + 14.5f;
                    thunderQueued = true;
                    thunderTriggerTime = t + 0.55f;
                }

                if (lightningElapsed >= 0f)
                {
                    lightningElapsed += dt;
                    float flash = 0f;
                    if (lightningElapsed < 0.09f) flash = Mathf.Sin((lightningElapsed / 0.09f) * Mathf.PI) * 2.4f;
                    else if (lightningElapsed > 0.16f && lightningElapsed < 0.34f) flash = Mathf.Sin(((lightningElapsed - 0.16f) / 0.18f) * Mathf.PI) * 1.45f;
                    else if (lightningElapsed >= 0.38f) lightningElapsed = -1f;
                    windowMoonlightLight.intensity = baseWindowIntensity + flash;
                }
                else
                {
                    windowMoonlightLight.intensity = baseWindowIntensity + 0.08f * Mathf.Sin(t * 0.6f);
                }
            }

            if (thunderQueued && t >= thunderTriggerTime)
            {
                thunderQueued = false;
                if (audioController != null) audioController.PlayDistantThunder();
            }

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
                if (rainPropertyBlock == null)
                {
                    rainPropertyBlock = new MaterialPropertyBlock();
                }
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

            if (hasBaseLampPose && hangingLampTransform != null)
            {
                float swayZ = Mathf.Sin(t * hangingLampSwaySpeed) * hangingLampSwayAngle;
                float swayX = Mathf.Sin(t * hangingLampSwaySpeed * 0.71f + 0.9f) * (hangingLampSwayAngle * 0.28f);
                hangingLampTransform.localRotation = baseHangingLampRotation * Quaternion.Euler(swayX, 0f, swayZ);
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
