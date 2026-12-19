using UnityEngine;

namespace VeritasMortis.Investigation
{
    /// <summary>
    /// Subtle, zero-allocation practical light flicker for interior noir environments
    /// (warm candle breathing in North Parish; aging fluorescent/tungsten hum in St. Jude Ward C).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CaseAmbientAtmosphereAnimator : MonoBehaviour
    {
        [SerializeField] private Light[] modulatedLights;
        [SerializeField] private float[] baseIntensities;
        [SerializeField] private float flickerAmplitude = 0.08f;
        [SerializeField] private float flickerSpeed = 3.2f;
        [SerializeField] private bool fluorescentMode;

        private float _phaseSeed;

        public void Configure(Light[] lights, float amplitude, float speed, bool isFluorescent)
        {
            modulatedLights = lights;
            flickerAmplitude = Mathf.Clamp(amplitude, 0.01f, 0.35f);
            flickerSpeed = Mathf.Clamp(speed, 0.5f, 18f);
            fluorescentMode = isFluorescent;

            if (lights != null)
            {
                baseIntensities = new float[lights.Length];
                for (int i = 0; i < lights.Length; i++)
                {
                    baseIntensities[i] = lights[i] != null ? lights[i].intensity : 1f;
                }
            }
        }

        private void Awake()
        {
            _phaseSeed = Mathf.Abs(GetInstanceID() % 97) * 0.37f;
            if (modulatedLights != null && (baseIntensities == null || baseIntensities.Length != modulatedLights.Length))
            {
                baseIntensities = new float[modulatedLights.Length];
                for (int i = 0; i < modulatedLights.Length; i++)
                {
                    baseIntensities[i] = modulatedLights[i] != null ? modulatedLights[i].intensity : 1f;
                }
            }
        }

        private void Update()
        {
            if (modulatedLights == null || baseIntensities == null) return;
            float t = Time.time * flickerSpeed + _phaseSeed;

            for (int i = 0; i < modulatedLights.Length; i++)
            {
                Light l = modulatedLights[i];
                if (l == null) continue;

                float phase = t + i * 1.93f;
                float wave = Mathf.Sin(phase) * 0.55f + Mathf.Sin(phase * 2.37f) * 0.30f + Mathf.Sin(phase * 4.11f) * 0.15f;
                if (fluorescentMode)
                {
                    // Rare subtle voltage dip rather than distracting strobe
                    float dip = Mathf.Sin(phase * 0.43f) > 0.94f ? -0.18f : 0f;
                    l.intensity = Mathf.Max(0.25f, baseIntensities[i] * (1f + wave * flickerAmplitude * 0.55f + dip));
                }
                else
                {
                    // Gentle organic candle breathing
                    l.intensity = Mathf.Max(0.35f, baseIntensities[i] * (1f + wave * flickerAmplitude));
                }
            }
        }
    }
}
