using UnityEngine;

namespace VeritasMortis.Core
{
    /// <summary>
    /// Composition root ensuring a single persistent core runtime exists without duplicating managers across scene loads.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string RuntimeObjectName = "VeritasMortisRuntime";

        private static GameManager activeRuntime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            activeRuntime = null;
        }

        /// <summary>Resolves the active GameManager, bootstrapping a single persistent runtime if none exists yet.</summary>
        public static GameManager EnsureRuntime()
        {
            if (activeRuntime != null && activeRuntime.IsInitialized)
            {
                return activeRuntime;
            }

            var existing = FindObjectsOfType<GameManager>();
            if (existing.Length > 0)
            {
                activeRuntime = existing[0];
                for (int i = 1; i < existing.Length; i++)
                {
                    DestroySafe(existing[i].gameObject);
                }

                WireRuntimeObject(activeRuntime.gameObject, activeRuntime);
                return activeRuntime;
            }

            var runtimeGo = new GameObject(RuntimeObjectName);
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(runtimeGo);
            }

            var gameManager = runtimeGo.AddComponent<GameManager>();
            WireRuntimeObject(runtimeGo, gameManager);
            activeRuntime = gameManager;
            return activeRuntime;
        }

        private void Awake()
        {
            var runtime = EnsureRuntime();
            if (gameObject != runtime.gameObject && name == "GameBootstrap")
            {
                DestroySafe(gameObject);
            }
        }

        private static void WireRuntimeObject(GameObject runtimeGo, GameManager gameManager)
        {
            var transitions = runtimeGo.GetComponent<SceneTransitionManager>();
            if (transitions == null)
            {
                transitions = runtimeGo.AddComponent<SceneTransitionManager>();
            }

            var caseManager = runtimeGo.GetComponent<CaseManager>();
            if (caseManager == null)
            {
                caseManager = runtimeGo.AddComponent<CaseManager>();
            }

            gameManager.Initialize(transitions, caseManager);
            if (Application.isPlaying && runtimeGo.scene.name != "DontDestroyOnLoad")
            {
                DontDestroyOnLoad(runtimeGo);
            }
        }

        private static void DestroySafe(Object obj)
        {
            if (obj == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }
    }
}
