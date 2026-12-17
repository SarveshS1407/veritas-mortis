using UnityEngine;
using UnityEngine.UI;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Drives the Main Menu cinematic opening sequence, restrained 3D environmental motion (rain scroll, gentle
    /// camera drift, warm lamp flicker with rare electrical dips, lightning & thunder responses, subtle paper draft),
    /// and contextual hover/page lighting reactions — strictly honoring the Reduced Motion accessibility setting.
    /// </summary>
    public sealed class MainMenuAtmosphereController : MonoBehaviour
    {
        private static bool hasPlayedOpeningThisSession;

        [Header("Camera Drift")]
        [SerializeField] private Transform targetCamera;
        [SerializeField] private Vector3 cameraDriftAmplitude = new Vector3(0.028f, 0.014f, 0.012f);
        [SerializeField] private float cameraDriftSpeed = 0.24f;

        [Header("Rain Window")]
        [SerializeField] private Renderer rainOverlayRenderer;
        [SerializeField] private Vector2 rainScrollSpeed = new Vector2(-0.07f, 0.58f);

        [Header("Desk Lamp Subtle Flicker")]
        [SerializeField] private Light deskLampLight;
        [SerializeField] private float baseLampIntensity = 3.0f;
        [SerializeField] private float lampFlickerAmplitude = 0.14f;

        [Header("Noir Atmosphere Layers")]
        [SerializeField] private ParticleSystem dustMotes;
        [SerializeField] private ParticleSystem bloodDripParticles;
        [SerializeField] private Transform spreadingBloodPool;
        [SerializeField] private Light windowMoonlightLight;
        [SerializeField] private float baseWindowIntensity = 3.65f;
        [SerializeField] private MainMenuAudioController audioController;
        [SerializeField] private RawImage filmGrainOverlay;
        [SerializeField] private Image bloodSeepageOverlay;
        [SerializeField] private Image transitionFlashOverlay;
        [SerializeField] private float mouseParallaxStrength = 0.036f;
        [SerializeField] private Transform hangingLampTransform;
        [SerializeField] private float hangingLampSwayAngle = 2.4f;
        [SerializeField] private float hangingLampSwaySpeed = 0.68f;

        [Header("Phase 1B Extended Environmental Layers")]
        [SerializeField] private Light evidenceBoardLight;
        [SerializeField] private float baseBoardLightIntensity = 3.6f;
        [SerializeField] private Light officeCoolFillLight;
        [SerializeField] private float baseCoolFillIntensity = 0.95f;
        [SerializeField] private Transform typewriterPaperTransform;
        [SerializeField] private ParticleSystem coffeeSteamParticles;

        [Header("Cinematic Title Reveal")]
        [SerializeField] private Image introFadeOverlay;
        [SerializeField] private CanvasGroup titleCanvasGroup;
        [SerializeField] private CanvasGroup navCanvasGroup;
        [SerializeField] private Image titleBloodDripOverlay;
        [SerializeField] private RectTransform titleRectTransform;
        [SerializeField] private RectTransform headerRuleRect;
        [SerializeField] private CanvasGroup taglineCanvasGroup;
        [SerializeField] private CanvasGroup skipHintCanvasGroup;
        [SerializeField] private CanvasGroup footerCanvasGroup;
        [SerializeField] private CanvasGroup contextHintRevealGroup;
        [SerializeField] private CanvasGroup versionStampRevealGroup;
        [SerializeField] private CanvasGroup[] staggeredNavRows;

        [Header("Phase 1C Bloodbound UI Animations")]
        [SerializeField] private BloodboundTitleMotion titleMotionEffect;
        [SerializeField] private BloodboundDripGraphic[] bloodDripLayers;
        [SerializeField] private WorldBloodDripController worldBloodDrips;
        [SerializeField] private UnityEngine.Playables.PlayableDirector introTimelineDirector;

        private Vector3 baseCameraPosition;
        private Quaternion baseCameraRotation;
        private bool hasBaseCameraPose;
        private Quaternion baseHangingLampRotation;
        private bool hasBaseLampPose;
        private Vector3 baseBloodPoolScale;
        private bool hasBaseBloodPoolScale;
        private Quaternion baseTypewriterPaperRot;
        private bool hasBasePaperPose;

        private float revealElapsed;
        private bool revealComplete;
        private bool revealStingPlayed;
        private float nextLightningTime = 10.5f;
        private float lightningElapsed = -1f;
        private bool thunderQueued;
        private float thunderTriggerTime;
        private float nextElectricalDipTime = 17.5f;
        private float electricalDipElapsed = -1f;
        private MaterialPropertyBlock rainPropertyBlock;
        private Vector2 rainOffset;
        private bool reducedMotion;
        private bool filmGrainEnabled = true;
        private float transitionDistortionTimer;
        private Vector2 smoothedParallax;

        // Contextual menu hover & page environmental reaction targets
        private float targetLampOffset;
        private float currentLampOffset;
        private float targetBoardOffset;
        private float currentBoardOffset;
        private float targetWindowOffset;
        private float currentWindowOffset;
        private Vector3 targetCamFocusOffset;
        private Vector3 currentCamFocusOffset;
        private float targetCamFocusYaw;
        private float currentCamFocusYaw;

        public bool IsRevealComplete => revealComplete;

        /// <summary>Resets session-level opening reveal state (intended for automated tests).</summary>
        public static void ResetSessionOpeningState()
        {
            hasPlayedOpeningThisSession = false;
        }

        private void Awake()
        {
            CacheSceneReferences();
            rainPropertyBlock = new MaterialPropertyBlock();
            var settings = UserSettingsService.Load();
            reducedMotion = settings.reducedMotion;
            filmGrainEnabled = settings.filmGrainEnabled;

            if (Application.isPlaying)
            {
                if (reducedMotion || hasPlayedOpeningThisSession)
                {
                    CompleteRevealImmediately();
                }
                else
                {
                    PrepareOpeningSequence();
                }
            }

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

        /// <summary>Triggers a brief, restrained archival veil pulse during menu page transitions.</summary>
        public void TriggerPageDistortion()
        {
            if (reducedMotion || transitionFlashOverlay == null)
            {
                return;
            }

            transitionDistortionTimer = 0.16f;
        }

        /// <summary>Adjusts subtle desk lamp, evidence board, and camera focus targets based on hovered menu item or subpage.</summary>
        public void SetMenuFocusContext(string contextKey)
        {
            switch (contextKey)
            {
                case "new":
                    targetLampOffset = 0.34f;
                    targetBoardOffset = 0.0f;
                    targetWindowOffset = 0.0f;
                    targetCamFocusOffset = new Vector3(0.022f, -0.008f, 0.032f);
                    targetCamFocusYaw = -0.35f;
                    break;
                case "continue":
                    targetLampOffset = 0.24f;
                    targetBoardOffset = 0.25f;
                    targetWindowOffset = 0.0f;
                    targetCamFocusOffset = new Vector3(0.015f, -0.005f, 0.024f);
                    targetCamFocusYaw = 0.0f;
                    break;
                case "cases":
                    targetLampOffset = -0.10f;
                    targetBoardOffset = 1.05f;
                    targetWindowOffset = 0.10f;
                    targetCamFocusOffset = new Vector3(0.030f, 0.016f, 0.020f);
                    targetCamFocusYaw = 1.35f;
                    break;
                case "settings":
                    targetLampOffset = 0.0f;
                    targetBoardOffset = -0.25f;
                    targetWindowOffset = 0.45f;
                    targetCamFocusOffset = new Vector3(-0.018f, 0.010f, -0.015f);
                    targetCamFocusYaw = -0.65f;
                    break;
                case "credits":
                    targetLampOffset = 0.14f;
                    targetBoardOffset = 0.15f;
                    targetWindowOffset = -0.15f;
                    targetCamFocusOffset = new Vector3(0.0f, 0.012f, -0.020f);
                    targetCamFocusYaw = 0.40f;
                    break;
                case "quit":
                    targetLampOffset = -0.52f;
                    targetBoardOffset = -0.45f;
                    targetWindowOffset = -0.20f;
                    targetCamFocusOffset = new Vector3(0.0f, -0.005f, -0.030f);
                    targetCamFocusYaw = 0.0f;
                    break;
                default:
                    targetLampOffset = 0f;
                    targetBoardOffset = 0f;
                    targetWindowOffset = 0f;
                    targetCamFocusOffset = Vector3.zero;
                    targetCamFocusYaw = 0f;
                    break;
            }
        }

        private void PrepareOpeningSequence()
        {
            revealComplete = false;
            revealElapsed = 0f;
            revealStingPlayed = false;

            if (introFadeOverlay != null)
            {
                var c = introFadeOverlay.color;
                c.a = 1f;
                introFadeOverlay.color = c;
                introFadeOverlay.raycastTarget = false;
            }
            if (titleCanvasGroup != null) titleCanvasGroup.alpha = 0f;
            if (taglineCanvasGroup != null) taglineCanvasGroup.alpha = 0f;
            if (navCanvasGroup != null) navCanvasGroup.alpha = 0f;
            if (footerCanvasGroup != null) footerCanvasGroup.alpha = 0f;
            if (contextHintRevealGroup != null) contextHintRevealGroup.alpha = 0f;
            if (versionStampRevealGroup != null) versionStampRevealGroup.alpha = 0f;
            if (skipHintCanvasGroup != null) skipHintCanvasGroup.alpha = 0f;
            if (headerRuleRect != null) headerRuleRect.localScale = new Vector3(0f, 1f, 1f);
            if (titleBloodDripOverlay != null) titleBloodDripOverlay.fillAmount = 0f;
            if (titleMotionEffect != null) titleMotionEffect.RevealProgress = 0f;
            SetAllBloodDripsActive(false);
            if (introTimelineDirector != null && Application.isPlaying)
            {
                introTimelineDirector.time = 0;
                introTimelineDirector.Play();
            }
            if (staggeredNavRows != null)
            {
                for (int i = 0; i < staggeredNavRows.Length; i++)
                {
                    if (staggeredNavRows[i] != null) staggeredNavRows[i].alpha = 0f;
                }
            }
        }

        private void CacheSceneReferences()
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

            if (evidenceBoardLight == null)
            {
                var bl = GameObject.Find("EvidenceBoardPictureLight");
                if (bl != null) evidenceBoardLight = bl.GetComponent<Light>();
            }

            if (officeCoolFillLight == null)
            {
                var cf = GameObject.Find("OfficeCoolFillLight");
                if (cf != null) officeCoolFillLight = cf.GetComponent<Light>();
            }

            if (typewriterPaperTransform == null)
            {
                var tp = GameObject.Find("TypedReportSheetQuad");
                if (tp != null) typewriterPaperTransform = tp.transform;
            }
            if (typewriterPaperTransform != null && !hasBasePaperPose)
            {
                baseTypewriterPaperRot = typewriterPaperTransform.localRotation;
                hasBasePaperPose = true;
            }

            if (coffeeSteamParticles == null)
            {
                var cs = GameObject.Find("CoffeeSteamParticles");
                if (cs != null) coffeeSteamParticles = cs.GetComponent<ParticleSystem>();
            }

            if (worldBloodDrips == null)
            {
                worldBloodDrips = FindObjectOfType<WorldBloodDripController>(true);
            }

            if (audioController == null && Application.isPlaying)
            {
                audioController = FindObjectOfType<MainMenuAudioController>();
            }

            if (bloodDripLayers != null && audioController != null)
            {
                for (int i = 0; i < bloodDripLayers.Length; i++)
                {
                    if (bloodDripLayers[i] != null)
                    {
                        bloodDripLayers[i].SetDropletAudioCallback(audioController.PlayBloodDrip);
                    }
                }
            }
        }

        private void SetAllBloodDripsActive(bool active)
        {
            if (bloodDripLayers == null) return;
            for (int i = 0; i < bloodDripLayers.Length; i++)
            {
                if (bloodDripLayers[i] != null)
                {
                    bloodDripLayers[i].SetDripsActive(active);
                }
            }
        }

        private void ApplyFilmGrainVisibility()
        {
            if (filmGrainOverlay != null)
            {
                filmGrainOverlay.enabled = filmGrainEnabled;
            }
        }

        /// <summary>Immediately finishes the opening title reveal (called on skip, repeat visit, or Reduced Motion).</summary>
        public void CompleteRevealImmediately()
        {
            revealComplete = true;
            hasPlayedOpeningThisSession = true;
            revealElapsed = 4.0f;

            if (introFadeOverlay != null)
            {
                var c = introFadeOverlay.color;
                c.a = 0f;
                introFadeOverlay.color = c;
                introFadeOverlay.raycastTarget = false;
            }
            if (titleCanvasGroup != null) titleCanvasGroup.alpha = 1f;
            if (titleRectTransform != null) titleRectTransform.localScale = Vector3.one;
            if (headerRuleRect != null) headerRuleRect.localScale = Vector3.one;
            if (taglineCanvasGroup != null) taglineCanvasGroup.alpha = 1f;
            if (navCanvasGroup != null) navCanvasGroup.alpha = 1f;
            if (footerCanvasGroup != null) footerCanvasGroup.alpha = 1f;
            if (contextHintRevealGroup != null) contextHintRevealGroup.alpha = 1f;
            if (versionStampRevealGroup != null) versionStampRevealGroup.alpha = 1f;
            if (skipHintCanvasGroup != null) skipHintCanvasGroup.alpha = 0f;
            if (titleBloodDripOverlay != null) titleBloodDripOverlay.fillAmount = 1f;
            if (titleMotionEffect != null) titleMotionEffect.RevealProgress = 1f;
            SetAllBloodDripsActive(true);
            if (introTimelineDirector != null && introTimelineDirector.playableAsset != null)
            {
                introTimelineDirector.time = introTimelineDirector.duration;
                introTimelineDirector.Evaluate();
                introTimelineDirector.Stop();
            }

            if (staggeredNavRows != null)
            {
                for (int i = 0; i < staggeredNavRows.Length; i++)
                {
                    if (staggeredNavRows[i] != null) staggeredNavRows[i].alpha = 1f;
                }
            }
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

            if (coffeeSteamParticles != null)
            {
                if (reducedMotion) coffeeSteamParticles.Pause(true);
                else if (!coffeeSteamParticles.isPlaying && Application.isPlaying) coffeeSteamParticles.Play(true);
            }

            if (titleMotionEffect != null)
            {
                titleMotionEffect.SetReducedMotion(reducedMotion);
            }

            if (worldBloodDrips == null)
            {
                worldBloodDrips = FindObjectOfType<WorldBloodDripController>(true);
            }

            if (worldBloodDrips != null)
            {
                worldBloodDrips.SetReducedMotion(reducedMotion);
            }

            if (bloodDripLayers != null)
            {
                for (int i = 0; i < bloodDripLayers.Length; i++)
                {
                    if (bloodDripLayers[i] != null)
                    {
                        bloodDripLayers[i].SetReducedMotion(reducedMotion);
                    }
                }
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
            currentLampOffset = targetLampOffset = 0f;
            currentBoardOffset = targetBoardOffset = 0f;
            currentWindowOffset = targetWindowOffset = 0f;
            currentCamFocusOffset = targetCamFocusOffset = Vector3.zero;
            currentCamFocusYaw = targetCamFocusYaw = 0f;

            if (hasBaseCameraPose && targetCamera != null)
            {
                targetCamera.localPosition = baseCameraPosition;
                targetCamera.localRotation = baseCameraRotation;
            }

            if (deskLampLight != null) deskLampLight.intensity = baseLampIntensity;
            if (windowMoonlightLight != null) windowMoonlightLight.intensity = baseWindowIntensity;
            if (evidenceBoardLight != null) evidenceBoardLight.intensity = baseBoardLightIntensity;
            if (officeCoolFillLight != null) officeCoolFillLight.intensity = baseCoolFillIntensity;

            if (hasBaseLampPose && hangingLampTransform != null)
            {
                hangingLampTransform.localRotation = baseHangingLampRotation;
            }

            if (hasBasePaperPose && typewriterPaperTransform != null)
            {
                typewriterPaperTransform.localRotation = baseTypewriterPaperRot;
            }

            if (hasBaseBloodPoolScale && spreadingBloodPool != null)
            {
                spreadingBloodPool.localScale = baseBloodPoolScale;
            }

            if (bloodSeepageOverlay != null)
            {
                var c = bloodSeepageOverlay.color;
                c.a = 0.03f;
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
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float damp = 1f - Mathf.Exp(-dt * 3.8f);

            // Smooth contextual focus offsets
            currentLampOffset = Mathf.Lerp(currentLampOffset, targetLampOffset, damp);
            currentBoardOffset = Mathf.Lerp(currentBoardOffset, targetBoardOffset, damp);
            currentWindowOffset = Mathf.Lerp(currentWindowOffset, targetWindowOffset, damp);
            currentCamFocusOffset = Vector3.Lerp(currentCamFocusOffset, targetCamFocusOffset, damp);
            currentCamFocusYaw = Mathf.Lerp(currentCamFocusYaw, targetCamFocusYaw, damp);

            // 8-beat skippable cinematic opening sequence (~3.25s total)
            float lampWarmupFactor = 1f;
            float introDollyZ = 0f;

            if (!revealComplete)
            {
                if (revealElapsed > 0.12f && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
                {
                    CompleteRevealImmediately();
                }
                else
                {
                    if (!revealStingPlayed && revealElapsed >= 0.45f && audioController != null)
                    {
                        revealStingPlayed = true;
                        audioController.PlayRevealSting();
                    }

                    revealElapsed += dt;

                    // Beat 1-2 (0.00 - 0.85s): Obsidian darkness lifts + subtle camera dolly settle
                    float veil = 1f - Smooth01(revealElapsed / 0.72f);
                    if (introFadeOverlay != null)
                    {
                        var c = introFadeOverlay.color;
                        c.a = veil;
                        introFadeOverlay.color = c;
                        introFadeOverlay.raycastTarget = false;
                    }

                    float dollyProgress = Smooth01(revealElapsed / 1.85f);
                    introDollyZ = Mathf.Lerp(-0.11f, 0f, dollyProgress);

                    // Beat 3 (0.20 - 1.15s): Banker's lamp tungsten filament warms up cleanly
                    lampWarmupFactor = Smooth01((revealElapsed - 0.18f) / 0.95f);

                    // Beat 4 (0.88 - 1.78s): Per-character title reveal + subtle scale settle
                    float titleA = Smooth01((revealElapsed - 0.88f) / 0.85f);
                    if (titleCanvasGroup != null) titleCanvasGroup.alpha = Mathf.Clamp01((revealElapsed - 0.75f) / 0.35f);
                    if (titleMotionEffect != null) titleMotionEffect.RevealProgress = titleA;
                    if (titleRectTransform != null)
                    {
                        float sc = Mathf.Lerp(1.032f, 1f, titleA);
                        titleRectTransform.localScale = new Vector3(sc, sc, 1f);
                    }

                    // Beat 5 (1.50 - 2.15s): Crimson hairline draws + Tagline + Blood drips begin forming
                    float ruleProgress = Smooth01((revealElapsed - 1.48f) / 0.52f);
                    if (headerRuleRect != null) headerRuleRect.localScale = new Vector3(ruleProgress, 1f, 1f);
                    if (taglineCanvasGroup != null) taglineCanvasGroup.alpha = Smooth01((revealElapsed - 1.62f) / 0.58f);
                    if (titleBloodDripOverlay != null) titleBloodDripOverlay.fillAmount = Smooth01((revealElapsed - 1.55f) / 0.85f);
                    if (revealElapsed >= 1.65f) SetAllBloodDripsActive(true);

                    // Beat 6-7 (2.05 - 3.15s): Menu rows cascade in smoothly + Footer emerges
                    float navMaster = Smooth01((revealElapsed - 2.02f) / 0.45f);
                    if (navCanvasGroup != null) navCanvasGroup.alpha = navMaster;
                    if (staggeredNavRows != null && staggeredNavRows.Length > 0)
                    {
                        for (int i = 0; i < staggeredNavRows.Length; i++)
                        {
                            if (staggeredNavRows[i] == null) continue;
                            float rowStart = 2.05f + i * 0.085f;
                            staggeredNavRows[i].alpha = Smooth01((revealElapsed - rowStart) / 0.38f);
                        }
                    }
                    float footA = Smooth01((revealElapsed - 2.55f) / 0.55f);
                    if (footerCanvasGroup != null) footerCanvasGroup.alpha = footA;
                    if (contextHintRevealGroup != null) contextHintRevealGroup.alpha = footA;
                    if (versionStampRevealGroup != null) versionStampRevealGroup.alpha = footA;

                    // Skip prompt gently visible while intro runs
                    if (skipHintCanvasGroup != null)
                    {
                        float skipIn = Smooth01((revealElapsed - 0.35f) / 0.30f);
                        float skipOut = 1f - Smooth01((revealElapsed - 2.70f) / 0.40f);
                        skipHintCanvasGroup.alpha = skipIn * skipOut * 0.72f;
                    }

                    if (revealElapsed >= 3.25f)
                    {
                        CompleteRevealImmediately();
                    }
                }
            }

            // Distant lightning storm + sympathetic blue room bounce + delayed rolling thunder
            float lightningFlash = 0f;
            if (windowMoonlightLight != null)
            {
                if (lightningElapsed < 0f && t >= nextLightningTime)
                {
                    lightningElapsed = 0f;
                    nextLightningTime = t + 16.5f + Mathf.Sin(t) * 4.5f;
                    thunderQueued = true;
                    thunderTriggerTime = t + 0.72f;
                }

                if (lightningElapsed >= 0f)
                {
                    lightningElapsed += dt;
                    if (lightningElapsed < 0.085f)
                        lightningFlash = Mathf.Sin((lightningElapsed / 0.085f) * Mathf.PI) * 2.6f;
                    else if (lightningElapsed > 0.15f && lightningElapsed < 0.33f)
                        lightningFlash = Mathf.Sin(((lightningElapsed - 0.15f) / 0.18f) * Mathf.PI) * 1.55f;
                    else if (lightningElapsed >= 0.38f)
                        lightningElapsed = -1f;
                }

                float subtleStorm = 0.08f * Mathf.Sin(t * 0.55f);
                windowMoonlightLight.intensity = Mathf.Max(0.4f, (baseWindowIntensity + currentWindowOffset + subtleStorm) * lampWarmupFactor + lightningFlash);
            }

            if (officeCoolFillLight != null)
            {
                officeCoolFillLight.intensity = baseCoolFillIntensity * lampWarmupFactor + lightningFlash * 0.24f;
            }

            if (thunderQueued && t >= thunderTriggerTime)
            {
                thunderQueued = false;
                if (audioController != null) audioController.PlayDistantThunder();
            }

            // Desk lamp subtle warm tungsten flicker + rare electrical micro-dip
            float electricalDip = 0f;
            if (revealComplete)
            {
                if (electricalDipElapsed < 0f && t >= nextElectricalDipTime)
                {
                    electricalDipElapsed = 0f;
                    nextElectricalDipTime = t + 21.0f + Mathf.Cos(t * 0.7f) * 5.0f;
                    if (audioController != null) audioController.PlayLampBuzz();
                }

                if (electricalDipElapsed >= 0f)
                {
                    electricalDipElapsed += dt;
                    if (electricalDipElapsed < 0.06f) electricalDip = -0.34f;
                    else if (electricalDipElapsed < 0.11f) electricalDip = 0.06f;
                    else if (electricalDipElapsed < 0.16f) electricalDip = -0.18f;
                    else electricalDipElapsed = -1f;
                }
            }

            if (deskLampLight != null)
            {
                float flicker = Mathf.Sin(t * 5.1f) * 0.50f + Mathf.Sin(t * 11.7f + 0.9f) * 0.32f + Mathf.Sin(t * 19.3f) * 0.18f;
                deskLampLight.intensity = Mathf.Max(0.15f, (baseLampIntensity + currentLampOffset + flicker * lampFlickerAmplitude + electricalDip) * lampWarmupFactor);
            }

            if (evidenceBoardLight != null)
            {
                float boardBreath = 0.05f * Mathf.Sin(t * 0.85f);
                evidenceBoardLight.intensity = Mathf.Max(0.2f, (baseBoardLightIntensity + currentBoardOffset + boardBreath) * lampWarmupFactor);
            }

            // Camera breathing + restrained mouse parallax + contextual focus shift + intro dolly
            if (hasBaseCameraPose && targetCamera != null)
            {
                float nx = Screen.width > 0 ? Mathf.Clamp((Input.mousePosition.x / Screen.width) * 2f - 1f, -1f, 1f) : 0f;
                float ny = Screen.height > 0 ? Mathf.Clamp((Input.mousePosition.y / Screen.height) * 2f - 1f, -1f, 1f) : 0f;
                smoothedParallax = Vector2.Lerp(smoothedParallax, new Vector2(nx, ny), Mathf.Clamp01(dt * 2.4f));

                float sx = Mathf.Sin(t * cameraDriftSpeed);
                float sy = Mathf.Sin(t * cameraDriftSpeed * 0.73f + 1.1f);
                float sz = Mathf.Cos(t * cameraDriftSpeed * 0.52f);
                targetCamera.localPosition = baseCameraPosition + currentCamFocusOffset + new Vector3(
                    sx * cameraDriftAmplitude.x + smoothedParallax.x * mouseParallaxStrength,
                    sy * cameraDriftAmplitude.y + smoothedParallax.y * mouseParallaxStrength * 0.45f,
                    sz * cameraDriftAmplitude.z + introDollyZ);

                float yaw = Mathf.Sin(t * cameraDriftSpeed * 0.65f) * 0.34f + smoothedParallax.x * 0.52f + currentCamFocusYaw;
                float pitch = Mathf.Cos(t * cameraDriftSpeed * 0.48f) * 0.18f - smoothedParallax.y * 0.28f;
                targetCamera.localRotation = baseCameraRotation * Quaternion.Euler(pitch, yaw, 0f);
            }

            // Subtle draft micro-motion on typewriter report paper
            if (hasBasePaperPose && typewriterPaperTransform != null)
            {
                float draftAngle = Mathf.Sin(t * 1.15f) * 0.45f + Mathf.Sin(t * 2.7f) * 0.18f;
                typewriterPaperTransform.localRotation = baseTypewriterPaperRot * Quaternion.Euler(draftAngle, 0f, draftAngle * 0.35f);
            }

            // Scrolling wet rain streaks on window glass (brightens slightly on lightning)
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

            if (hasBaseLampPose && hangingLampTransform != null)
            {
                float sway = Mathf.Sin(t * hangingLampSwaySpeed) * hangingLampSwayAngle;
                hangingLampTransform.localRotation = baseHangingLampRotation * Quaternion.Euler(0f, 0f, sway);
            }

            if (filmGrainOverlay != null && filmGrainOverlay.enabled)
            {
                float u = Mathf.Repeat(t * 2.13f, 1f);
                float v = Mathf.Repeat(t * 3.17f, 1f);
                filmGrainOverlay.uvRect = new Rect(u, v, 3.2f, 3.2f);
            }

            if (transitionFlashOverlay != null && transitionDistortionTimer > 0f)
            {
                transitionDistortionTimer = Mathf.Max(0f, transitionDistortionTimer - dt);
                float norm = transitionDistortionTimer / 0.16f;
                var c = transitionFlashOverlay.color;
                c.r = 0.04f;
                c.g = 0.03f;
                c.b = 0.035f;
                c.a = norm * 0.24f;
                transitionFlashOverlay.color = c;
            }
        }

        private static float Smooth01(float x)
        {
            float c = Mathf.Clamp01(x);
            return c * c * (3f - 2f * c);
        }
    }
}
