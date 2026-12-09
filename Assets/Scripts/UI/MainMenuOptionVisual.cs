using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Frameless editorial menu row visual controller handling hover, keyboard focus, pressed, and disabled states
    /// while strictly honoring the Reduced Motion accessibility preference.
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
        [SerializeField] private float hoverIndentPixels = 5f;
        [SerializeField] private float transitionSpeed = 10f;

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

        public void SetAudioController(MainMenuAudioController audio)
        {
            audioController = audio;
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
            if (!IsRowInteractable()) return;
            isHovered = true;
            if (audioController != null) audioController.PlayHover();
            if (reducedMotion) ApplyInstantState();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            isPressed = false;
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
            if (reducedMotion) ApplyInstantState();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            isSelected = false;
            isPressed = false;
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
            float normalized = Mathf.Clamp01(currentHighlightFactor);
            bool pressed = currentHighlightFactor > 1.05f;

            if (highlightWash != null)
            {
                Color wash = highlightWash.sprite != null
                    ? Color.white
                    : (highContrast ? new Color(0.165f, 0.051f, 0.043f, 1f) : activeProfile.ButtonHoverColor);
                float maxAlpha = highlightWash.sprite != null
                    ? (highContrast ? 0.92f : 0.78f)
                    : (highContrast ? 0.78f : 0.34f);
                if (pressed)
                {
                    if (highlightWash.sprite == null) wash = activeProfile.ButtonActiveColor;
                    maxAlpha = highContrast ? 0.98f : 0.92f;
                }
                wash.a = interactable ? (normalized * maxAlpha) : 0f;
                highlightWash.color = wash;
            }

            if (focusRail != null)
            {
                Color rail = activeProfile.BorderColor;
                rail.a = interactable ? normalized : 0f;
                focusRail.color = rail;
            }

            if (hoverHairline != null)
            {
                Color line = activeProfile.BorderColor;
                line.a = (interactable && highContrast) ? normalized : 0f;
                hoverHairline.color = line;
            }

            if (indexText != null)
            {
                if (!interactable)
                {
                    Color disabledIndex = highContrast ? activeProfile.BodyColor : activeProfile.SmallColor;
                    disabledIndex.a = 0.65f;
                    indexText.color = disabledIndex;
                }
                else
                {
                    Color defaultIndex = highContrast
                        ? new Color(activeProfile.BodyColor.r, activeProfile.BodyColor.g, activeProfile.BodyColor.b, 0.78f)
                        : activeProfile.SmallColor;
                    indexText.color = Color.Lerp(defaultIndex, activeProfile.SubtitleColor, normalized);
                }
            }

            if (labelText != null)
            {
                if (!interactable)
                {
                    Color disabledLabel = highContrast ? activeProfile.SmallColor : activeProfile.SmallColor;
                    disabledLabel.a = 0.75f;
                    labelText.color = disabledLabel;
                }
                else
                {
                    Color baseLabel = isPrimaryRow
                        ? Color.Lerp(activeProfile.BodyColor, activeProfile.TitleColor, 0.50f)
                        : activeProfile.BodyColor;
                    if (isExitRow)
                    {
                        baseLabel.a = highContrast ? 0.86f : 0.78f;
                    }
                    labelText.color = Color.Lerp(baseLabel, activeProfile.TitleColor, normalized);
                }
            }

            if (statusTagText != null && statusTagText.gameObject.activeSelf)
            {
                Color tagColor = highContrast ? activeProfile.BodyColor : activeProfile.SmallColor;
                tagColor.a = highContrast ? 0.85f : 0.78f;
                statusTagText.color = tagColor;
            }

            if (contentShiftTarget != null && baseContentCached)
            {
                float shiftX = (reducedMotion || !interactable) ? 0f : (normalized * hoverIndentPixels);
                contentShiftTarget.anchoredPosition = baseContentAnchoredPos + new Vector2(shiftX, 0f);
            }
        }
    }
}
