using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Sinister frameless editorial menu row visual controller handling smooth crimson illumination,
    /// letter-spacing hover expansion, blood-red underline sweep, archival focus indicator, rare restrained
    /// electrical micro-flicker, reactive blood-bead spawning, and strict Reduced Motion compliance.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuOptionVisual : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler,
        ISelectHandler, IDeselectHandler
    {
        [Header("Core References")]
        [SerializeField] private Button targetButton;
        [SerializeField] private Image highlightWash;
        [SerializeField] private Image focusRail;
        [SerializeField] private Image hoverHairline;
        [SerializeField] private RectTransform contentShiftTarget;
        [SerializeField] private Text indexText;
        [SerializeField] private Text labelText;
        [SerializeField] private Text statusTagText;
        [SerializeField] private Text indicatorGlyph;
        [SerializeField] private Text caseTagText;
        [SerializeField] private BloodboundDripGraphic reactiveDripGraphic;

        [Header("Behavior")]
        [SerializeField] private float hoverIndentPixels = 12f;
        [SerializeField] private float transitionSpeed = 12.5f;
        [SerializeField] private float hoverTrackingBonus = 1.9f;

        private bool isHovered;
        private bool isSelected;
        private bool isPressed;
        private bool reducedMotion;
        private bool isPrimaryRow;
        private bool isExitRow;
        private bool highContrast;
        private bool hasTheme;
        private MainMenuVisualProfile activeProfile;
        private float currentHighlightFactor;
        private Vector2 baseContentAnchoredPos;
        private bool baseContentCached;
        private EditorialTextTracking labelTracking;
        private float baseTrackingPixels;
        private bool baseTrackingCached;
        private MainMenuAudioController audioController;
        private Action<string, string> focusEnteredCallback;
        private Action focusClearedCallback;
        private string focusContextKey = "default";
        private string focusDescription = string.Empty;

        // Rare, restrained electrical micro-flicker state
        private float glitchTimer;
        private float nextHoverGlitchTime;
        private float lastReactiveDripTime = -10f;

        public void SetAudioController(MainMenuAudioController audio)
        {
            audioController = audio;
        }

        public void SetReactiveDripGraphic(BloodboundDripGraphic dripGraphic)
        {
            reactiveDripGraphic = dripGraphic;
        }

        /// <summary>Binds contextual focus callbacks so hover/keyboard selection updates whisper text and room lighting.</summary>
        public void ConfigureContextFeedback(string contextKey, string description, Action<string, string> onFocusEntered, Action onFocusCleared)
        {
            focusContextKey = string.IsNullOrEmpty(contextKey) ? "default" : contextKey;
            focusDescription = description ?? string.Empty;
            focusEnteredCallback = onFocusEntered;
            focusClearedCallback = onFocusCleared;
        }

        private void Awake()
        {
            CacheBaseContentPosition();
            CacheLabelTracking();
            if (targetButton == null)
            {
                targetButton = GetComponent<Button>();
            }
        }

        private void OnEnable()
        {
            if (hasTheme)
            {
                ApplyInstantState();
            }
        }

        private void OnDisable()
        {
            isHovered = false;
            isSelected = false;
            isPressed = false;
            glitchTimer = 0f;
            currentHighlightFactor = 0f;
            ApplyInstantState();
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            float targetFactor = ResolveTargetFactor();

            if (reducedMotion)
            {
                glitchTimer = 0f;
                if (!Mathf.Approximately(currentHighlightFactor, targetFactor))
                {
                    currentHighlightFactor = targetFactor;
                    ApplyCurrentFactor();
                }
                return;
            }

            bool dirty = false;
            if (!Mathf.Approximately(currentHighlightFactor, targetFactor))
            {
                float damp = 1f - Mathf.Exp(-Mathf.Min(dt, 0.1f) * transitionSpeed);
                currentHighlightFactor = Mathf.Lerp(currentHighlightFactor, targetFactor, damp);
                if (Mathf.Abs(currentHighlightFactor - targetFactor) < 0.002f)
                {
                    currentHighlightFactor = targetFactor;
                }
                dirty = true;
            }

            if (glitchTimer > 0f)
            {
                glitchTimer = Mathf.Max(0f, glitchTimer - dt);
                dirty = true;
            }

            if (dirty)
            {
                ApplyCurrentFactor();
            }
        }

        /// <summary>Applies palette, row role, and accessibility state immediately.</summary>
        public void ConfigureTheme(MainMenuVisualProfile profile, bool isHighContrast, bool isReducedMotion, bool primaryRow, bool exitRow)
        {
            CacheBaseContentPosition();
            CacheLabelTracking();
            activeProfile = profile;
            hasTheme = true;
            highContrast = isHighContrast;
            reducedMotion = isReducedMotion;
            isPrimaryRow = primaryRow;
            isExitRow = exitRow;

            if (targetButton != null)
            {
                targetButton.transition = Selectable.Transition.None;
                if (!targetButton.interactable)
                {
                    isHovered = false;
                    isSelected = false;
                    isPressed = false;
                }
            }

            ApplyInstantState();
        }

        /// <summary>Updates the optional disabled status tag text (e.g., NO SAVE ON FILE) and refreshes visuals.</summary>
        public void SetDisabledTag(bool showTag, string tagText = "NO SAVE ON FILE")
        {
            if (statusTagText != null)
            {
                statusTagText.gameObject.SetActive(showTag);
                statusTagText.text = showTag ? tagText : string.Empty;
            }

            ApplyInstantState();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!IsRowInteractable())
            {
                focusEnteredCallback?.Invoke(focusContextKey, focusDescription);
                return;
            }
            if (!isHovered && !reducedMotion && Time.unscaledTime >= nextHoverGlitchTime)
            {
                glitchTimer = 0.11f;
                nextHoverGlitchTime = Time.unscaledTime + 0.35f;
            }
            isHovered = true;
            if (audioController != null) audioController.PlayHover();
            focusEnteredCallback?.Invoke(focusContextKey, focusDescription);
            if (reducedMotion) ApplyInstantState();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            isPressed = false;
            glitchTimer = 0f;
            if (!isSelected)
            {
                focusClearedCallback?.Invoke();
            }
            if (reducedMotion) ApplyInstantState();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsRowInteractable()) return;
            isPressed = true;
            if (!reducedMotion) glitchTimer = 0.14f;
            if (audioController != null) audioController.PlaySelect();
            if (reducedMotion) ApplyInstantState();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            if (reducedMotion) ApplyInstantState();
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (!IsRowInteractable()) return;
            if (!isSelected)
            {
                if (audioController != null) audioController.PlayHover();
                if (!reducedMotion && Time.unscaledTime >= nextHoverGlitchTime)
                {
                    glitchTimer = 0.11f;
                    nextHoverGlitchTime = Time.unscaledTime + 0.35f;
                }
            }
            isSelected = true;
            focusEnteredCallback?.Invoke(focusContextKey, focusDescription);
            if (reducedMotion) ApplyInstantState();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            isSelected = false;
            isPressed = false;
            glitchTimer = 0f;
            if (!isHovered)
            {
                focusClearedCallback?.Invoke();
            }
            if (reducedMotion) ApplyInstantState();
        }

        private void TriggerReactiveBloodBead(float normX, float maxLen)
        {
            if (reducedMotion || reactiveDripGraphic == null)
            {
                return;
            }
            if ((Time.unscaledTime - lastReactiveDripTime) < 1.8f)
            {
                return;
            }
            lastReactiveDripTime = Time.unscaledTime;
            reactiveDripGraphic.TriggerTransientDrip(normX, -2f, maxLen, 2.8f);
        }

        private bool IsRowInteractable()
        {
            return targetButton == null || targetButton.interactable;
        }

        private float ResolveTargetFactor()
        {
            if (!IsRowInteractable()) return 0f;
            if (isPressed) return 1.35f;
            return (isHovered || isSelected) ? 1f : 0f;
        }

        private void CacheBaseContentPosition()
        {
            if (contentShiftTarget != null && !baseContentCached)
            {
                baseContentAnchoredPos = contentShiftTarget.anchoredPosition;
                baseContentCached = true;
            }
        }

        private void CacheLabelTracking()
        {
            if (labelText != null && !baseTrackingCached)
            {
                labelTracking = labelText.GetComponent<EditorialTextTracking>();
                if (labelTracking != null)
                {
                    baseTrackingPixels = labelTracking.TrackingPixels;
                    baseTrackingCached = true;
                }
            }
        }

        private void ApplyInstantState()
        {
            if (!hasTheme) return;
            currentHighlightFactor = ResolveTargetFactor();
            ApplyCurrentFactor();
        }

        private void ApplyCurrentFactor()
        {
            bool interactable = IsRowInteractable();
            float rawNorm = Mathf.Clamp01(currentHighlightFactor);
            float eased = rawNorm * rawNorm * (3f - 2f * rawNorm);
            bool pressed = currentHighlightFactor > 1.04f;
            float pressPulse = (!reducedMotion && glitchTimer > 0f) ? Mathf.Sin((glitchTimer / 0.14f) * Mathf.PI) : 0f;

            if (highlightWash != null)
            {
                Color wash = highlightWash.sprite != null
                    ? (highContrast ? new Color(0.92f, 0.24f, 0.22f, 1f) : new Color(0.96f, 0.84f, 0.82f, 1f))
                    : (highContrast ? new Color(0.38f, 0.08f, 0.075f, 1f) : new Color(0.34f, 0.07f, 0.065f, 1f));
                float maxAlpha = highlightWash.sprite != null
                    ? (highContrast ? 0.80f : 0.62f)
                    : (highContrast ? 0.68f : 0.40f);
                if (pressed || pressPulse > 0.05f) maxAlpha = Mathf.Min(0.92f, maxAlpha + 0.16f + pressPulse * 0.14f);
                wash.a = interactable ? (eased * maxAlpha) : 0f;
                highlightWash.color = wash;
            }

            if (focusRail != null)
            {
                // Visceral dark arterial crimson rail flaring cleanly on disturbance/press
                Color rail = pressed
                    ? new Color(0.92f, 0.20f, 0.18f, 1f)
                    : Color.Lerp(activeProfile.BorderColor, new Color(0.84f, 0.16f, 0.14f, 1f), 0.55f + pressPulse * 0.45f);
                rail.a = interactable ? eased : 0f;
                focusRail.color = rail;
                var rt = focusRail.rectTransform;
                rt.localScale = new Vector3(1f, Mathf.Lerp(0.24f, 1f, eased), 1f);
            }

            if (hoverHairline != null)
            {
                Color line = highContrast
                    ? new Color(0.94f, 0.24f, 0.20f, 1f)
                    : new Color(0.82f, 0.16f, 0.14f, 1f);
                line.a = interactable ? (eased * (highContrast ? 0.96f : 0.84f)) : 0f;
                hoverHairline.color = line;
                var hrt = hoverHairline.rectTransform;
                hrt.pivot = new Vector2(0f, 0.5f);
                hrt.localScale = new Vector3(reducedMotion ? (eased > 0.5f ? 1f : 0f) : eased, 1f, 1f);
            }

            if (indicatorGlyph != null)
            {
                Color gc = new Color(0.88f, 0.18f, 0.16f, 1f);
                gc.a = interactable ? eased : 0f;
                indicatorGlyph.color = gc;
            }

            if (caseTagText != null)
            {
                Color tc = highContrast
                    ? new Color(0.94f, 0.34f, 0.30f, 1f)
                    : new Color(0.82f, 0.22f, 0.19f, 1f);
                tc.a = interactable ? (eased * (highContrast ? 0.95f : 0.86f)) : 0f;
                caseTagText.color = tc;
            }

            if (indexText != null)
            {
                if (!interactable)
                {
                    Color disabledIndex = activeProfile.SmallColor;
                    disabledIndex.a = 0.56f;
                    indexText.color = disabledIndex;
                }
                else
                {
                    Color defaultIndex = highContrast
                        ? new Color(activeProfile.BodyColor.r, activeProfile.BodyColor.g, activeProfile.BodyColor.b, 0.78f)
                        : activeProfile.SmallColor;
                    Color hoverIndex = pressed ? activeProfile.TitleColor : activeProfile.SubtitleColor;
                    indexText.color = Color.Lerp(defaultIndex, hoverIndex, eased);
                }
            }

            if (labelText != null)
            {
                if (!interactable)
                {
                    Color disabledLabel = activeProfile.SmallColor;
                    disabledLabel.a = 0.62f;
                    labelText.color = disabledLabel;
                }
                else
                {
                    Color baseLabel = isPrimaryRow
                        ? Color.Lerp(activeProfile.BodyColor, activeProfile.TitleColor, 0.48f)
                        : activeProfile.BodyColor;
                    if (isExitRow) baseLabel.a = highContrast ? 0.86f : 0.72f;

                    Color focusIvory = pressed
                        ? new Color(0.99f, 0.96f, 0.90f, 1f)
                        : activeProfile.TitleColor;
                    labelText.color = Color.Lerp(baseLabel, focusIvory, eased);
                }
            }

            // Smooth optical letter-spacing expansion on hover
            if (labelTracking != null && baseTrackingCached)
            {
                float targetTrack = (reducedMotion || !interactable)
                    ? baseTrackingPixels
                    : baseTrackingPixels + eased * hoverTrackingBonus;
                labelTracking.TrackingPixels = targetTrack;
            }

            if (statusTagText != null && statusTagText.gameObject.activeSelf)
            {
                Color tagColor = highContrast ? activeProfile.BodyColor : activeProfile.SmallColor;
                tagColor.a = highContrast ? 0.82f : 0.66f;
                statusTagText.color = tagColor;
            }

            if (contentShiftTarget != null && baseContentCached)
            {
                float disturbJitter = (!reducedMotion && glitchTimer > 0f)
                    ? (Mathf.Sin(glitchTimer * 185f) * 1.9f * Mathf.Clamp01(glitchTimer / 0.11f))
                    : 0f;
                float pressSettle = (pressed && !reducedMotion) ? -2.0f : 0f;
                float shiftX = (reducedMotion || !interactable) ? 0f : (eased * hoverIndentPixels + pressSettle + disturbJitter);
                float liftY = (reducedMotion || !interactable) ? 0f : (eased * 1.6f);
                contentShiftTarget.anchoredPosition = baseContentAnchoredPos + new Vector2(shiftX, liftY);
            }
        }
    }
}
