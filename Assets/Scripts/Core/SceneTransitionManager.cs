using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeritasMortis.Persistence;

namespace VeritasMortis.Core
{
    /// <summary>Manages validated scene transitions and reduced-motion-aware blackout fades.</summary>
    public sealed class SceneTransitionManager : MonoBehaviour
    {
        private const float FadeOutDuration = 0.14f;
        private const float FadeInDuration = 0.18f;

        private SceneTransitionService service;
        private Coroutine activeTransitionCoroutine;
        private float fadeAlpha;
        private bool isInitialized;

        public bool IsTransitioning => service != null && service.IsTransitioning;
        public string ActiveSceneName => service != null ? service.ActiveSceneName : SceneManager.GetActiveScene().name;

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        /// <summary>Initializes the underlying transition service once.</summary>
        public void InitializeIfNeeded()
        {
            if (isInitialized)
            {
                return;
            }

            var current = SceneManager.GetActiveScene().name;
            service = new SceneTransitionService(
                canLoadScene: Application.CanStreamedLevelBeLoaded,
                loadSceneAction: BeginSceneLoadRoutine,
                logWarning: msg => Debug.LogWarning(msg),
                initialSceneName: current);
            isInitialized = true;
        }

        /// <summary>Returns true if the given scene can be loaded from Build Settings.</summary>
        public bool CanLoadScene(string sceneName)
        {
            InitializeIfNeeded();
            return service.CanTransitionTo(sceneName);
        }

        /// <summary>Transitions to MainMenu if valid.</summary>
        public bool TransitionToMainMenu()
        {
            return TransitionToScene(GameScenes.MainMenu);
        }

        /// <summary>Transitions to CaseSelection if valid.</summary>
        public bool TransitionToCaseSelection()
        {
            return TransitionToScene(GameScenes.CaseSelection);
        }

        /// <summary>Validates and loads the requested scene.</summary>
        public bool TransitionToScene(string sceneName)
        {
            InitializeIfNeeded();
            return service.TryTransitionTo(sceneName);
        }

        private void BeginSceneLoadRoutine(string sceneName)
        {
            if (activeTransitionCoroutine != null)
            {
                StopCoroutine(activeTransitionCoroutine);
                activeTransitionCoroutine = null;
            }

            var settings = UserSettingsService.Load();
            if (settings.reducedMotion || !gameObject.activeInHierarchy)
            {
                fadeAlpha = 0f;
                SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
                return;
            }

            activeTransitionCoroutine = StartCoroutine(FadeAndLoadRoutine(sceneName));
        }

        private IEnumerator FadeAndLoadRoutine(string sceneName)
        {
            float elapsed = 0f;
            while (elapsed < FadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeAlpha = Mathf.Clamp01(elapsed / FadeOutDuration);
                yield return null;
            }

            fadeAlpha = 1f;
            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (op == null)
            {
                fadeAlpha = 0f;
                service.NotifySceneLoaded(SceneManager.GetActiveScene().name);
                yield break;
            }

            while (!op.isDone)
            {
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < FadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeAlpha = 1f - Mathf.Clamp01(elapsed / FadeInDuration);
                yield return null;
            }

            fadeAlpha = 0f;
            activeTransitionCoroutine = null;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InitializeIfNeeded();
            service.NotifySceneLoaded(scene.name);
        }

        private void OnGUI()
        {
            if (fadeAlpha <= 0.001f)
            {
                return;
            }

            var oldColor = GUI.color;
            var oldDepth = GUI.depth;
            GUI.depth = -1000;
            GUI.color = new Color(0.025f, 0.022f, 0.023f, fadeAlpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;
            GUI.depth = oldDepth;
        }
    }
}
