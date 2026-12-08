using System;
using UnityEngine;

namespace VeritasMortis.Core
{
    /// <summary>Plain-C# scene transition validator and dispatcher testable without Unity scene loads.</summary>
    public sealed class SceneTransitionService
    {
        private readonly Func<string, bool> canLoadScene;
        private readonly Action<string> loadSceneAction;
        private readonly Action<string> logWarning;

        public bool IsTransitioning { get; private set; }
        public string ActiveSceneName { get; private set; }

        public SceneTransitionService(
            Func<string, bool> canLoadScene,
            Action<string> loadSceneAction,
            Action<string> logWarning = null,
            string initialSceneName = GameScenes.MainMenu)
        {
            this.canLoadScene = canLoadScene ?? throw new ArgumentNullException(nameof(canLoadScene));
            this.loadSceneAction = loadSceneAction ?? throw new ArgumentNullException(nameof(loadSceneAction));
            this.logWarning = logWarning ?? (msg => Debug.LogWarning(msg));
            ActiveSceneName = initialSceneName ?? string.Empty;
        }

        /// <summary>Returns true if the target scene name is non-empty and loadable.</summary>
        public bool CanTransitionTo(string sceneName)
        {
            return !string.IsNullOrWhiteSpace(sceneName) && canLoadScene(sceneName);
        }

        /// <summary>Validates and initiates a scene transition, returning false on invalid or duplicate requests.</summary>
        public bool TryTransitionTo(string sceneName)
        {
            if (IsTransitioning)
            {
                logWarning($"[SceneTransitionService] Ignored transition to '{sceneName}' while another transition is active.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(sceneName))
            {
                logWarning("[SceneTransitionService] Cannot transition to an empty or null scene name.");
                return false;
            }

            if (!canLoadScene(sceneName))
            {
                logWarning($"[SceneTransitionService] Scene '{sceneName}' is not registered or cannot be loaded.");
                return false;
            }

            IsTransitioning = true;
            loadSceneAction(sceneName);
            return true;
        }

        /// <summary>Marks the active transition complete and updates the tracked scene name.</summary>
        public void NotifySceneLoaded(string sceneName)
        {
            ActiveSceneName = sceneName ?? string.Empty;
            IsTransitioning = false;
        }
    }
}
