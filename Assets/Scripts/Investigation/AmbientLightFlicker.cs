using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation
{
    /// <summary>
    /// Subtle practical light pool animation (incandescent desk lamp / stairwell tube) obeying Reduced Motion.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class AmbientLightFlicker : MonoBehaviour
    {
        [SerializeField] private float baseAlpha = 0.28f;
        [SerializeField] private float pulseAmplitude = 0.035f;
        [SerializeField] private float pulseSpeed = 2.1f;
        [SerializeField] private float phaseOffset;
        [SerializeField] private bool occasionalDip;

        private SpriteRenderer spriteRenderer;
        private Color baseColor;
        private bool reducedMotion;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }

            reducedMotion = UserSettingsService.Load().reducedMotion;
            ApplyAlpha(baseAlpha);
        }

        /// <summary>Refreshes the reduced motion flag from settings (for runtime settings changes or tests).</summary>
        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                ApplyAlpha(baseAlpha);
            }
        }

        private void Update()
        {
            if (reducedMotion || spriteRenderer == null)
            {
                return;
            }

            float t = Time.time + phaseOffset;
            float alpha = baseAlpha + Mathf.Sin(t * pulseSpeed) * pulseAmplitude;
            if (occasionalDip)
            {
                float dipWave = Mathf.Sin(t * 7.3f) * Mathf.Sin(t * 1.37f);
                if (dipWave > 0.86f)
                {
                    alpha *= 0.65f;
                }
            }

            ApplyAlpha(Mathf.Clamp01(alpha));
        }

        private void ApplyAlpha(float alpha)
        {
            if (spriteRenderer == null)
            {
                return;
            }

            var c = baseColor;
            c.a = alpha;
            spriteRenderer.color = c;
        }
    }
}
