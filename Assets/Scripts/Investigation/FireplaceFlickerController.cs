using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation
{
    /// <summary>
    /// Restrained, physically motivated hearth firelight controller for the Victorian Living Room fireplace.
    /// Modulates non-shadow practical fireplace bounce light and optional ember emissive material cleanly
    /// with zero per-frame allocations and strict Reduced Motion accessibility compliance.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FireplaceFlickerController : MonoBehaviour
    {
        [SerializeField] private Light firePointLight;
        [SerializeField] private float baseIntensity = 2.65f;
        [SerializeField] private float flickerAmplitude = 0.34f;
        [SerializeField] private Color warmBaseColor = new Color(1.00f, 0.56f, 0.24f);
        [SerializeField] private Color emberHighlightColor = new Color(1.00f, 0.68f, 0.32f);
        [SerializeField] private ParticleSystem emberParticles;

        private bool reducedMotion;
        private Vector3 baseLocalPosition;
        private bool hasBasePos;

        public bool IsReducedMotion => reducedMotion;

        public void Configure(Light targetLight, float intensity, float amplitude, ParticleSystem particles = null)
        {
            firePointLight = targetLight;
            baseIntensity = Mathf.Max(0.1f, intensity);
            flickerAmplitude = Mathf.Clamp(amplitude, 0f, 1.5f);
            emberParticles = particles;
            if (firePointLight != null)
            {
                baseLocalPosition = firePointLight.transform.localPosition;
                hasBasePos = true;
            }
        }

        public void SetReducedMotion(bool enabled)
        {
            reducedMotion = enabled;
            if (reducedMotion)
            {
                if (firePointLight != null)
                {
                    firePointLight.intensity = baseIntensity;
                    firePointLight.color = warmBaseColor;
                    if (hasBasePos) firePointLight.transform.localPosition = baseLocalPosition;
                }
                if (emberParticles != null)
                {
                    emberParticles.Pause(true);
                }
            }
            else if (emberParticles != null && Application.isPlaying && !emberParticles.isPlaying)
            {
                emberParticles.Play(true);
            }
        }

        private void Awake()
        {
            if (firePointLight == null)
            {
                firePointLight = GetComponent<Light>();
            }
            if (firePointLight != null)
            {
                baseLocalPosition = firePointLight.transform.localPosition;
                hasBasePos = true;
            }
            if (Application.isPlaying)
            {
                SetReducedMotion(UserSettingsService.Load().reducedMotion);
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || reducedMotion || firePointLight == null)
            {
                return;
            }

            float t = Time.time;
            float wave =
                Mathf.Sin(t * 6.3f) * 0.48f +
                Mathf.Sin(t * 13.7f + 1.2f) * 0.30f +
                Mathf.Sin(t * 23.1f + 2.7f) * 0.22f;

            firePointLight.intensity = Mathf.Max(0.4f, baseIntensity + wave * flickerAmplitude);
            firePointLight.color = Color.Lerp(warmBaseColor, emberHighlightColor, Mathf.Clamp01(wave * 0.5f + 0.5f));

            if (hasBasePos)
            {
                firePointLight.transform.localPosition = baseLocalPosition + new Vector3(
                    Mathf.Sin(t * 7.8f) * 0.014f,
                    Mathf.Cos(t * 9.4f) * 0.012f,
                    0f);
            }
        }
    }
}
