using System;
using UnityEngine;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Single-draw-call uGUI MaskableGraphic rendering physically inspired, non-repeating viscous wet-blood drips
    /// (surface-tension bead formation, gravity elongation, sinuous meniscus trail, merging micro-surge,
    /// droplet separation & falling, and drying/fade). Designed for use with VeritasMortis/WetBloodUI.
    /// Zero per-frame heap allocations.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BloodboundDripGraphic : MaskableGraphic
    {
        [Serializable]
        public struct DripAnchorSpec
        {
            [Range(0f, 1f)] public float normalizedX;
            public float yOffsetPixels;
            public float minLength;
            public float maxLength;
            public float baseWidth;
            public float startDelay;
            public bool canDetach;
        }

        private enum DripStage { Dormant, BeadForming, Elongating, DetachedFalling, Drying }

        private struct DripState
        {
            public float anchorNormX;
            public float anchorYOffset;
            public float minLength;
            public float maxLength;
            public float targetLength;
            public float baseWidth;
            public float bulbRadius;
            public float speed;
            public float seed;
            public float sinuousAmp;
            public float sinuousFreq;
            public float opacity;
            public bool canDetach;
            public bool isTransient;

            public DripStage stage;
            public float stageTimer;
            public float beadDuration;
            public float currentLength;
            public float bulbProgress;
            public float mergePulse;
            public float detachedY;
            public float detachedVel;
            public float detachedRadius;
            public float alpha;
        }

        [Header("Drip Configuration")]
        [SerializeField] private DripAnchorSpec[] anchorSpecs;
        [SerializeField] private int randomSeed = 19980411;
        [SerializeField] private bool autoStart = true;
        [SerializeField] private float globalOpacity = 0.96f;
        [SerializeField] private float timeScale = 1.0f;

        private const int MaxTransientDrips = 4;
        private const int TrailSegments = 9;

        private DripState[] strands;
        private int totalCapacity;
        private int persistentCount;
        private int nextTransientSlot;
        private System.Random rng;
        private bool dripsActive;
        private bool reducedMotion;
        private float lastDripAudioTime = -10f;
        private Action onDropletDetached;

        public void SetDropletAudioCallback(Action callback)
        {
            onDropletDetached = callback;
        }

        /// <summary>Starts or pauses drip formation (e.g., delayed until after title reveal).</summary>
        public void SetDripsActive(bool active)
        {
            dripsActive = active;
            if (active && strands == null)
            {
                InitializeStrands();
            }
            SetVerticesDirty();
        }

        /// <summary>Honors Reduced Motion by freezing strands in a restrained, clean static state.</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (strands == null)
            {
                InitializeStrands();
            }
            if (reducedMotion)
            {
                ApplyStaticReducedMotionPose();
            }
            SetVerticesDirty();
        }

        /// <summary>Configures custom anchor points programmatically (used during scene setup).</summary>
        public void ConfigureAnchors(DripAnchorSpec[] specs, int seed, bool startImmediately, float opacity = 0.96f)
        {
            anchorSpecs = specs;
            randomSeed = seed;
            autoStart = startImmediately;
            globalOpacity = opacity;
            InitializeStrands();
            dripsActive = startImmediately;
            SetVerticesDirty();
        }

        /// <summary>Spawns a restrained reactive blood bead/drip on hover or selection.</summary>
        public void TriggerTransientDrip(float normalizedX, float yOffsetPixels, float maxLen = 28f, float width = 3.2f)
        {
            if (reducedMotion || !gameObject.activeInHierarchy)
            {
                return;
            }
            if (strands == null)
            {
                InitializeStrands();
            }
            if (totalCapacity <= persistentCount)
            {
                return;
            }

            int idx = persistentCount + (nextTransientSlot % MaxTransientDrips);
            nextTransientSlot++;

            ref DripState s = ref strands[idx];
            s.anchorNormX = Mathf.Clamp01(normalizedX);
            s.anchorYOffset = yOffsetPixels;
            s.minLength = maxLen * 0.65f;
            s.maxLength = maxLen;
            s.targetLength = NextRange(s.minLength, s.maxLength);
            s.baseWidth = width;
            s.bulbRadius = width * 1.18f;
            s.speed = NextRange(14f, 22f);
            s.seed = NextRange(0f, 100f);
            s.sinuousAmp = NextRange(0.45f, 1.35f);
            s.sinuousFreq = NextRange(0.08f, 0.16f);
            s.opacity = 0.92f;
            s.canDetach = false;
            s.isTransient = true;
            s.stage = DripStage.BeadForming;
            s.stageTimer = 0f;
            s.beadDuration = 0.42f;
            s.currentLength = 0f;
            s.bulbProgress = 0.05f;
            s.mergePulse = 0f;
            s.detachedY = 0f;
            s.detachedVel = 0f;
            s.detachedRadius = 0f;
            s.alpha = 0.95f;
            dripsActive = true;
            SetVerticesDirty();
        }

        /// <summary>Deterministically advances the simulation to a specific elapsed time for testing/QA capture.</summary>
        public void SimulateForCapture(float elapsedSeconds)
        {
            InitializeStrands();
            dripsActive = true;
            reducedMotion = false;
            const float step = 1f / 30f;
            float t = 0f;
            while (t < elapsedSeconds)
            {
                StepSimulation(step, suppressAudio: true);
                t += step;
            }
            SetVerticesDirty();
        }

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            InitializeStrands();
            dripsActive = autoStart;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (strands == null)
            {
                InitializeStrands();
            }
            if (reducedMotion)
            {
                ApplyStaticReducedMotionPose();
            }
            SetVerticesDirty();
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion || !dripsActive || strands == null)
            {
                return;
            }

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.08f) * timeScale;
            if (dt <= 0f)
            {
                return;
            }

            StepSimulation(dt, suppressAudio: false);
            SetVerticesDirty();
        }

        private void InitializeStrands()
        {
            rng = new System.Random(randomSeed);
            persistentCount = anchorSpecs != null ? anchorSpecs.Length : 0;
            totalCapacity = persistentCount + MaxTransientDrips;
            strands = new DripState[totalCapacity];

            for (int i = 0; i < persistentCount; i++)
            {
                var spec = anchorSpecs[i];
                strands[i] = new DripState
                {
                    anchorNormX = spec.normalizedX,
                    anchorYOffset = spec.yOffsetPixels,
                    minLength = Mathf.Max(8f, spec.minLength),
                    maxLength = Mathf.Max(14f, spec.maxLength),
                    baseWidth = Mathf.Max(1.6f, spec.baseWidth),
                    canDetach = spec.canDetach,
                    isTransient = false
                };
                ResetStrand(ref strands[i], spec.startDelay);
            }

            for (int i = persistentCount; i < totalCapacity; i++)
            {
                strands[i] = new DripState
                {
                    isTransient = true,
                    stage = DripStage.Dormant,
                    alpha = 0f
                };
            }
        }

        private void ResetStrand(ref DripState s, float delay)
        {
            s.stage = DripStage.Dormant;
            s.stageTimer = -Mathf.Max(0f, delay);
            s.targetLength = NextRange(s.minLength, s.maxLength);
            s.beadDuration = NextRange(0.75f, 1.85f);
            s.speed = NextRange(7.5f, 17.5f);
            s.bulbRadius = s.baseWidth * NextRange(1.08f, 1.48f);
            s.seed = NextRange(0f, 100f);
            s.sinuousAmp = NextRange(0.45f, 1.85f);
            s.sinuousFreq = NextRange(0.06f, 0.14f);
            s.opacity = NextRange(0.84f, 1.0f);
            s.currentLength = 0f;
            s.bulbProgress = 0f;
            s.mergePulse = 0f;
            s.detachedY = 0f;
            s.detachedVel = 0f;
            s.detachedRadius = 0f;
            s.alpha = 0f;
        }

        private void ApplyStaticReducedMotionPose()
        {
            if (strands == null) return;
            for (int i = 0; i < persistentCount; i++)
            {
                ref DripState s = ref strands[i];
                s.stage = DripStage.Drying;
                s.bulbProgress = 0.85f;
                s.currentLength = Mathf.Lerp(s.minLength, s.maxLength, 0.45f);
                s.alpha = 0.72f * s.opacity;
                s.detachedRadius = 0f;
            }
            for (int i = persistentCount; i < totalCapacity; i++)
            {
                strands[i].stage = DripStage.Dormant;
                strands[i].alpha = 0f;
            }
        }

        private void StepSimulation(float dt, bool suppressAudio)
        {
            for (int i = 0; i < totalCapacity; i++)
            {
                ref DripState s = ref strands[i];
                if (s.isTransient && s.stage == DripStage.Dormant)
                {
                    continue;
                }

                s.stageTimer += dt;

                switch (s.stage)
                {
                    case DripStage.Dormant:
                        if (s.stageTimer >= 0f)
                        {
                            s.stage = DripStage.BeadForming;
                            s.stageTimer = 0f;
                            s.alpha = s.opacity;
                        }
                        break;

                    case DripStage.BeadForming:
                    {
                        float p = Mathf.Clamp01(s.stageTimer / Mathf.Max(0.2f, s.beadDuration));
                        // Slow surface-tension swell with easing
                        s.bulbProgress = p * p * (3f - 2f * p);
                        s.currentLength = s.bulbProgress * s.bulbRadius * 0.9f;
                        s.alpha = Mathf.Lerp(0.2f, s.opacity, Mathf.Clamp01(p * 1.6f));
                        if (p >= 1f)
                        {
                            s.stage = DripStage.Elongating;
                            s.stageTimer = 0f;
                        }
                        break;
                    }

                    case DripStage.Elongating:
                    {
                        float progress = s.targetLength > 0.01f ? Mathf.Clamp01(s.currentLength / s.targetLength) : 1f;
                        // Viscous gravity curve: slow start breaking surface tension, organic mid-surge, gentle viscous drag near tip
                        float surge = Mathf.Exp(-Mathf.Pow((progress - 0.52f) / 0.14f, 2f)) * 0.45f;
                        s.mergePulse = surge;
                        float vel = s.speed * (0.42f + 1.15f * Mathf.Sin(progress * Mathf.PI * 0.85f) + surge);
                        s.currentLength += vel * dt;
                        s.bulbProgress = 1f + surge * 0.28f;

                        if (s.currentLength >= s.targetLength)
                        {
                            s.currentLength = s.targetLength;
                            if (s.canDetach && rng.NextDouble() < 0.72)
                            {
                                s.stage = DripStage.DetachedFalling;
                                s.stageTimer = 0f;
                                s.detachedY = s.currentLength + s.bulbRadius * 0.4f;
                                s.detachedVel = 18f;
                                s.detachedRadius = s.bulbRadius * 0.92f;
                                s.bulbProgress = 0.45f; // Pinched upper trail tip
                                if (!suppressAudio && onDropletDetached != null && (Time.unscaledTime - lastDripAudioTime) > 3.6f)
                                {
                                    lastDripAudioTime = Time.unscaledTime;
                                    onDropletDetached.Invoke();
                                }
                            }
                            else
                            {
                                s.stage = DripStage.Drying;
                                s.stageTimer = 0f;
                            }
                        }
                        break;
                    }

                    case DripStage.DetachedFalling:
                    {
                        // Gravity acceleration on detached droplet with slight air/surface drag
                        s.detachedVel += 220f * dt;
                        s.detachedY += s.detachedVel * dt;
                        // Slowly dry the lingering upper trail while droplet falls
                        s.alpha = Mathf.Max(0f, s.alpha - dt * 0.14f);
                        if (s.detachedY > s.targetLength + 170f || s.stageTimer > 1.45f)
                        {
                            s.detachedRadius = 0f;
                            s.stage = DripStage.Drying;
                            s.stageTimer = 0f;
                        }
                        break;
                    }

                    case DripStage.Drying:
                    {
                        float holdTime = s.isTransient ? 1.4f : 3.2f;
                        if (s.stageTimer > holdTime)
                        {
                            s.alpha = Mathf.MoveTowards(s.alpha, 0f, dt * (s.isTransient ? 0.55f : 0.22f));
                            if (s.alpha <= 0.005f)
                            {
                                if (s.isTransient)
                                {
                                    s.stage = DripStage.Dormant;
                                    s.alpha = 0f;
                                }
                                else
                                {
                                    ResetStrand(ref s, NextRange(1.8f, 6.2f));
                                }
                            }
                        }
                        break;
                    }
                }
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (strands == null)
            {
                return;
            }

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 1f)
            {
                return;
            }

            for (int i = 0; i < totalCapacity; i++)
            {
                ref DripState s = ref strands[i];
                if (s.stage == DripStage.Dormant || s.alpha <= 0.005f)
                {
                    continue;
                }

                float rootX = rect.xMin + rect.width * s.anchorNormX;
                float rootY = rect.yMax + s.anchorYOffset;
                float finalAlpha = Mathf.Clamp01(s.alpha * globalOpacity * color.a);
                Color32 c32 = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(finalAlpha * 255f));

                // 1. Subtle pooling meniscus cap at the anchor edge
                float capW = s.baseWidth * (1.35f + 0.45f * s.bulbProgress);
                float capH = Mathf.Max(2.2f, s.baseWidth * 0.95f);
                EmitQuad(vh, rootX, rootY + capH * 0.25f, capW * 0.55f, rootX, rootY - capH * 0.85f, s.baseWidth * 0.52f, 0.55f, s.seed, c32, 1.0f, 0.72f);

                // 2. Sinuous tapering wet blood trail + heavy rounded teardrop bulb at tip
                float len = s.currentLength;
                if (len > 1.5f)
                {
                    float prevX = rootX;
                    float prevY = rootY;
                    float prevHalfW = s.baseWidth * 0.58f;

                    for (int seg = 1; seg <= TrailSegments; seg++)
                    {
                        float f = seg / (float)TrailSegments;
                        float y = rootY - len * f;
                        // Gentle organic wobble along descent
                        float wobble = Mathf.Sin(f * len * s.sinuousFreq + s.seed) * s.sinuousAmp * f * (1f - 0.3f * f);
                        float x = rootX + wobble;

                        // Variable thickness profile: wide root -> thin stretched neck -> swollen teardrop bulb at bottom
                        float neckPinch = Mathf.Lerp(0.62f, 0.34f, Mathf.Sin(f * Mathf.PI * 0.78f));
                        float bulbSwell = Mathf.Pow(Mathf.Clamp01((f - 0.66f) / 0.34f), 1.65f);
                        float halfW = Mathf.Lerp(s.baseWidth * neckPinch, s.bulbRadius * 0.82f * s.bulbProgress, bulbSwell);

                        // Taper rounded bottom tip of teardrop
                        if (seg == TrailSegments)
                        {
                            halfW *= 0.58f;
                        }

                        float bulbMeta = Mathf.Lerp(0.18f, 1.0f, bulbSwell);
                        float uvYTop = 1f - (seg - 1) / (float)TrailSegments;
                        float uvYBot = 1f - f;

                        EmitQuad(vh, prevX, prevY, prevHalfW, x, y, halfW, bulbMeta, s.seed, c32, uvYTop, uvYBot);

                        prevX = x;
                        prevY = y;
                        prevHalfW = halfW;
                    }

                    // Rounded glossy teardrop bulb head cap right at the tip of elongating drips
                    if (s.bulbProgress > 0.15f)
                    {
                        float tipWobble = Mathf.Sin(len * s.sinuousFreq + s.seed) * s.sinuousAmp * 0.7f;
                        float r = s.bulbRadius * (0.68f + 0.34f * s.bulbProgress);
                        EmitDropletQuad(vh, rootX + tipWobble, rootY - len - r * 0.15f, r, r * 1.28f, s.seed, c32);
                    }
                }
                else
                {
                    // Bead forming right at the edge
                    float r = s.bulbRadius * (0.35f + 0.65f * s.bulbProgress);
                    EmitDropletQuad(vh, rootX, rootY - r * 0.55f, r * 1.05f, r * 1.15f, s.seed, c32);
                }

                // 3. Detached falling teardrop
                if (s.stage == DripStage.DetachedFalling && s.detachedRadius > 0.5f)
                {
                    float dropAlpha = finalAlpha * Mathf.Clamp01(1f - (s.detachedY - s.targetLength) / 165f);
                    if (dropAlpha > 0.02f)
                    {
                        Color32 dc = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(dropAlpha * 255f));
                        float tipWobble = Mathf.Sin(s.targetLength * s.sinuousFreq + s.seed) * s.sinuousAmp * 0.7f;
                        float stretch = 1.25f + Mathf.Clamp01(s.detachedVel / 220f) * 0.75f;
                        EmitDropletQuad(vh, rootX + tipWobble, rootY - s.detachedY, s.detachedRadius * 0.85f, s.detachedRadius * stretch, s.seed + 3.1f, dc);
                    }
                }
            }
        }

        private static void EmitQuad(
            VertexHelper vh,
            float xTop, float yTop, float halfWTop,
            float xBot, float yBot, float halfWBot,
            float bulbFactor, float seed, Color32 col,
            float uvYTop, float uvYBot)
        {
            int idx = vh.currentVertCount;
            UIVertex v = UIVertex.simpleVert;
            v.color = col;
            v.uv1 = new Vector2(bulbFactor, seed);

            v.position = new Vector3(xTop - halfWTop, yTop, 0f);
            v.uv0 = new Vector2(0f, uvYTop);
            vh.AddVert(v);

            v.position = new Vector3(xTop + halfWTop, yTop, 0f);
            v.uv0 = new Vector2(1f, uvYTop);
            vh.AddVert(v);

            v.position = new Vector3(xBot + halfWBot, yBot, 0f);
            v.uv0 = new Vector2(1f, uvYBot);
            vh.AddVert(v);

            v.position = new Vector3(xBot - halfWBot, yBot, 0f);
            v.uv0 = new Vector2(0f, uvYBot);
            vh.AddVert(v);

            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx, idx + 2, idx + 3);
        }

        private static void EmitDropletQuad(VertexHelper vh, float cx, float cy, float rx, float ry, float seed, Color32 col)
        {
            EmitQuad(vh, cx, cy + ry, rx * 0.88f, cx, cy - ry, rx, 1.0f, seed, col, 1.0f, 0.0f);
        }

        private float NextRange(float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }
    }
}
