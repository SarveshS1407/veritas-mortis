using UnityEngine;
using UnityEngine.SceneManagement;

namespace VeritasMortis.Core
{
    /// <summary>Coordinates high-level game flow state across MainMenu, CaseSelection, and Investigation scenes.</summary>
    public sealed class GameManager : MonoBehaviour
    {
        private SceneTransitionManager transitionManager;
        private CaseManager caseManager;
        private bool isInitialized;

        public GameFlowState CurrentState { get; private set; } = GameFlowState.MainMenu;
        public SceneTransitionManager SceneTransitions => transitionManager;
        public CaseManager Cases => caseManager;
        public bool IsInitialized => isInitialized;

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        /// <summary>Initializes the manager once with its co-located runtime services.</summary>
        public void Initialize(SceneTransitionManager sceneTransitionManager, CaseManager activeCaseManager)
        {
            if (isInitialized)
            {
                return;
            }

            transitionManager = sceneTransitionManager;
            caseManager = activeCaseManager;
            transitionManager.InitializeIfNeeded();
            caseManager.Configure(transitionManager);
            CurrentState = GameScenes.ResolveFlowState(SceneManager.GetActiveScene().name);
            isInitialized = true;
        }

        /// <summary>Navigates from Main Menu to the Case Selection screen.</summary>
        public bool OpenCaseSelection()
        {
            if (transitionManager == null)
            {
                return false;
            }

            return transitionManager.TransitionToCaseSelection();
        }

        /// <summary>Selects a case and transitions into its investigation scene.</summary>
        public bool StartCase(string caseId)
        {
            if (caseManager == null || !caseManager.SelectCase(caseId))
            {
                return false;
            }

            return caseManager.BeginSelectedCase();
        }

        /// <summary>Returns to the Main Menu while preserving runtime services cleanly.</summary>
        public bool ReturnToMainMenu()
        {
            if (transitionManager == null)
            {
                return false;
            }

            return transitionManager.TransitionToMainMenu();
        }

        /// <summary>Exits Play Mode in the Editor or closes the player application.</summary>
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CurrentState = GameScenes.ResolveFlowState(scene.name);
        }
    }
}
