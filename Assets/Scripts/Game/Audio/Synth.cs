using UnityEngine;

namespace Prichut.Resort.Game
{
    // Jemne zvuky generovane v kode (ziadne cudzie nahravky, ziadne licencie): sinusove tony
    // s makkym nabehom a dozvukom. Ziadne ostre ani piskave frekvencie.
    public static class Synth
    {
        public const int Rate = 44100;

        public static AudioClip Tone(string name, float seconds, float volume, params float[] notes)
        {
            int length = Mathf.CeilToInt(seconds * Rate);
            var data = new float[length];
            float step = notes.Length > 0 ? seconds / notes.Length : seconds;
            for (int n = 0; n < notes.Length; n++)
            {
                int start = Mathf.FloorToInt(n * step * Rate * 0.6f);
                for (int i = start; i < length; i++)
                {
                    float t = (i - start) / (float)Rate;
                    float env = Mathf.Min(1f, t * 60f) * Mathf.Exp(-t * 5f);
                    data[i] += volume * env * (Mathf.Sin(2f * Mathf.PI * notes[n] * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * notes[n] * t));
                }
            }

            Normalize(data, volume);
            AudioClip clip = AudioClip.Create(name, length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Pokojna hudobna plocha: pomaly striedajuce sa akordy, slucka bez stresu a bez rytmu.
        public static AudioClip Pad(float seconds)
        {
            float[][] chords =
            {
                new[] { 261.6f, 329.6f, 392.0f },
                new[] { 220.0f, 261.6f, 329.6f },
                new[] { 174.6f, 220.0f, 261.6f },
                new[] { 196.0f, 246.9f, 293.7f }
            };
            int length = Mathf.CeilToInt(seconds * Rate);
            var data = new float[length];
            float chordLength = seconds / chords.Length;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)Rate;
                int c = Mathf.Min(chords.Length - 1, (int)(t / chordLength));
                float local = t - c * chordLength;
                float env = Mathf.Clamp01(local / 1.2f) * Mathf.Clamp01((chordLength - local) / 1.2f);
                float sample = 0f;
                foreach (float f in chords[c]) sample += Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(Mathf.PI * f * t);
                data[i] = sample * env * 0.08f;
            }

            AudioClip clip = AudioClip.Create("calm-pad", length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void Normalize(float[] data, float peak)
        {
            float max = 0.0001f;
            foreach (float v in data) max = Mathf.Max(max, Mathf.Abs(v));
            float k = peak / max;
            for (int i = 0; i < data.Length; i++) data[i] *= k;
        }
    }
}
