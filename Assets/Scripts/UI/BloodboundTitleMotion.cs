using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Per-character BaseMeshEffect for the VERITAS MORTIS title: drives organic staggered letter-by-letter
    /// emergence during the cinematic opening sequence and rare, restrained psychological micro-irregularity
    /// on selected glyphs without compromising legibility or allocating per frame.
    /// </summary>
    [RequireComponent(typeof(Text))]
    [DisallowMultipleComponent]
    public sealed class BloodboundTitleMotion : BaseMeshEffect
    {
        [SerializeField] [Range(0f, 1f)] private float revealProgress = 1f;
        [SerializeField] private float revealRisePixels = 6f;
        [SerializeField] private bool reducedMotion;

        private readonly List<UIVertex> verts = new List<UIVertex>(256);
        private float nextGlitchTime = 9.5f;
        private float glitchRemaining;
        private int glitchGlyphA = 2;
        private int glitchGlyphB = 9;
        private float glitchPhase;

        public float RevealProgress
        {
            get => revealProgress;
            set
            {
                float clamped = Mathf.Clamp01(value);
                if (Mathf.Approximately(revealProgress, clamped)) return;
                revealProgress = clamped;
                if (graphic != null) graphic.SetVerticesDirty();
            }
        }

        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                revealProgress = 1f;
                glitchRemaining = 0f;
            }
            if (graphic != null) graphic.SetVerticesDirty();
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion || revealProgress < 0.999f)
            {
                return;
            }

            float t = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;

            if (glitchRemaining <= 0f && t >= nextGlitchTime)
            {
                glitchRemaining = 0.14f;
                nextGlitchTime = t + 11.5f + Mathf.Abs(Mathf.Sin(t * 1.7f)) * 7.5f;
                glitchGlyphA = (Mathf.FloorToInt(t * 3f) % 6);
                glitchGlyphB = 7 + (Mathf.FloorToInt(t * 5f) % 6);
                glitchPhase = t * 47f;
            }

            if (glitchRemaining > 0f)
            {
                glitchRemaining = Mathf.Max(0f, glitchRemaining - dt);
                glitchPhase += dt * 78f;
                if (graphic != null) graphic.SetVerticesDirty();
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh == null)
            {
                return;
            }

            int vertCount = vh.currentVertCount;
            if (vertCount < 4 || (vertCount % 4) != 0)
            {
                return;
            }

            bool animatingReveal = !reducedMotion && revealProgress < 0.999f;
            bool animatingGlitch = !reducedMotion && glitchRemaining > 0f;
            if (!animatingReveal && !animatingGlitch)
            {
                return;
            }

            verts.Clear();
            if (verts.Capacity < vertCount) verts.Capacity = vertCount;

            UIVertex v = default;
            for (int i = 0; i < vertCount; i++)
            {
                vh.PopulateUIVertex(ref v, i);
                verts.Add(v);
            }

            int glyphCount = vertCount / 4;
            for (int g = 0; g < glyphCount; g++)
            {
                float alphaMul = 1f;
                float dx = 0f;
                float dy = 0f;

                if (animatingReveal)
                {
                    // Non-linear organic haunted entrance order per character
                    float hashOrder = Mathf.Repeat(g * 0.37f + (g >= 7 ? 0.28f : 0f), 0.72f);
                    float localP = Mathf.Clamp01((revealProgress - hashOrder * 0.65f) / 0.35f);
                    float smooth = localP * localP * (3f - 2f * localP);
                    alphaMul *= smooth;
                    dy += (1f - smooth) * -revealRisePixels;
                }

                if (animatingGlitch && (g == glitchGlyphA || g == glitchGlyphB))
                {
                    float env = Mathf.Sin((glitchRemaining / 0.14f) * Mathf.PI);
                    dx += Mathf.Sin(glitchPhase + g * 2.3f) * 1.4f * env;
                    dy += Mathf.Cos(glitchPhase * 1.3f + g) * 0.75f * env;
                    alphaMul *= (1f - 0.22f * env);
                }

                int baseIdx = g * 4;
                for (int k = 0; k < 4; k++)
                {
                    UIVertex gv = verts[baseIdx + k];
                    gv.position.x += dx;
                    gv.position.y += dy;
                    Color32 c = gv.color;
                    c.a = (byte)Mathf.RoundToInt(c.a * alphaMul);
                    gv.color = c;
                    vh.SetUIVertex(gv, baseIdx + k);
                }
            }
        }
    }
}
