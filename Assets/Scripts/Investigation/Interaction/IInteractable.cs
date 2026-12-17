using UnityEngine;

namespace VeritasMortis.Investigation.Interaction
{
    /// <summary>Forensic and environmental categories for interactable world objects.</summary>
    public enum InteractableCategory
    {
        Generic,
        Door,
        Drawer,
        Furniture,
        Fireplace,
        Document,
        Photograph,
        PersonalBelonging,
        InvestigationClue
    }

    /// <summary>Lightweight UI prompt snapshot returned by an interactable object when focused.</summary>
    public readonly struct InteractionPromptData
    {
        public readonly string DisplayName;
        public readonly string ActionVerb;
        public readonly string ForensicSummary;
        public readonly InteractableCategory Category;
        public readonly int Priority;

        public InteractionPromptData(
            string displayName,
            string actionVerb,
            string forensicSummary,
            InteractableCategory category,
            int priority)
        {
            DisplayName = displayName ?? string.Empty;
            ActionVerb = string.IsNullOrEmpty(actionVerb) ? "INSPECT" : actionVerb;
            ForensicSummary = forensicSummary ?? string.Empty;
            Category = category;
            Priority = priority;
        }
    }

    /// <summary>
    /// Modular interaction contract implemented by doors, drawers, fireplace props, documents, and clues.
    /// Avoids hardcoding object-specific behaviour into the player controller.
    /// </summary>
    public interface IInteractable
    {
        bool CanInteract { get; }
        float MaxInteractionDistance { get; }
        int InteractionPriority { get; }
        Transform InteractionPivot { get; }

        InteractionPromptData GetPromptData();
        void OnFocusEnter();
        void OnFocusExit();
        bool Interact(GameObject interactor);
    }
}
