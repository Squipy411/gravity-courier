using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public enum AudioCue
    {
        MenuSelect,
        Jump,
        DoubleJump,
        Boost,
        Landing,
        DataChip,
        MemoryLog,
        Checkpoint,
        CorePickup,
        LowTimer,
        DeliveryComplete,
        Damage,
        FallFail,
        HazardPulse,
        FinalStabilize
    }

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private readonly Dictionary<AudioCue, AudioClip> clips = new Dictionary<AudioCue, AudioClip>();
        private AudioSource source;

        public static AudioManager Ensure()
        {
            if (Instance != null)
            {
                return Instance;
            }

            var go = new GameObject("AudioManager");
            return go.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            source = gameObject.AddComponent<AudioSource>();
            BuildClips();
            ApplySettings();
        }

        public static void Play(AudioCue cue, float volume = 1f)
        {
            Ensure().PlayInternal(cue, volume);
        }

        public static void ApplySettings()
        {
            if (Instance == null || Instance.source == null)
            {
                return;
            }

            SaveManager.Load();
            Instance.source.mute = SaveManager.Data.muted;
            Instance.source.volume = SaveManager.Data.masterVolume;
        }

        private void PlayInternal(AudioCue cue, float volume)
        {
            if (!clips.TryGetValue(cue, out AudioClip clip))
            {
                return;
            }

            source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private void BuildClips()
        {
            clips[AudioCue.MenuSelect] = Tone("menu", 520f, 0.08f, 0.18f);
            clips[AudioCue.Jump] = Sweep("jump", 420f, 700f, 0.12f, 0.25f);
            clips[AudioCue.DoubleJump] = Sweep("double_jump", 650f, 950f, 0.14f, 0.24f);
            clips[AudioCue.Boost] = NoiseTone("boost", 180f, 0.18f, 0.35f);
            clips[AudioCue.Landing] = NoiseTone("land", 90f, 0.08f, 0.18f);
            clips[AudioCue.DataChip] = Sweep("chip", 900f, 1300f, 0.09f, 0.18f);
            clips[AudioCue.MemoryLog] = Sweep("memory", 420f, 980f, 0.22f, 0.2f);
            clips[AudioCue.Checkpoint] = Sweep("checkpoint", 500f, 820f, 0.16f, 0.22f);
            clips[AudioCue.CorePickup] = Sweep("core", 220f, 760f, 0.22f, 0.3f);
            clips[AudioCue.LowTimer] = Tone("low_timer", 880f, 0.09f, 0.26f);
            clips[AudioCue.DeliveryComplete] = Sweep("delivery", 580f, 1150f, 0.3f, 0.3f);
            clips[AudioCue.Damage] = NoiseTone("damage", 120f, 0.17f, 0.35f);
            clips[AudioCue.FallFail] = Sweep("fail", 280f, 80f, 0.35f, 0.28f);
            clips[AudioCue.HazardPulse] = Tone("hazard", 180f, 0.08f, 0.2f);
            clips[AudioCue.FinalStabilize] = Sweep("final", 260f, 1400f, 0.75f, 0.32f);
        }

        private static AudioClip Tone(string name, float frequency, float duration, float amplitude)
        {
            const int rate = 44100;
            int samples = Mathf.CeilToInt(rate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)rate;
                float envelope = 1f - i / (float)samples;
                data[i] = Mathf.Sin(t * frequency * Mathf.PI * 2f) * amplitude * envelope;
            }

            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip Sweep(string name, float from, float to, float duration, float amplitude)
        {
            const int rate = 44100;
            int samples = Mathf.CeilToInt(rate * duration);
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float n = i / (float)samples;
                float freq = Mathf.Lerp(from, to, n);
                phase += freq / rate;
                float envelope = Mathf.Sin(n * Mathf.PI);
                data[i] = Mathf.Sin(phase * Mathf.PI * 2f) * amplitude * envelope;
            }

            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip NoiseTone(string name, float frequency, float duration, float amplitude)
        {
            const int rate = 44100;
            int samples = Mathf.CeilToInt(rate * duration);
            float[] data = new float[samples];
            uint seed = 99u;
            for (int i = 0; i < samples; i++)
            {
                seed = seed * 1664525u + 1013904223u;
                float noise = ((seed >> 16) / 65535f) * 2f - 1f;
                float tone = Mathf.Sin(i / (float)rate * frequency * Mathf.PI * 2f);
                float envelope = 1f - i / (float)samples;
                data[i] = Mathf.Lerp(tone, noise, 0.45f) * amplitude * envelope;
            }

            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
