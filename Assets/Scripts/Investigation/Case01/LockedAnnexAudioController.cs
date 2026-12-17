using System;
using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation.Case01
{
    /// <summary>
    /// Procedural zero-copyright atmospheric and foley audio controller for Investigation_01_LockedAnnex.
    /// Synthesizes basement rain/steam-pipe ambience, heavy oak door unbolt + creak, evidence pickup chime,
    /// document rustle, and deduction synthesis chord. Disposes all buffers cleanly in OnDestroy().
    /// </summary>
    public sealed class LockedAnnexAudioController : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource ambienceSource;
        private AudioSource sfxSource;

        private AudioClip ambienceClip;
        private AudioClip doorUnboltClip;
        private AudioClip evidenceDiscoverClip;
        private AudioClip deductionUnlockClip;
        private AudioClip paperInspectClip;

        private float masterVolume = 0.85f;
        private float musicVolume = 0.75f;
        private float sfxVolume = 0.85f;
        private bool initialized;

        public bool IsInitialized => initialized;

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void Start()
        {
            ApplySettings();
            if (Application.isPlaying && ambienceSource != null && ambienceClip != null && !ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }
        }

        private void OnDestroy()
        {
            if (ambienceSource != null) ambienceSource.Stop();
            if (sfxSource != null) sfxSource.Stop();

            DisposeClip(ref ambienceClip);
            DisposeClip(ref doorUnboltClip);
            DisposeClip(ref evidenceDiscoverClip);
            DisposeClip(ref deductionUnlockClip);
            DisposeClip(ref paperInspectClip);
        }

        public void ApplySettings(string settingsPathOverride = null)
        {
            var s = UserSettingsService.Load(settingsPathOverride);
            masterVolume = Mathf.Clamp01(s.masterVolume);
            musicVolume = Mathf.Clamp01(s.musicVolume);
            sfxVolume = Mathf.Clamp01(s.sfxVolume);
            if (ambienceSource != null)
            {
                ambienceSource.volume = masterVolume * musicVolume * 0.28f;
            }
        }

        public void InitializeIfNeeded()
        {
            if (initialized) return;

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            ambienceClip = BuildBasementAmbience(4.5f);
            doorUnboltClip = BuildDoorUnboltClip(0.55f);
            evidenceDiscoverClip = BuildEvidenceCueClip(0.42f);
            deductionUnlockClip = BuildDeductionChordClip(0.75f);
            paperInspectClip = BuildPaperCueClip(0.20f);

            ambienceSource.clip = ambienceClip;
            initialized = true;
        }

        public void PlayDoorUnbolt() => PlayOneShot(doorUnboltClip, 0.72f);
        public void PlayEvidenceDiscover() => PlayOneShot(evidenceDiscoverClip, 0.62f);
        public void PlayDeductionUnlock() => PlayOneShot(deductionUnlockClip, 0.70f);
        public void PlayPaperInspect() => PlayOneShot(paperInspectClip, 0.48f);

        private void PlayOneShot(AudioClip clip, float gain)
        {
            InitializeIfNeeded();
            if (!Application.isPlaying || sfxSource == null || clip == null) return;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(masterVolume * sfxVolume * gain));
        }

        private static AudioClip BuildBasementAmbience(float seconds)
        {
            int n = Mathf.RoundToInt(SampleRate * seconds);
            float[] d = new float[n];
            var rng = new System.Random(199814);
            float lp1 = 0f, lp2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SampleRate;
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 += 0.035f * (w - lp1);
                lp2 += 0.012f * (lp1 - lp2);
                // Warm steam pipe hiss + distant basement fluorescent 60Hz/180Hz drone
                float hum = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.08f + Mathf.Sin(2f * Mathf.PI * 180f * t) * 0.025f;
                float hiss = lp1 * 0.16f + lp2 * 0.95f;
                d[i] = Mathf.Clamp((hiss + hum) * 0.42f, -0.95f, 0.95f);
            }
            int fade = Math.Min(2205, n / 8);
            for (int i = 0; i < fade; i++)
            {
                float w = (float)i / fade;
                d[n - fade + i] = Mathf.Lerp(d[n - fade + i], d[i], w);
            }
            return MakeClip("LA_Ambience_SubBasement", d);
        }

        private static AudioClip BuildDoorUnboltClip(float seconds)
        {
            int n = Mathf.RoundToInt(SampleRate * seconds);
            float[] d = new float[n];
            var rng = new System.Random(199815);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SampleRate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float bolt = Mathf.Exp(-t * 28f) * (Mathf.Sin(2f * Mathf.PI * 260f * t) * 0.6f + noise * 0.3f);
                float creak = t > 0.14f ? Mathf.Exp(-(t - 0.14f) * 5.2f) * Mathf.Sin(2f * Mathf.PI * (145f + (t - 0.14f) * 90f) * t) * 0.35f : 0f;
                d[i] = Mathf.Clamp((bolt + creak) * 0.78f, -0.95f, 0.95f);
            }
            return MakeClip("LA_SFX_DoorUnbolt", d);
        }

        private static AudioClip BuildEvidenceCueClip(float seconds)
        {
            int n = Mathf.RoundToInt(SampleRate * seconds);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 6.5f) * Mathf.Clamp01(t / 0.015f);
                float tone = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.45f + Mathf.Sin(2f * Mathf.PI * 329.6f * t) * 0.35f;
                d[i] = Mathf.Clamp(tone * env * 0.55f, -0.95f, 0.95f);
            }
            return MakeClip("LA_SFX_EvidenceDiscover", d);
        }

        private static AudioClip BuildDeductionChordClip(float seconds)
        {
            int n = Mathf.RoundToInt(SampleRate * seconds);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 3.8f) * Mathf.Clamp01(t / 0.025f);
                float chord = Mathf.Sin(2f * Mathf.PI * 196f * t) * 0.38f
                    + Mathf.Sin(2f * Mathf.PI * 233.08f * t) * 0.30f
                    + Mathf.Sin(2f * Mathf.PI * 293.66f * t) * 0.26f;
                d[i] = Mathf.Clamp(chord * env * 0.62f, -0.95f, 0.95f);
            }
            return MakeClip("LA_SFX_DeductionUnlock", d);
        }

        private static AudioClip BuildPaperCueClip(float seconds)
        {
            int n = Mathf.RoundToInt(SampleRate * seconds);
            float[] d = new float[n];
            var rng = new System.Random(199816);
            float prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float norm = (float)i / n;
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                float hp = w - prev * 0.78f;
                prev = w;
                d[i] = Mathf.Clamp(hp * Mathf.Sin(norm * Mathf.PI) * 0.36f, -0.95f, 0.95f);
            }
            return MakeClip("LA_SFX_PaperInspect", d);
        }

        private static AudioClip MakeClip(string name, float[] samples)
        {
            var c = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            c.SetData(samples, 0);
            c.hideFlags = HideFlags.HideAndDontSave;
            return c;
        }

        private static void DisposeClip(ref AudioClip clip)
        {
            if (clip == null) return;
            if (Application.isPlaying) Destroy(clip);
            else DestroyImmediate(clip);
            clip = null;
        }
    }
}
