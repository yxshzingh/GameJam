using System;
using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Plays sound effects and music. Creates itself on first use.</summary>
    public sealed class GameAudio : MonoBehaviour
    {
        private const string MutedKey = "Muted";

        private static GameAudio instance;

        private readonly Dictionary<Func<float[]>, AudioClip> clips =
            new Dictionary<Func<float[]>, AudioClip>();

        private AudioSource effects;
        private AudioSource music;

        public static bool Muted => PlayerPrefs.GetInt(MutedKey, 0) == 1;

        public static void Play(Func<float[]> sound, float volume = 1f)
        {
            GameAudio audio = Get();
            audio.effects.PlayOneShot(audio.Clip(sound), volume);
        }

        public static void StartMusic()
        {
            GameAudio audio = Get();
            if (audio.music.isPlaying) return;
            audio.music.clip = audio.Clip(SoundSynth.Music);
            audio.music.Play();
        }

        public static void ToggleMute()
        {
            PlayerPrefs.SetInt(MutedKey, Muted ? 0 : 1);
            PlayerPrefs.Save();
            AudioListener.volume = Muted ? 0f : 1f;
        }

        private static GameAudio Get()
        {
            if (instance != null) return instance;

            var holder = new GameObject("Game Audio");
            DontDestroyOnLoad(holder);
            instance = holder.AddComponent<GameAudio>();
            instance.effects = holder.AddComponent<AudioSource>();
            instance.effects.playOnAwake = false;
            instance.music = holder.AddComponent<AudioSource>();
            instance.music.playOnAwake = false;
            instance.music.loop = true;
            instance.music.volume = 0.25f;
            AudioListener.volume = Muted ? 0f : 1f;
            return instance;
        }

        private AudioClip Clip(Func<float[]> sound)
        {
            if (clips.TryGetValue(sound, out AudioClip clip) && clip != null) return clip;

            float[] samples = sound();
            clip = AudioClip.Create("Generated sound", samples.Length, 1, SoundSynth.SampleRate, false);
            clip.SetData(samples, 0);
            clips[sound] = clip;
            return clip;
        }
    }
}
