using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation
{
    /// <summary>
    /// Procedural spatial audio controller for the Victorian Living Room / Fireplace environment.
    /// Synthesizes 3D positional fireplace crackle (emitted from the hearth), restrained nocturnal
    /// rainy room tone, and subtle forensic interaction focus/inspect foley. Zero copyrighted files;
    /// respects UserSettingsService volumes and cleanly disposes all clips in OnDestroy.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LivingRoomAudioController : MonoBehaviour
    {
        private const int SampleRate = 22050;

        [SerializeField] private Transform fireplaceAudioAnchor;

        private AudioSource roomToneSource;
        private AudioSource fireplaceSource;
        private AudioSource sfxSource;

        private AudioClip roomToneClip;
        private AudioClip fireplaceCrackleClip;
        private AudioClip focusCueClip;
        private AudioClip inspectCueClip;

        private float masterVolume = 0.85f;
        private float musicVolume = 0.75f;
        private float sfxVolume = 0.85f;
        private bool initialized;

        public bool IsInitialized => initialized;

        public void ConfigureAnchor(Transform hearthTransform)
        {
            fireplaceAudioAnchor = hearthTransform;
        }

        public void ApplySettingsVolumes()
        {
            var s = UserSettingsService.Load();
            masterVolume = s.masterVolume;
            musicVolume = s.musicVolume;
            sfxVolume = s.sfxVolume;
            AudioListener.volume = masterVolume;
            if (roomToneSource != null) roomToneSource.volume = musicVolume * 0.30f;
            if (fireplaceSource != null) fireplaceSource.volume = sfxVolume * 0.42f;
        }

        public void PlayFocusCue()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && focusCueClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.95f, 1.06f);
                sfxSource.PlayOneShot(focusCueClip, sfxVolume * 0.18f);
            }
        }

        public void PlayInspectCue()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && inspectCueClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.96f, 1.04f);
                sfxSource.PlayOneShot(inspectCueClip, sfxVolume * 0.34f);
            }
        }

        private void Awake()
        {
            if (Application.isPlaying)
            {
                EnsureInitialized();
            }
        }

        private void OnDestroy()
        {
            if (roomToneSource != null && roomToneSource.isPlaying) roomToneSource.Stop();
            if (fireplaceSource != null && fireplaceSource.isPlaying) fireplaceSource.Stop();
            DestroyClip(ref roomToneClip);
            DestroyClip(ref fireplaceCrackleClip);
            DestroyClip(ref focusCueClip);
            DestroyClip(ref inspectCueClip);
        }

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;

            roomToneSource = gameObject.AddComponent<AudioSource>();
            roomToneSource.loop = true;
            roomToneSource.playOnAwake = false;
            roomToneSource.spatialBlend = 0f;

            GameObject hearthHost = fireplaceAudioAnchor != null ? fireplaceAudioAnchor.gameObject : gameObject;
            fireplaceSource = hearthHost.AddComponent<AudioSource>();
            fireplaceSource.loop = true;
            fireplaceSource.playOnAwake = false;
            fireplaceSource.spatialBlend = 0.85f;
            fireplaceSource.minDistance = 1.2f;
            fireplaceSource.maxDistance = 8.5f;
            fireplaceSource.rolloffMode = AudioRolloffMode.Logarithmic;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            roomToneClip = CreateVictorianRoomToneClip(8.0f);
            fireplaceCrackleClip = CreateFireplaceCrackleClip(8.0f);
            focusCueClip = CreateSimpleFoleyClip(0.055f, 420f, 199821);
            inspectCueClip = CreateSimpleFoleyClip(0.14f, 180f, 199822);

            roomToneSource.clip = roomToneClip;
            fireplaceSource.clip = fireplaceCrackleClip;
            ApplySettingsVolumes();
            roomToneSource.Play();
            fireplaceSource.Play();
        }

        private static AudioClip CreateVictorianRoomToneClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(199811);
            float lp1 = 0f, lp2 = 0f;
            float twoPi = Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 = lp1 * 0.92f + white * 0.08f;
                lp2 = lp2 * 0.992f + lp1 * 0.008f;
                float draft = 0.03f * Mathf.Sin(twoPi * 58f * t) * (0.7f + 0.3f * Mathf.Sin(twoPi * t / durationSeconds));
                samples[i] = Mathf.Clamp(lp2 * 2.1f + lp1 * 0.06f + draft, -0.75f, 0.75f);
            }

            CrossfadeLoop(samples);
            var clip = AudioClip.Create("ProceduralVictorianRoomTone", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateFireplaceCrackleClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(199842);
            float rumbleLp = 0f;
            float flameLp = 0f;
            float crackleEnv = 0f;

            for (int i = 0; i < count; i++)
            {
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                rumbleLp = rumbleLp * 0.985f + w * 0.015f;
                flameLp = flameLp * 0.91f + w * 0.09f;

                if (rng.NextDouble() > 0.9992)
                {
                    crackleEnv = (float)(0.45 + rng.NextDouble() * 0.55);
                }
                else
                {
                    crackleEnv *= 0.965f;
                }

                float pop = crackleEnv * w * 0.52f;
                samples[i] = Mathf.Clamp(rumbleLp * 2.6f + flameLp * 0.24f + pop, -0.88f, 0.88f);
            }

            CrossfadeLoop(samples);
            var clip = AudioClip.Create("ProceduralFireplaceCrackle", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateSimpleFoleyClip(float durationSeconds, float freq, int seed)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(seed);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float env = Mathf.Clamp01(u * 25f) * Mathf.Pow(1f - u, 2.8f);
                lp = lp * 0.78f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.22f;
                float tone = Mathf.Sin(2f * Mathf.PI * freq * (1f - 0.25f * u) * t) * 0.35f;
                samples[i] = Mathf.Clamp((tone + lp * 0.45f) * env * 0.6f, -0.8f, 0.8f);
            }
            var clip = AudioClip.Create("ProceduralLivingRoomFoley", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static void CrossfadeLoop(float[] samples)
        {
            int seam = Mathf.Min(samples.Length / 8, SampleRate / 4);
            for (int i = 0; i < seam; i++)
            {
                float w = i / (float)seam;
                int tail = samples.Length - seam + i;
                float blended = samples[i] * w + samples[tail] * (1f - w);
                samples[i] = blended;
                samples[tail] = blended;
            }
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
