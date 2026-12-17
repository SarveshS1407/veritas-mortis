using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Practical-effects 3D animated blood drip controller for the Veritas Mortis Main Menu.
    /// Drives irregular, non-repetitive gravity-driven droplets sliding down vertical blood streaks
    /// on the plaster wall and swelling/detaching off the blood-soaked walnut desk lip.
    /// Zero per-frame allocations in Update(); freezes cleanly when Reduced Motion is enabled.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldBloodDripController : MonoBehaviour
    {
        [System.Serializable]
        public struct DripTrack
        {
            public Transform droplet;
            public Vector3 startLocalPos;
            public float travelDistance;
            public float baseScale;
            public float minWaitSeconds;
            public float maxWaitSeconds;
            public float slideDuration;
            public bool freeFall;
        }

        [SerializeField] private DripTrack[] tracks = new DripTrack[0];

        private float[] stateTimers;
        private int[] states; // 0 = waiting, 1 = swelling, 2 = moving/falling
        private float[] phaseProgress;
        private float[] currentWaits;
        private float[] currentSlideDurations;
        private uint rngState = 0x980411AFu;
        private bool reducedMotion;

        /// <summary>Returns true when Reduced Motion is active and 3D blood droplets are frozen.</summary>
        public bool IsReducedMotion => reducedMotion;

        public void ConfigureTracks(DripTrack[] newTracks)
        {
            tracks = newTracks ?? new DripTrack[0];
            InitializeState();
            if (reducedMotion)
            {
                FreezeAtRestPose();
            }
        }

        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                FreezeAtRestPose();
            }
        }

        private void Awake()
        {
            InitializeState();
            if (Application.isPlaying)
            {
                reducedMotion = UserSettingsService.Load().reducedMotion;
                if (reducedMotion)
                {
                    FreezeAtRestPose();
                }
            }
        }

        private void OnEnable()
        {
            if (tracks != null && (stateTimers == null || stateTimers.Length != tracks.Length))
            {
                InitializeState();
            }
        }

        private void InitializeState()
        {
            if (tracks == null) return;
            int n = tracks.Length;
            stateTimers = new float[n];
            states = new int[n];
            phaseProgress = new float[n];
            currentWaits = new float[n];
            currentSlideDurations = new float[n];

            for (int i = 0; i < n; i++)
            {
                // Stagger initial phases so one drop is already mid-travel on load while others wait irregularly
                if (i == 0)
                {
                    states[i] = 2;
                    phaseProgress[i] = 0.28f;
                }
                else if (i == 2)
                {
                    states[i] = 1;
                    phaseProgress[i] = 0.55f;
                }
                else
                {
                    states[i] = 0;
                    stateTimers[i] = NextRange(0.4f, Mathf.Max(1.2f, tracks[i].minWaitSeconds));
                }
                currentWaits[i] = NextRange(Mathf.Max(1.5f, tracks[i].minWaitSeconds), Mathf.Max(4.0f, tracks[i].maxWaitSeconds));
                currentSlideDurations[i] = Mathf.Max(0.45f, tracks[i].slideDuration * NextRange(0.82f, 1.32f));
            }
            ApplyTransforms();
        }

        private void FreezeAtRestPose()
        {
            if (tracks == null) return;
            for (int i = 0; i < tracks.Length; i++)
            {
                if (tracks[i].droplet == null) continue;
                tracks[i].droplet.localPosition = tracks[i].startLocalPos + Vector3.down * (tracks[i].travelDistance * (tracks[i].freeFall ? 0.02f : 0.35f));
                float s = Mathf.Max(0.003f, tracks[i].baseScale);
                tracks[i].droplet.localScale = new Vector3(s, s * 1.45f, s);
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion || tracks == null || tracks.Length == 0)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.08f);
            for (int i = 0; i < tracks.Length; i++)
            {
                if (tracks[i].droplet == null) continue;

                int st = states[i];
                if (st == 0)
                {
                    stateTimers[i] -= dt;
                    if (stateTimers[i] <= 0f)
                    {
                        states[i] = 1;
                        phaseProgress[i] = 0f;
                    }
                }
                else if (st == 1)
                {
                    // Slow viscous surface-tension swell (2.0–4.2s)
                    float swellSpeed = tracks[i].freeFall ? 0.38f : 0.52f;
                    phaseProgress[i] += dt * swellSpeed;
                    if (phaseProgress[i] >= 1f)
                    {
                        states[i] = 2;
                        phaseProgress[i] = 0f;
                        currentSlideDurations[i] = Mathf.Max(0.42f, tracks[i].slideDuration * NextRange(0.78f, 1.38f));
                    }
                }
                else
                {
                    float dur = Mathf.Max(0.35f, currentSlideDurations[i]);
                    phaseProgress[i] += dt / dur;
                    if (phaseProgress[i] >= 1f)
                    {
                        states[i] = 0;
                        phaseProgress[i] = 0f;
                        currentWaits[i] = NextRange(Mathf.Max(2.0f, tracks[i].minWaitSeconds), Mathf.Max(5.5f, tracks[i].maxWaitSeconds));
                        stateTimers[i] = currentWaits[i];
                    }
                }
            }

            ApplyTransforms();
        }

        private void ApplyTransforms()
        {
            for (int i = 0; i < tracks.Length; i++)
            {
                Transform d = tracks[i].droplet;
                if (d == null) continue;
                float s = Mathf.Max(0.003f, tracks[i].baseScale);
                int st = states[i];
                float p = Mathf.Clamp01(phaseProgress[i]);

                if (st == 0)
                {
                    d.localPosition = tracks[i].startLocalPos;
                    d.localScale = Vector3.zero;
                }
                else if (st == 1)
                {
                    // Swelling bead clinging to underside / plaster ridge
                    float grow = p * p * (3f - 2f * p);
                    float sag = tracks[i].freeFall ? grow * s * 1.4f : grow * s * 0.6f;
                    d.localPosition = tracks[i].startLocalPos + Vector3.down * sag;
                    d.localScale = new Vector3(s * (0.35f + 0.65f * grow), s * (0.45f + 1.15f * grow), s * (0.35f + 0.65f * grow));
                }
                else
                {
                    if (tracks[i].freeFall)
                    {
                        // Gravity acceleration fall (y = 1/2 g t^2)
                        float fall = p * p;
                        d.localPosition = tracks[i].startLocalPos + Vector3.down * (s * 1.4f + fall * tracks[i].travelDistance);
                        float fade = 1f - Mathf.Clamp01((p - 0.85f) / 0.15f);
                        d.localScale = new Vector3(s * 0.72f * fade, s * (1.55f + 1.35f * p) * fade, s * 0.72f * fade);
                    }
                    else
                    {
                        // Viscous hesitant slide down rough plaster (stutters slightly over surface grit!)
                        float stutter = 0.022f * Mathf.Sin(p * 17.3f + i * 2.1f);
                        float eased = Mathf.Clamp01(p * p * (1.35f - 0.35f * p) + stutter * p);
                        float lateral = 0.0028f * Mathf.Sin(p * 9.5f + i * 1.7f);
                        d.localPosition = tracks[i].startLocalPos + new Vector3(lateral, -eased * tracks[i].travelDistance, 0f);
                        float tailThin = 1f - 0.55f * Mathf.Clamp01((p - 0.65f) / 0.35f);
                        d.localScale = new Vector3(s * 0.82f * tailThin, s * (1.45f + 0.85f * p) * tailThin, s * 0.45f * tailThin);
                    }
                }
            }
        }

        private float NextRange(float min, float max)
        {
            // Fast xorshift32 PRNG — zero allocations, irregular non-repeating drip cadence
            rngState ^= rngState << 13;
            rngState ^= rngState >> 17;
            rngState ^= rngState << 5;
            float u = (rngState & 0x00FFFFFFu) / 16777215f;
            return min + u * (max - min);
        }
    }
}
