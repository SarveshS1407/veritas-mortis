using UnityEngine;

namespace VeritasMortis.UI
{
    /// <summary>
    /// Procedural psychological-noir main menu audio controller providing a 12-second seamless rainy-night
    /// ambience, subtle 60Hz banker's lamp hum & mechanical desk clock layer, restrained archival UI foley,
    /// page-turn rustle transitions, title reveal chord, electrical buzz, and rolling distant thunder.
    /// Zero external copyrighted audio assets required.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuAudioController : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource ambienceSource;
        private AudioSource lampClockSource;
        private AudioSource sfxSource;

        private AudioClip ambienceClip;
        private AudioClip lampClockClip;
        private AudioClip hoverClip;
        private AudioClip selectClip;
        private AudioClip transitionClip;
        private AudioClip thunderClip;
        private AudioClip revealStingClip;
        private AudioClip lampBuzzClip;
        private AudioClip bloodDripClip;
        private AudioClip staticGlitchClip;

        private float masterVolume = 0.85f;
        private float musicVolume = 0.75f;
        private float sfxVolume = 0.85f;
        private float fadeEnvelope;
        private bool fadingOut;
        private bool initialized;

        private void Awake()
        {
            if (Application.isPlaying)
            {
                EnsureInitialized();
            }
        }

        private void Update()
        {
            if (!Application.isPlaying || !initialized)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            if (fadingOut)
            {
                fadeEnvelope = Mathf.MoveTowards(fadeEnvelope, 0f, dt * 2.8f);
                ApplyLoopVolumes();
                if (fadeEnvelope <= 0.001f)
                {
                    StopLoops();
                }
            }
            else if (fadeEnvelope < 1f)
            {
                fadeEnvelope = Mathf.MoveTowards(fadeEnvelope, 1f, dt * 0.85f);
                ApplyLoopVolumes();
            }
        }

        private void OnDisable()
        {
            StopLoops();
        }

        private void OnDestroy()
        {
            StopLoops();
            DestroyClip(ref ambienceClip);
            DestroyClip(ref lampClockClip);
            DestroyClip(ref hoverClip);
            DestroyClip(ref selectClip);
            DestroyClip(ref transitionClip);
            DestroyClip(ref thunderClip);
            DestroyClip(ref revealStingClip);
            DestroyClip(ref lampBuzzClip);
            DestroyClip(ref bloodDripClip);
            DestroyClip(ref staticGlitchClip);
        }

        public void ApplyVolumes(float master, float music, float sfx)
        {
            masterVolume = Mathf.Clamp01(master);
            musicVolume = Mathf.Clamp01(music);
            sfxVolume = Mathf.Clamp01(sfx);
            AudioListener.volume = masterVolume;
            ApplyLoopVolumes();
        }

        /// <summary>Smoothly fades out ambient loops when departing the Main Menu scene.</summary>
        public void FadeOutForSceneExit()
        {
            fadingOut = true;
        }

        public void PlayHover()
        {
            if (!Application.isPlaying || fadingOut) return;
            EnsureInitialized();
            if (sfxSource != null && hoverClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.96f, 1.05f);
                sfxSource.PlayOneShot(hoverClip, sfxVolume * 0.22f);
            }
        }

        public void PlaySelect()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && selectClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.97f, 1.02f);
                sfxSource.PlayOneShot(selectClip, sfxVolume * 0.44f);
            }
        }

        public void PlayTransition()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && transitionClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.95f, 1.06f);
                sfxSource.PlayOneShot(transitionClip, sfxVolume * 0.34f);
            }
        }

        public void PlayDistantThunder()
        {
            if (!Application.isPlaying || fadingOut) return;
            EnsureInitialized();
            if (sfxSource != null && thunderClip != null && musicVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.86f, 1.02f);
                sfxSource.PlayOneShot(thunderClip, musicVolume * 0.30f);
            }
        }

        public void PlayRevealSting()
        {
            if (!Application.isPlaying) return;
            EnsureInitialized();
            if (sfxSource != null && revealStingClip != null && musicVolume > 0.001f)
            {
                sfxSource.pitch = 1f;
                sfxSource.PlayOneShot(revealStingClip, musicVolume * 0.32f);
            }
        }

        public void PlayLampBuzz()
        {
            if (!Application.isPlaying || fadingOut) return;
            EnsureInitialized();
            if (sfxSource != null && lampBuzzClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.94f, 1.06f);
                sfxSource.PlayOneShot(lampBuzzClip, sfxVolume * 0.16f);
            }
        }

        public void PlayBloodDrip()
        {
            if (!Application.isPlaying || fadingOut) return;
            EnsureInitialized();
            if (sfxSource != null && bloodDripClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.86f, 1.14f);
                sfxSource.PlayOneShot(bloodDripClip, sfxVolume * 0.19f);
            }
        }

        public void PlayStaticGlitch()
        {
            if (!Application.isPlaying || fadingOut) return;
            EnsureInitialized();
            if (sfxSource != null && staticGlitchClip != null && sfxVolume > 0.001f)
            {
                sfxSource.pitch = Random.Range(0.92f, 1.10f);
                sfxSource.PlayOneShot(staticGlitchClip, sfxVolume * 0.14f);
            }
        }

        private void ApplyLoopVolumes()
        {
            if (ambienceSource != null)
            {
                ambienceSource.volume = musicVolume * 0.40f * fadeEnvelope;
            }
            if (lampClockSource != null)
            {
                lampClockSource.volume = sfxVolume * 0.20f * fadeEnvelope;
            }
        }

        private void StopLoops()
        {
            if (ambienceSource != null && ambienceSource.isPlaying) ambienceSource.Stop();
            if (lampClockSource != null && lampClockSource.isPlaying) lampClockSource.Stop();
        }

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;

            if (FindObjectOfType<AudioListener>() == null)
            {
                var cam = Camera.main;
                if (cam != null) cam.gameObject.AddComponent<AudioListener>();
                else gameObject.AddComponent<AudioListener>();
            }

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
            ambienceSource.spatialBlend = 0f;

            lampClockSource = gameObject.AddComponent<AudioSource>();
            lampClockSource.loop = true;
            lampClockSource.playOnAwake = false;
            lampClockSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            ambienceClip = CreateRainRoomAmbienceClip(12.0f);
            lampClockClip = CreateLampClockLayerClip(4.0f);
            hoverClip = CreateHoverClip(0.048f);
            selectClip = CreateSelectClip(0.15f);
            transitionClip = CreatePaperTurnClip(0.26f);
            thunderClip = CreateThunderClip(2.45f);
            revealStingClip = CreateRevealStingClip(2.15f);
            lampBuzzClip = CreateLampBuzzClip(0.18f);
            bloodDripClip = CreateBloodDripClip(0.13f);
            staticGlitchClip = CreateStaticGlitchClip(0.085f);

            ambienceSource.clip = ambienceClip;
            lampClockSource.clip = lampClockClip;
            fadeEnvelope = 0.05f;
            fadingOut = false;
            ApplyVolumes(masterVolume, musicVolume, sfxVolume);
            ambienceSource.Play();
            lampClockSource.Play();
        }

        private static AudioClip CreateRainRoomAmbienceClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(19981114);
            float lpRainHi = 0f;
            float lpRainLo = 0f;
            float lpRoom = 0f;
            float twoPi = Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float phase = i / (float)count;

                // Restrained noir room resonance (D2 73.42 Hz + A2 110 Hz gentle breathing pad)
                float pad =
                    0.22f * Mathf.Sin(twoPi * 73.42f * t) +
                    0.13f * Mathf.Sin(twoPi * 110.0f * t + 0.8f) +
                    0.06f * Mathf.Sin(twoPi * 146.83f * t + 1.9f);
                float breath = 0.72f + 0.28f * Mathf.Sin(twoPi * phase);

                // Layered rain on window glass (soft steady curtain + muffled low exterior wash)
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpRainHi = lpRainHi * 0.76f + white * 0.24f;
                lpRainLo = lpRainLo * 0.94f + lpRainHi * 0.06f;
                lpRoom = lpRoom * 0.994f + white * 0.006f;

                // Occasional soft raindrop tap on glass
                float drop = (rng.NextDouble() > 0.9988) ? ((float)(rng.NextDouble() * 0.14 - 0.07)) : 0f;
                float rainSwell = 0.84f + 0.16f * Mathf.Sin(twoPi * phase * 2f + 0.6f);

                float val = (pad * breath * 0.34f) + (lpRainHi * 0.09f + lpRainLo * 0.38f + drop) * rainSwell + (lpRoom * 1.15f);
                samples[i] = Mathf.Clamp(val, -0.92f, 0.92f);
            }

            // Seamless crossfade across loop seam (first/last 0.25s)
            int seam = Mathf.Min(count / 8, SampleRate / 4);
            for (int i = 0; i < seam; i++)
            {
                float w = i / (float)seam;
                int tail = count - seam + i;
                float blended = samples[i] * w + samples[tail] * (1f - w);
                samples[i] = blended;
                samples[tail] = blended;
            }

            var clip = AudioClip.Create("ProceduralNoirRainAmbience", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateLampClockLayerClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            float twoPi = Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                // Soft 60Hz tungsten desk lamp ballast hum
                float hum = 0.045f * Mathf.Sin(twoPi * 60f * t) + 0.018f * Mathf.Sin(twoPi * 120f * t + 0.4f);

                // Authentic alternating mechanical clock tick / tock (1 Hz)
                int secIdx = Mathf.FloorToInt(t);
                float secFrac = t - secIdx;
                float tickFreq = (secIdx % 2 == 0) ? 1820f : 1540f;
                float tickEnv = secFrac < 0.016f ? Mathf.Exp(-secFrac * 260f) : 0f;
                float tick = tickEnv * Mathf.Sin(twoPi * tickFreq * secFrac) * 0.18f;

                samples[i] = Mathf.Clamp(hum + tick, -0.85f, 0.85f);
            }

            var clip = AudioClip.Create("ProceduralLampAndClock", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateHoverClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(4041998);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float env = Mathf.Pow(1f - u, 3.6f) * Mathf.Clamp01(u * 22f);
                // Restrained tactile index-card brush & muted brass micro-click
                float click = Mathf.Sin(2f * Mathf.PI * (260f - 70f * u) * t) * 0.30f;
                lp = lp * 0.80f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.20f;
                samples[i] = (click + lp * 0.42f) * env * 0.38f;
            }
            var clip = AudioClip.Create("ProceduralArchivalHover", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateSelectClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(7191998);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float env = Mathf.Pow(1f - u, 2.3f) * Mathf.Clamp01(u * 32f);
                float thump = Mathf.Sin(2f * Mathf.PI * (96f - 42f * u) * t) * 0.72f;
                float latch = (u < 0.12f) ? Mathf.Sin(2f * Mathf.PI * 640f * t) * (1f - u / 0.12f) * 0.18f : 0f;
                lp = lp * 0.86f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.14f;
                samples[i] = (thump + latch + lp * 0.26f) * env * 0.64f;
            }
            var clip = AudioClip.Create("ProceduralArchivalSelect", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreatePaperTurnClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(9081998);
            float lp = 0f;
            float hpPrev = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count;
                // Double-creased crisp dossier leaf turn envelope
                float env = Mathf.Sin(Mathf.PI * u) * (0.65f + 0.35f * Mathf.Sin(Mathf.PI * 3f * u));
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.65f + w * 0.35f;
                float band = lp - hpPrev * 0.82f;
                hpPrev = lp;
                samples[i] = Mathf.Clamp(band * env * 0.72f, -0.85f, 0.85f);
            }
            var clip = AudioClip.Create("ProceduralPaperTurn", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateThunderClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(199803);
            float lp1 = 0f, lp2 = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float roll = 0.75f + 0.25f * Mathf.Sin(u * Mathf.PI * 5f);
                float env = Mathf.Clamp01(u * 7f) * Mathf.Pow(1f - u, 1.65f) * roll;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 = lp1 * 0.968f + white * 0.032f;
                lp2 = lp2 * 0.988f + lp1 * 0.012f;
                float sub = Mathf.Sin(2f * Mathf.PI * (38f - 12f * u) * t) * 0.28f;
                samples[i] = Mathf.Clamp((lp2 * 4.8f + sub) * env, -0.9f, 0.9f);
            }
            var clip = AudioClip.Create("ProceduralDistantThunder", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateRevealStingClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            float twoPi = Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                // Slow warm D-minor noir cello/piano bloom
                float env = Mathf.Clamp01(u * 4.2f) * Mathf.Pow(1f - u, 1.45f);
                float tone =
                    0.42f * Mathf.Sin(twoPi * 73.42f * t) +
                    0.26f * Mathf.Sin(twoPi * 110.0f * t) +
                    0.16f * Mathf.Sin(twoPi * 174.61f * t) +
                    0.08f * Mathf.Sin(twoPi * 220.0f * t);
                samples[i] = Mathf.Clamp(tone * env * 0.62f, -0.85f, 0.85f);
            }
            var clip = AudioClip.Create("ProceduralNoirRevealChord", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateLampBuzzClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(6060);
            float twoPi = Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                float env = Mathf.Sin(Mathf.PI * u);
                float buzz = Mathf.Sin(twoPi * 120f * t) * 0.4f + Mathf.Sin(twoPi * 240f * t) * 0.25f;
                float crackle = (rng.NextDouble() > 0.94) ? (float)(rng.NextDouble() * 0.6 - 0.3) : 0f;
                samples[i] = Mathf.Clamp((buzz + crackle) * env * 0.5f, -0.8f, 0.8f);
            }
            var clip = AudioClip.Create("ProceduralLampBallastBuzz", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateBloodDripClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(199809);
            float lp = 0f;
            float twoPi = Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = i / (float)count;
                // Viscous liquid droplet pitch-up resonance ("bloop" + muffled wet impact)
                float freq = 320f + 680f * Mathf.Pow(u, 1.4f);
                float env = Mathf.Clamp01(u * 38f) * Mathf.Exp(-u * 6.5f);
                float plop = Mathf.Sin(twoPi * freq * t) * 0.62f;
                lp = lp * 0.82f + (float)(rng.NextDouble() * 2.0 - 1.0) * 0.18f;
                samples[i] = Mathf.Clamp((plop + lp * 0.25f) * env * 0.65f, -0.8f, 0.8f);
            }
            var clip = AudioClip.Create("ProceduralWetBloodDrip", count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateStaticGlitchClip(float durationSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            var samples = new float[count];
            var rng = new System.Random(199877);
            float hpPrev = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count;
                float env = Mathf.Sin(Mathf.PI * u);
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                float hp = w - hpPrev * 0.88f;
                hpPrev = w;
                float pulse = (rng.NextDouble() > 0.72) ? 1f : 0.25f;
                samples[i] = Mathf.Clamp(hp * pulse * env * 0.55f, -0.75f, 0.75f);
            }
            var clip = AudioClip.Create("ProceduralStaticGlitch", count, 1, SampleRate, false);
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
