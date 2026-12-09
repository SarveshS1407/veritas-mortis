using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Adds horizontal letter tracking to uGUI Text while preserving Left, Center, and Right line alignment
    /// and avoiding per-frame allocations. Disables cleanly if no Text component is present or tracking is zero.
    /// </summary>
    [RequireComponent(typeof(Text))]
    [DisallowMultipleComponent]
    public sealed class EditorialTextTracking : BaseMeshEffect
    {
        [SerializeField] private float trackingPixels;
        [SerializeField] private bool trackingEnabled = true;

        private readonly List<UIVertex> quadVerts = new List<UIVertex>(256);
        private readonly List<float> quadOffsets = new List<float>(64);
        private readonly List<int> lineStartQuads = new List<int>(16);

        private Text cachedText;

        public float TrackingPixels
        {
            get => trackingPixels;
            set
            {
                if (Mathf.Approximately(trackingPixels, value))
                {
                    return;
                }

                trackingPixels = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }

        public bool TrackingEnabled
        {
            get => trackingEnabled;
            set
            {
                if (trackingEnabled == value)
                {
                    return;
                }

                trackingEnabled = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();
            cachedText = GetComponent<Text>();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || !trackingEnabled || vh == null || Mathf.Approximately(trackingPixels, 0f))
            {
                return;
            }

            int vertCount = vh.currentVertCount;
            if (vertCount < 8 || (vertCount % 4) != 0)
            {
                return;
            }

            if (cachedText == null)
            {
                cachedText = GetComponent<Text>();
            }

            if (cachedText == null || cachedText.supportRichText)
            {
                return;
            }

            if (cachedText.horizontalOverflow == HorizontalWrapMode.Wrap &&
                cachedText.cachedTextGenerator != null &&
                cachedText.cachedTextGenerator.lineCount > 1)
            {
                return;
            }

            int quadCount = vertCount / 4;
            quadVerts.Clear();
            if (quadVerts.Capacity < vertCount)
            {
                quadVerts.Capacity = vertCount;
            }

            UIVertex tempVert = default;
            for (int i = 0; i < vertCount; i++)
            {
                vh.PopulateUIVertex(ref tempVert, i);
                quadVerts.Add(tempVert);
            }

            quadOffsets.Clear();
            if (quadOffsets.Capacity < quadCount)
            {
                quadOffsets.Capacity = quadCount;
            }

            lineStartQuads.Clear();
            lineStartQuads.Add(0);

            float lineThresholdY = Mathf.Max(4f, cachedText.fontSize * 0.45f);
            float wordGapThreshold = Mathf.Max(2f, cachedText.fontSize * 0.16f);

            float prevMinX = GetQuadMinX(0);
            float prevMaxX = GetQuadMaxX(0);
            float prevCenterY = GetQuadCenterY(0);
            float cumulativeShift = 0f;
            quadOffsets.Add(0f);

            for (int q = 1; q < quadCount; q++)
            {
                float minX = GetQuadMinX(q);
                float maxX = GetQuadMaxX(q);
                float centerY = GetQuadCenterY(q);

                bool droppedLine = (prevCenterY - centerY) > lineThresholdY;
                bool wrappedHorizontally = minX < (prevMinX - wordGapThreshold);

                if (droppedLine || wrappedHorizontally)
                {
                    lineStartQuads.Add(q);
                    cumulativeShift = 0f;
                }
                else
                {
                    float gap = minX - prevMaxX;
                    int steps = gap > wordGapThreshold ? 2 : 1;
                    cumulativeShift += trackingPixels * steps;
                }

                quadOffsets.Add(cumulativeShift);
                prevMinX = minX;
                prevMaxX = maxX;
                prevCenterY = centerY;
            }

            lineStartQuads.Add(quadCount);

            float alignFactor = ResolveHorizontalAlignmentFactor(cachedText.alignment);
            for (int l = 0; l < lineStartQuads.Count - 1; l++)
            {
                int startQ = lineStartQuads[l];
                int endQ = lineStartQuads[l + 1];
                if (endQ <= startQ)
                {
                    continue;
                }

                float lineTotalAdded = quadOffsets[endQ - 1];
                float anchorCorrection = -lineTotalAdded * alignFactor;

                for (int q = startQ; q < endQ; q++)
                {
                    float dx = quadOffsets[q] + anchorCorrection;
                    if (Mathf.Approximately(dx, 0f))
                    {
                        continue;
                    }

                    int baseIdx = q * 4;
                    for (int k = 0; k < 4; k++)
                    {
                        UIVertex v = quadVerts[baseIdx + k];
                        v.position.x += dx;
                        vh.SetUIVertex(v, baseIdx + k);
                    }
                }
            }
        }

        private float GetQuadMinX(int quadIndex)
        {
            int b = quadIndex * 4;
            return Mathf.Min(
                Mathf.Min(quadVerts[b].position.x, quadVerts[b + 1].position.x),
                Mathf.Min(quadVerts[b + 2].position.x, quadVerts[b + 3].position.x));
        }

        private float GetQuadMaxX(int quadIndex)
        {
            int b = quadIndex * 4;
            return Mathf.Max(
                Mathf.Max(quadVerts[b].position.x, quadVerts[b + 1].position.x),
                Mathf.Max(quadVerts[b + 2].position.x, quadVerts[b + 3].position.x));
        }

        private float GetQuadCenterY(int quadIndex)
        {
            int b = quadIndex * 4;
            return (quadVerts[b].position.y + quadVerts[b + 1].position.y + quadVerts[b + 2].position.y + quadVerts[b + 3].position.y) * 0.25f;
        }

        private static float ResolveHorizontalAlignmentFactor(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperCenter:
                case TextAnchor.MiddleCenter:
                case TextAnchor.LowerCenter:
                    return 0.5f;
                case TextAnchor.UpperRight:
                case TextAnchor.MiddleRight:
                case TextAnchor.LowerRight:
                    return 1f;
                default:
                    return 0f;
            }
        }
    }
}
