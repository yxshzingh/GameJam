using System;

namespace MeteorDuel.Core
{
    /// <summary>
    /// Makes the game's sounds from scratch, so the project ships no audio files
    /// and has no audio licences to track. Every clip is mono, in the range -1 to 1.
    /// </summary>
    public static class SoundSynth
    {
        public const int SampleRate = 22050;

        public static float[] Jump() => Sweep(260f, 620f, 0.14f, 0.35f);

        public static float[] Dash() => Mix(Noise(0.16f, 0.25f, 3), Sweep(700f, 180f, 0.16f, 0.2f));

        public static float[] Hurt() => Mix(Sweep(320f, 90f, 0.25f, 0.45f), Noise(0.12f, 0.3f, 5));

        public static float[] Death() => Sweep(440f, 55f, 0.8f, 0.5f);

        public static float[] Impact() => Mix(Noise(0.22f, 0.5f, 11), Sweep(120f, 40f, 0.22f, 0.5f));

        public static float[] Pickup() => Notes(0.08f, 0.35f, 660f, 880f, 1320f);

        public static float[] Shield() => Notes(0.07f, 0.35f, 900f, 600f);

        public static float[] Countdown() => Notes(0.12f, 0.35f, 440f);

        public static float[] Go() => Notes(0.3f, 0.35f, 880f);

        public static float[] Click() => Notes(0.05f, 0.25f, 520f);

        public static float[] Win() => Notes(0.13f, 0.4f, 523f, 659f, 784f, 1047f);

        /// <summary>An eight-second minor-key loop that starts and ends in silence.</summary>
        public static float[] Music()
        {
            float[] bass = { 110f, 110f, 87.3f, 87.3f, 98f, 98f, 82.4f, 82.4f };
            float[] steps = { 2f, 3f, 2.4f, 4f, 3f, 2.4f, 3f, 2f };
            const float noteSeconds = 0.125f;
            int perNote = (int)(noteSeconds * SampleRate);
            var data = new float[perNote * bass.Length * 8];
            for (int i = 0; i < data.Length; i++)
            {
                int note = i / perNote;
                float root = bass[note / 8];
                float time = (float)(i % perNote) / SampleRate;
                float fade = Envelope(i % perNote, perNote);
                float lead = Triangle(root * steps[note % 8] * time) * 0.16f;
                float low = note % 2 == 0 ? Triangle(root * time) * 0.3f : 0f;
                data[i] = (lead + low) * fade;
            }

            return data;
        }

        private static float[] Notes(float seconds, float volume, params float[] pitches)
        {
            int perNote = (int)(seconds * SampleRate);
            var data = new float[perNote * pitches.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float time = (float)(i % perNote) / SampleRate;
                data[i] = Triangle(pitches[i / perNote] * time) * volume * Envelope(i % perNote, perNote);
            }

            return data;
        }

        private static float[] Sweep(float from, float to, float seconds, float volume)
        {
            var data = new float[(int)(seconds * SampleRate)];
            float phase = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / data.Length;
                phase += (from + (to - from) * t) / SampleRate;
                data[i] = Triangle(phase) * volume * Envelope(i, data.Length);
            }

            return data;
        }

        private static float[] Noise(float seconds, float volume, int seed)
        {
            var random = new Random(seed);
            var data = new float[(int)(seconds * SampleRate)];
            float smooth = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                smooth += ((float)random.NextDouble() * 2f - 1f - smooth) * 0.35f;
                data[i] = smooth * volume * Envelope(i, data.Length);
            }

            return data;
        }

        private static float[] Mix(float[] a, float[] b)
        {
            var data = new float[Math.Max(a.Length, b.Length)];
            for (int i = 0; i < data.Length; i++)
            {
                float sum = (i < a.Length ? a[i] : 0f) + (i < b.Length ? b[i] : 0f);
                data[i] = Math.Max(-1f, Math.Min(1f, sum));
            }

            return data;
        }

        private static float Triangle(float phase)
        {
            float p = phase - (float)Math.Floor(phase);
            return 4f * Math.Abs(p - 0.5f) - 1f;
        }

        /// <summary>Short fade in, long fade out, so clips never click.</summary>
        private static float Envelope(int i, int length)
        {
            float t = (float)i / (length - 1);
            return Math.Min(1f, t * 20f) * (1f - t);
        }
    }
}
