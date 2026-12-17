using System;
using UnityEngine;

namespace VeritasMortis.Investigation.Interaction
{
    /// <summary>
    /// Concrete metadata and interaction readiness component attached to physical world props
    /// (fireplace hearth, half-burned letters, desk dossiers, mirrors, doors, personal belongings).
    /// </summary>
    public sealed class InteractableProp : MonoBehaviour, IInteractable
    {
        [Header("Interaction Metadata")]
        [SerializeField] private string propId = "prop_unknown";
        [SerializeField] private string displayName = "Archival Object";
        [SerializeField] private string actionVerb = "INSPECT";
        [SerializeField] [TextArea(2, 4)] private string forensicNote = "Requires closer examination.";
        [SerializeField] private InteractableCategory category = InteractableCategory.Generic;
        [SerializeField] private float maxInteractionDistance = 2.6f;
        [SerializeField] private int interactionPriority = 10;
        [SerializeField] private bool interactionEnabled = true;
        [SerializeField] private Transform customPivot;

        public bool IsFocused { get; private set; }
        public int InteractionCount { get; private set; }
        public string PropId => propId;
        public InteractableCategory Category => category;

        public bool CanInteract => interactionEnabled && isActiveAndEnabled;
        public float MaxInteractionDistance => Mathf.Max(0.5f, maxInteractionDistance);
        public int InteractionPriority => interactionPriority;
        public Transform InteractionPivot => customPivot != null ? customPivot : transform;

        public event Action<InteractableProp> OnInteracted;

        /// <summary>Configures interaction metadata programmatically (used by scene builders and unit tests).</summary>
        public void Configure(
            string id,
            string label,
            string verb,
            string note,
            InteractableCategory cat,
            float range = 2.6f,
            int priority = 10)
        {
            propId = id ?? string.Empty;
            displayName = label ?? gameObject.name;
            actionVerb = string.IsNullOrEmpty(verb) ? "INSPECT" : verb;
            forensicNote = note ?? string.Empty;
            category = cat;
            maxInteractionDistance = Mathf.Max(0.5f, range);
            interactionPriority = priority;
            interactionEnabled = true;
        }

        public void SetInteractionEnabled(bool enabled)
        {
            interactionEnabled = enabled;
            if (!interactionEnabled && IsFocused)
            {
                OnFocusExit();
            }
        }

        public InteractionPromptData GetPromptData()
        {
            return new InteractionPromptData(displayName, actionVerb, forensicNote, category, interactionPriority);
        }

        public void OnFocusEnter()
        {
            IsFocused = true;
        }

        public void OnFocusExit()
        {
            IsFocused = false;
        }

        public bool Interact(GameObject interactor)
        {
            if (!CanInteract)
            {
                return false;
            }

            InteractionCount++;
            OnInteracted?.Invoke(this);
            return true;
        }
    }
}
