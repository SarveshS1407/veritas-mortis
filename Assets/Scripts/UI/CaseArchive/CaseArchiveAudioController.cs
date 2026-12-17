using System;
using UnityEngine;
using VeritasMortis.Persistence;

namespace VeritasMortis.UI.CaseArchive
{
    /// <summary>
    /// Procedural, zero-copyright audio synthesizer for the 3D Case Archive environment.
    /// Generates realistic foley SFX (steel filing drawer slide, heavy manila folder thud,
    /// crisp archival paper turn, glossy photo flick, locked brass latch rattle, rubber stamp thump)
    /// and a restrained late-night county records vault ambience bed.
    /// Respects UserSettingsService volumes and cleanly disposes all generated AudioClips in OnDestroy().
    /// </summary>
    public sealed class CaseArchiveAudioController : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource ambienceSource;
        private AudioSource sfxSource;

        private AudioClip ambienceClip;
        private AudioClip drawerOpenClip;
        private AudioClip drawerCloseClip;
        private AudioClip folderThudClip;
        private AudioClip pageTurnClip;
        private AudioClip photoFlickClip;
        private AudioClip lockedRattleClip;
        private AudioClip stampConfirmClip;

        private float masterVolume = 0.8f;
        private float ambienceVolume = 0.7f;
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
            DisposeClip(ref drawerOpenClip);
            DisposeClip(ref drawerCloseClip);
            DisposeClip(ref folderThudClip);
            DisposeClip(ref pageTurnClip);
            DisposeClip(ref photoFlickClip);
            DisposeClip(ref lockedRattleClip);
            DisposeClip(ref stampConfirmClip);
        }

        /// <summary>Reloads audio gain preferences from UserSettingsService.</summary>
        public void ApplySettings(string settingsPathOverride = null)
        {
            var settings = UserSettingsService.Load(settingsPathOverride);
            masterVolume = Mathf.Clamp01(settings.masterVolume);
            ambienceVolume = Mathf.Clamp01(settings.musicVolume);
            sfxVolume = Mathf.Clamp01(settings.sfxVolume);

            if (ambienceSource != null)
            {
                ambienceSource.volume = masterVolume * ambienceVolume * 0.24f;
            }
        }

        public void PlayDrawerSlide(bool opening)
        {
            PlaySfx(opening ? drawerOpenClip : drawerCloseClip, 0.58f, opening ? 1.0f : 0.94f);
        }

        public void PlayFolderThud()
        {
            PlaySfx(folderThudClip, 0.62f, 1.0f);
        }

        public void PlayPageTurn()
        {
            PlaySfx(pageTurnClip, 0.52f, 1.03f);
        }

        public void PlayPhotoFlick()
        {
            PlaySfx(photoFlickClip, 0.48f, 1.06f);
        }

        public void PlayLockedRattle()
        {
            PlaySfx(lockedRattleClip, 0.66f, 0.96f);
        }

        public void PlayStampConfirm()
        {
            PlaySfx(stampConfirmClip, 0.72f, 1.0f);
        }

        /// <summary>Synthesizes all procedural archive audio buffers once.</summary>
        public void InitializeIfNeeded()
        {
            if (initialized)
            {
                return;
            }

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            ambienceClip = BuildArchiveRoomAmbience(4.0f);
            drawerOpenClip = BuildDrawerSlideClip(0.46f, opening: true);
            drawerCloseClip = BuildDrawerSlideClip(0.38f, opening: false);
            folderThudClip = BuildFolderThudClip(0.22f);
            pageTurnClip = BuildPaperRustleClip(0.24f, bright: false);
            photoFlickClip = BuildPaperRustleClip(0.16f, bright: true);
            lockedRattleClip = BuildLockedLatchClip(0.28f);
            stampConfirmClip = BuildStampConfirmClip(0.36f);

            ambienceSource.clip = ambienceClip;
            initialized = true;
        }

        private void PlaySfx(AudioClip clip, float gain, float pitch)
        {
            InitializeIfNeeded();
            if (!Application.isPlaying || sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(masterVolume * sfxVolume * gain));
        }

        private static AudioClip BuildArchiveRoomAmbience(float seconds)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(4098);
            float lp1 = 0f;
            float lp2 = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                // Muffled rain on high clerestory glass + deep courthouse HVAC hum (60 Hz + 120 Hz)
                lp1 += 0.045f * (white - lp1);
                lp2 += 0.014f * (lp1 - lp2);
                float hum = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.07f + Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.03f;
                float swell = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * (t / seconds));
                data[i] = Mathf.Clamp((lp2 * 1.15f + hum) * swell * 0.45f, -0.95f, 0.95f);
            }

            // Crossfade loop ends seamlessly
            int fade = Math.Min(2205, count / 8);
            for (int i = 0; i < fade; i++)
            {
                float w = (float)i / fade;
                data[count - fade + i] = Mathf.Lerp(data[count - fade + i], data[i], w);
            }

            return CreateClip("CA_Ambience_VaultRain", data);
        }

        private static AudioClip BuildDrawerSlideClip(float seconds, bool opening)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(opening ? 4101 : 4102);
            float bp = 0f;
            float prev = 0f;

            for (int i = 0; i < count; i++)
            {
                float norm = (float)i / count;
                float t = (float)i / SampleRate;
                float env = Mathf.Sin(norm * Mathf.PI);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                // Metallic ball-bearing scrape resonance
                bp = bp * 0.82f + (noise - prev) * 0.25f;
                prev = noise;
                float metalTone = Mathf.Sin(2f * Mathf.PI * (opening ? 210f + norm * 90f : 280f - norm * 110f) * t) * 0.14f;
                // End-stop mechanical clunk
                float clunk = 0f;
                if (!opening && norm > 0.82f)
                {
                    float cn = (norm - 0.82f) / 0.18f;
                    clunk = Mathf.Exp(-cn * 14f) * Mathf.Sin(2f * Mathf.PI * 95f * t) * 0.72f;
                }
                else if (opening && norm < 0.12f)
                {
                    float cn = norm / 0.12f;
                    clunk = Mathf.Exp(-cn * 12f) * Mathf.Sin(2f * Mathf.PI * 460f * t) * 0.35f;
                }

                data[i] = Mathf.Clamp((bp * 0.55f + metalTone) * env + clunk, -0.95f, 0.95f);
            }

            return CreateClip(opening ? "CA_SFX_DrawerOpen" : "CA_SFX_DrawerClose", data);
        }

        private static AudioClip BuildFolderThudClip(float seconds)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(4103);
            float lp = 0f;

            for (int i = 0; i < count; i++)
            {
                float norm = (float)i / count;
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-norm * 14f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp += 0.12f * (noise - lp);
                float body = Mathf.Sin(2f * Mathf.PI * (125f - norm * 55f) * t) * 0.65f;
                data[i] = Mathf.Clamp((body + lp * 0.75f) * env, -0.95f, 0.95f);
            }

            return CreateClip("CA_SFX_FolderThud", data);
        }

        private static AudioClip BuildPaperRustleClip(float seconds, bool bright)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(bright ? 4105 : 4104);
            float prev = 0f;

            for (int i = 0; i < count; i++)
            {
                float norm = (float)i / count;
                float env = Mathf.Pow(Mathf.Sin(norm * Mathf.PI), 0.75f) * Mathf.Exp(-norm * (bright ? 4.5f : 2.2f));
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float hp = noise - prev * (bright ? 0.88f : 0.72f);
                prev = noise;
                data[i] = Mathf.Clamp(hp * env * (bright ? 0.42f : 0.36f), -0.95f, 0.95f);
            }

            return CreateClip(bright ? "CA_SFX_PhotoFlick" : "CA_SFX_PageTurn", data);
        }

        private static AudioClip BuildLockedLatchClip(float seconds)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(4106);

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                // Double brass rattle impulse at t=0.0s and t=0.11s
                float e1 = Mathf.Exp(-t * 36f);
                float e2 = t > 0.11f ? Mathf.Exp(-(t - 0.11f) * 32f) : 0f;
                float metallic = (Mathf.Sin(2f * Mathf.PI * 390f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 840f * t) * 0.3f + n * 0.25f);
                data[i] = Mathf.Clamp(metallic * (e1 + e2 * 0.85f) * 0.72f, -0.95f, 0.95f);
            }

            return CreateClip("CA_SFX_LockedRattle", data);
        }

        private static AudioClip BuildStampConfirmClip(float seconds)
        {
            int count = Mathf.RoundToInt(SampleRate * seconds);
            float[] data = new float[count];
            var rng = new System.Random(4107);
            float lp = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp += 0.15f * (n - lp);
                float thump = Mathf.Exp(-t * 20f) * Mathf.Sin(2f * Mathf.PI * 88f * t) * 0.85f;
                float click = Mathf.Exp(-t * 48f) * lp * 0.65f;
                float brassTail = Mathf.Exp(-t * 7.5f) * Mathf.Sin(2f * Mathf.PI * 246f * t) * 0.16f;
                data[i] = Mathf.Clamp(thump + click + brassTail, -0.95f, 0.95f);
            }

            return CreateClip("CA_SFX_StampConfirm", data);
        }

        private static AudioClip CreateClip(string clipName, float[] samples)
        {
            var clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            clip.hideFlags = HideFlags.HideAndDontSave;
            return clip;
        }

        private static void DisposeClip(ref AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(clip);
            }
            else
            {
                DestroyImmediate(clip);
            }

            clip = null;
        }
    }
}
