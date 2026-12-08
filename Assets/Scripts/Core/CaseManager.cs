using UnityEngine;

namespace VeritasMortis.Core
{
    /// <summary>Plain-C# state model tracking the active or selected case without scene dependencies.</summary>
    public sealed class CaseSelectionState
    {
        public string SelectedCaseId { get; private set; } = string.Empty;
        public CaseDescriptor SelectedCase { get; private set; }
        public bool HasSelectedCase => SelectedCase != null;

        /// <summary>Selects an available case from the catalog; rejects unknown or locked cases.</summary>
        public bool TrySelectCase(string caseId, out string failureReason)
        {
            if (!CaseCatalog.TryGetCase(caseId, out var descriptor))
            {
                failureReason = $"Unknown case ID '{caseId}'.";
                return false;
            }

            if (!descriptor.IsAvailable)
            {
                failureReason = $"Case '{descriptor.CaseId}' is currently locked ({descriptor.AvailabilityStatus}).";
                return false;
            }

            SelectedCaseId = descriptor.CaseId;
            SelectedCase = descriptor;
            failureReason = string.Empty;
            return true;
        }

        /// <summary>Clears the active case selection.</summary>
        public void ClearSelection()
        {
            SelectedCaseId = string.Empty;
            SelectedCase = null;
        }
    }

    /// <summary>Maintains the currently selected case and launches its investigation scene.</summary>
    public sealed class CaseManager : MonoBehaviour
    {
        private readonly CaseSelectionState state = new CaseSelectionState();
        private SceneTransitionManager transitionManager;

        public string SelectedCaseId => state.SelectedCaseId;
        public CaseDescriptor SelectedCase => state.SelectedCase;
        public bool HasSelectedCase => state.HasSelectedCase;

        /// <summary>Wires the scene transition dependency from the runtime host.</summary>
        public void Configure(SceneTransitionManager sceneTransitionManager)
        {
            transitionManager = sceneTransitionManager;
        }

        /// <summary>Selects a case if it exists and is currently unlocked.</summary>
        public bool SelectCase(string caseId)
        {
            if (!state.TrySelectCase(caseId, out var reason))
            {
                Debug.LogWarning($"[CaseManager] Cannot select case: {reason}");
                return false;
            }

            return true;
        }

        /// <summary>Clears any currently selected case.</summary>
        public void ClearSelectedCase()
        {
            state.ClearSelection();
        }

        /// <summary>Transitions to the selected case's investigation scene.</summary>
        public bool BeginSelectedCase()
        {
            if (!state.HasSelectedCase)
            {
                Debug.LogWarning("[CaseManager] BeginSelectedCase called with no case selected.");
                return false;
            }

            if (transitionManager == null)
            {
                Debug.LogWarning("[CaseManager] SceneTransitionManager is not configured.");
                return false;
            }

            return transitionManager.TransitionToScene(state.SelectedCase.TargetSceneName);
        }
    }
}
