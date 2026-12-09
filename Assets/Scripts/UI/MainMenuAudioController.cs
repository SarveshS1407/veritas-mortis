using UnityEngine;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Procedural gothic-horror main menu audio controller providing a low-frequency atmospheric drone,
    /// subtle rain/thunder ambience, and restrained hover, selection, and transition cues with zero external assets.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuAudioController : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource ambienceSource;
        private AudioSource sfxSource;
        private AudioClip ambienceClip;
        private AudioClip hoverClip;
        private AudioClip selectClip;
        private AudioClip transitionClip;

        private float masterVolume = 0.85f;
        private float musicVolume = 0.75f;
        private float sfxVolume = 0.85f;
        private bool initialized;

        private void Awake()
        {
            if (Application.isPlaying)
            {
                EnsureInitialized();
            }
        }

        private void OnDestroy()
        {
            DestroyClip(ref ambienceClip);
            DestroyClip(ref hoverClip);
            DestroyClip(ref selectClip);
            DestroyClip(ref transitionClip);
        }

        public void ApplyVolumes(float master, float music, float sfx)
        {
            masterVolume = Mathf.Clamp01(master);
            musicVolume = Mathf.Clamp01(music);
            sfxVolume = Mathf.Clamp01(sfx);
            AudioListener.volume = masterVolume;

            if (ambienceSource != null)
            {
                ambienceSource.volume = musicVolume * 0.42f;
            }
        }

        public void PlayHover()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && hoverClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.95f, 1.04f);
                sfxSource.PlayOneShot(hoverClip, sfxVolume * 0.24f);
            }
        }

        public void PlaySelect()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && selectClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = 1f;
                sfxSource.PlayOneShot(selectClip, sfxVolume * 0.48f);
            }
        }

        public void PlayTransition()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && transitionClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = 1f;
                sfxSource.PlayOneShot(transitionClip, sfxVolume * 0.32f);
            }
        }

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;

            if (FindObjectOfType<AudioListener>() == null)
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    cam.gameObject.AddComponent<AudioListener>();
                }
                else
                {
                    gameObject.AddComponent<AudioListener>();
                }
            }

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            ambienceClip = CreateAmbienceClip(4.0f);
            hoverClip = CreateHoverClip(0.055f);
            selectClip = CreateSelectClip(0.14f);
            transitionClip = CreateTransitionClip(0.22f);

            ambienceSource.clip = ambienceClip;
            ApplyVolumes(masterVolume, musicVolume, sfxVolume);
            ambienceSource.Play();
        }

        private static AudioClip CreateAmbienceClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(1998);
            float lpRain = 0f;
            float lpRumble = 0f;
            float twoPi = Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float phase = i / (float)count;
                // Seamless low-frequency dark gothic drone (55 Hz + 82.5 Hz + subtle 110.25 Hz)
                float drone =
                    0.34f * Mathf.Sin(twoPi * 55f * t) +
                    0.22f * Mathf.Sin(twoPi * 82.5f * t + 0.7f) +
                    0.10f * Mathf.Sin(twoPi * 110f * t + 1.9f);
                drone *= 0.85f + 0.15f * Mathf.Sin(twoPi * phase);

                // Filtered soft rain hiss + distant low thunder rumble
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpRain = lpRain * 0.86f + white * 0.14f;
                lpRumble = lpRumble * 0.992f + white * 0.008f;
                float swell = 0.5f + 0.5f * Mathf.Sin(twoPi * phase - 1.2f);
                samples[i] = Mathf.Clamp((drone * 0.42f) + (lpRain * 0.16f) + (lpRumble * 1.4f * swell), -0.95f, 0.95f);
            }

            var clip = AudioClip.Create("ProceduralGothicAmbience", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateHoverClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(404);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count;
                float env = Mathf.Pow(1f - u, 3.2f) * Mathf.Clamp01(u * 16f);
                float tone = Mathf.Sin(2f * Mathf.PI * (190f - 45f * u) * (i / (float)SampleRate));
                lp = lp * 0.78f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.22f;
                samples[i] = (tone * 0.55f + lp * 0.45f) * env * 0.5f;
            }
            var clip = AudioClip.Create("ProceduralHoverTick", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateSelectClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(719);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float env = Mathf.Pow(1f - u, 2.2f) * Mathf.Clamp01(u * 28f);
                float thud = Mathf.Sin(2f * Mathf.PI * (96f - 44f * u) * t);
                lp = lp * 0.85f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.15f;
                samples[i] = (thud * 0.75f + lp * 0.35f) * env * 0.75f;
            }
            var clip = AudioClip.Create("ProceduralSelectThud", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateTransitionClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(908);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count;
                float env = Mathf.Sin(Mathf.PI * u);
                lp = lp * 0.90f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.10f;
                float low = Mathf.Sin(2f * Mathf.PI * (72f + 22f * u) * (i / (float)SampleRate));
                samples[i] = (lp * 0.65f + low * 0.35f) * env * 0.55f;
            }
            var clip = AudioClip.Create("ProceduralTransition", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static void DestroyClip(ref AudioClip clip)
        {
            if (clip != null)
            {
                Destroy(clip);
                clip = null;
            }
        }
    }
}
