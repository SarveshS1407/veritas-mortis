using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Frameless editorial menu row visual controller handling smooth hover, keyboard focus, pressed, and disabled
    /// states, contextual focus notifications, and strict Reduced Motion accessibility compliance.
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

        [Header("Behavior")]
        [SerializeField] private float hoverIndentPixels = 6f;
        [SerializeField] private float transitionSpeed = 11f;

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
        private MainMenuAudioController audioController;
        private Action<string, string> focusEnteredCallback;
        private Action focusClearedCallback;
        private string focusContextKey = "default";
        private string focusDescription = string.Empty;

        public void SetAudioController(MainMenuAudioController audio)
        {
            audioController = audio;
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
            currentHighlightFactor = 0f;
            ApplyInstantState();
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            float targetFactor = ResolveTargetFactor();
            if (reducedMotion)
            {
                if (!Mathf.Approximately(currentHighlightFactor, targetFactor))
                {
                    currentHighlightFactor = targetFactor;
                    ApplyCurrentFactor();
                }
                return;
            }

            if (!Mathf.Approximately(currentHighlightFactor, targetFactor))
            {
                currentHighlightFactor = Mathf.MoveTowards(currentHighlightFactor, targetFactor, Time.unscaledDeltaTime * transitionSpeed);
                ApplyCurrentFactor();
            }
        }

        /// <summary>Applies palette, row role, and accessibility state immediately.</summary>
        public void ConfigureTheme(MainMenuVisualProfile profile, bool isHighContrast, bool isReducedMotion, bool primaryRow, bool exitRow)
        {
            CacheBaseContentPosition();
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
                // Still show contextual explanation for disabled Continue without activating hover animation
                focusEnteredCallback?.Invoke(focusContextKey, focusDescription);
                return;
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
            if (!isSelected && audioController != null) audioController.PlayHover();
            isSelected = true;
            focusEnteredCallback?.Invoke(focusContextKey, focusDescription);
            if (reducedMotion) ApplyInstantState();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            isSelected = false;
            isPressed = false;
            if (!isHovered)
            {
                focusClearedCallback?.Invoke();
            }
            if (reducedMotion) ApplyInstantState();
        }

        private bool IsRowInteractable()
        {
            return targetButton == null || targetButton.interactable;
        }

        private float ResolveTargetFactor()
        {
            if (!IsRowInteractable())
            {
                return 0f;
            }

            if (isPressed)
            {
                return 1.35f;
            }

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

        private void ApplyInstantState()
        {
            if (!hasTheme)
            {
                return;
            }
            currentHighlightFactor = ResolveTargetFactor();
            ApplyCurrentFactor();
        }

        private void ApplyCurrentFactor()
        {
            bool interactable = IsRowInteractable();
            float rawNorm = Mathf.Clamp01(currentHighlightFactor);
            float eased = rawNorm * rawNorm * (3f - 2f * rawNorm); // SmoothStep curve
            bool pressed = currentHighlightFactor > 1.05f;

            if (highlightWash != null)
            {
                Color wash = highlightWash.sprite != null
                    ? Color.white
                    : (highContrast ? new Color(0.165f, 0.051f, 0.043f, 1f) : activeProfile.ButtonHoverColor);
                float maxAlpha = highlightWash.sprite != null
                    ? (highContrast ? 0.90f : 0.72f)
                    : (highContrast ? 0.76f : 0.30f);
                if (pressed)
                {
                    if (highlightWash.sprite == null) wash = activeProfile.ButtonActiveColor;
                    maxAlpha = highContrast ? 0.96f : 0.88f;
                }
                wash.a = interactable ? (eased * maxAlpha) : 0f;
                highlightWash.color = wash;
            }

            if (focusRail != null)
            {
                Color rail = activeProfile.BorderColor;
                rail.a = interactable ? eased : 0f;
                focusRail.color = rail;
            }

            if (hoverHairline != null)
            {
                Color line = highContrast ? activeProfile.BorderColor : activeProfile.SmallColor;
                line.a = interactable ? (eased * (highContrast ? 0.95f : 0.34f)) : 0f;
                hoverHairline.color = line;
            }

            if (indexText != null)
            {
                if (!interactable)
                {
                    Color disabledIndex = highContrast ? activeProfile.BodyColor : activeProfile.SmallColor;
                    disabledIndex.a = 0.62f;
                    indexText.color = disabledIndex;
                }
                else
                {
                    Color defaultIndex = highContrast
                        ? new Color(activeProfile.BodyColor.r, activeProfile.BodyColor.g, activeProfile.BodyColor.b, 0.78f)
                        : activeProfile.SmallColor;
                    indexText.color = Color.Lerp(defaultIndex, activeProfile.SubtitleColor, eased);
                }
            }

            if (labelText != null)
            {
                if (!interactable)
                {
                    Color disabledLabel = activeProfile.SmallColor;
                    disabledLabel.a = 0.72f;
                    labelText.color = disabledLabel;
                }
                else
                {
                    Color baseLabel = isPrimaryRow
                        ? Color.Lerp(activeProfile.BodyColor, activeProfile.TitleColor, 0.55f)
                        : activeProfile.BodyColor;
                    if (isExitRow)
                    {
                        baseLabel.a = highContrast ? 0.86f : 0.76f;
                    }
                    Color activeLabel = pressed ? Color.white : activeProfile.TitleColor;
                    labelText.color = Color.Lerp(baseLabel, activeLabel, eased);
                }
            }

            if (statusTagText != null && statusTagText.gameObject.activeSelf)
            {
                Color tagColor = highContrast ? activeProfile.BodyColor : activeProfile.SmallColor;
                tagColor.a = highContrast ? 0.85f : 0.76f;
                statusTagText.color = tagColor;
            }

            if (contentShiftTarget != null && baseContentCached)
            {
                float shiftX = (reducedMotion || !interactable) ? 0f : (eased * hoverIndentPixels);
                contentShiftTarget.anchoredPosition = baseContentAnchoredPos + new Vector2(shiftX, 0f);
            }
        }
    }
}
