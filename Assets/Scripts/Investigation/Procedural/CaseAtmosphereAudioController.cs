using System;
using UnityEngine;

namespace VeritasMortis.Investigation.Procedural
{
    /// <summary>Atmospheric soundscape preset differentiating Case 02 (Ward C) and Case 03 (North Parish Belfry).</summary>
    public enum CaseSoundscapeProfile
    {
        StJudeWardC = 0,
        NorthParishBelfry = 1
    }

    /// <summary>
    /// Zero-dependency procedural ambient and interaction foley synthesizer for Case 02 and Case 03.
    /// Generates subtle rain/fluorescent clinical hum for St. Jude Ward C and hollow stone-tower wind
    /// plus distant muffled bronze bell harmonics for North Parish Belltower.
    /// </summary>
    public sealed class CaseAtmosphereAudioController : MonoBehaviour
    {
        [SerializeField] private CaseSoundscapeProfile profile = CaseSoundscapeProfile.StJudeWardC;
        [SerializeField] private float ambientVolume = 0.22f;
        [SerializeField] private float sfxVolume = 0.36f;

        private AudioSource ambientSource;
        private AudioSource sfxSource;
        private AudioClip interactClip;
        private AudioClip contradictionClip;

        public void ConfigureProfile(CaseSoundscapeProfile newProfile)
        {
            profile = newProfile;
        }

        private void Awake()
        {
            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
            ambientSource.spatialBlend = 0f;
            ambientSource.volume = ambientVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.volume = sfxVolume;

            ambientSource.clip = BuildAmbientClip(profile);
            interactClip = BuildToneClip("CaseInteractCue", 420f, 0.14f, 0.18f);
            contradictionClip = BuildToneClip("CaseContradictionCue", 185f, 0.34f, 0.28f);
        }

        private void Start()
        {
            if (Application.isPlaying && ambientSource != null && ambientSource.clip != null)
            {
                ambientSource.Play();
            }
        }

        public void PlayEvidenceCue()
        {
            if (sfxSource != null && interactClip != null)
            {
                sfxSource.PlayOneShot(interactClip, sfxVolume);
            }
        }

        public void PlayContradictionCue()
        {
            if (sfxSource != null && contradictionClip != null)
            {
                sfxSource.PlayOneShot(contradictionClip, sfxVolume);
            }
        }

        private static AudioClip BuildAmbientClip(CaseSoundscapeProfile preset)
        {
            const int sampleRate = 22050;
            const int seconds = 4;
            int total = sampleRate * seconds;
            float[] data = new float[total];
            var rng = new System.Random(preset == CaseSoundscapeProfile.NorthParishBelfry ? 9803 : 9802);

            float lp = 0f;
            for (int i = 0; i < total; i++)
            {
                float t = i / (float)sampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.94f + white * 0.06f;

                if (preset == CaseSoundscapeProfile.NorthParishBelfry)
                {
                    // Hollow stone wind + subtle distant bronze tenor harmonic (110 Hz / 165 Hz)
                    float windMod = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);
                    float bellHum = 0.05f * Mathf.Sin(2f * Mathf.PI * 110f * t) * Mathf.Exp(-0.8f * (t % 4f));
                    float bellOvertone = 0.025f * Mathf.Sin(2f * Mathf.PI * 165f * t) * Mathf.Exp(-1.1f * (t % 4f));
                    data[i] = Mathf.Clamp(lp * 0.38f * windMod + bellHum + bellOvertone, -0.5f, 0.5f);
                }
                else
                {
                    // St. Jude Ward C: faint 60 Hz hospital ballast hum + damp skylight rain hiss
                    float ballast = 0.045f * Mathf.Sin(2f * Mathf.PI * 60f * t) + 0.02f * Mathf.Sin(2f * Mathf.PI * 120f * t);
                    data[i] = Mathf.Clamp(lp * 0.28f + ballast, -0.5f, 0.5f);
                }
            }

            var clip = AudioClip.Create($"Ambient_{preset}", total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildToneClip(string name, float freq, float duration, float amp)
        {
            const int sampleRate = 22050;
            int total = Mathf.Max(256, (int)(sampleRate * duration));
            float[] data = new float[total];
            for (int i = 0; i < total; i++)
            {
                float t = i / (float)sampleRate;
                float env = Mathf.Exp(-6.5f * (t / duration));
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * amp;
            }

            var clip = AudioClip.Create(name, total, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
