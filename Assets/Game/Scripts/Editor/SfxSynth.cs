using System;
using System.IO;
using Sunny.Audio;
using UnityEditor;
using UnityEngine;

namespace Sunny.EditorTools
{
    /// <summary>
    /// Generates the game's sound effects (retro square/triangle/noise synthesis) and writes them as WAV files,
    /// so the game has a consistent chiptune palette that matches the pixel art.
    /// </summary>
    public static class SfxSynth
    {
        public const string Folder = "Assets/Audio/Sfx/";
        const int Rate = 22050;

        [MenuItem("Tools/Sunny/Generate Sound Effects")]
        public static void WriteAll()
        {
            Directory.CreateDirectory(Folder);
            foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
                WriteWav(Folder + id + ".wav", Generate(id, Rate), Rate);
            AssetDatabase.Refresh();
        }

        public static string PathFor(SfxId id) => Folder + id + ".wav";

        // ------------------------------------------------------------------ recipes

        public static float[] Generate(SfxId id, int rate)
        {
            var b = new Builder(rate, 7 + (int)id * 31);
            switch (id)
            {
                case SfxId.Jump: b.Tone(Wave.Square, 0.13f, 320, 640, 0.35f, 0.25f, 0.005f); break;
                case SfxId.Land: b.Noise(0.07f, 0.25f, 0.002f, 1800); break;
                case SfxId.Dash: b.Noise(0.2f, 0.35f, 0.02f, 4000, 700); b.At(0).Tone(Wave.Square, 0.12f, 220, 120, 0.12f, 0.5f); break;
                case SfxId.Stomp: b.Tone(Wave.Square, 0.12f, 520, 160, 0.4f, 0.5f); b.At(0).Noise(0.08f, 0.3f, 0.001f, 3000); break;
                case SfxId.EnemyDie: b.Noise(0.22f, 0.4f, 0.002f, 2500, 400); b.At(0).Tone(Wave.Square, 0.2f, 400, 90, 0.25f, 0.5f); break;
                case SfxId.Hurt: b.Tone(Wave.Square, 0.28f, 520, 140, 0.45f, 0.5f, 0.002f, 18f); break;
                case SfxId.Death:
                    foreach (var f in new[] { 660f, 520f, 400f, 300f, 220f }) b.Tone(Wave.Square, 0.11f, f, f * 0.94f, 0.38f, 0.5f);
                    break;
                case SfxId.Gem: b.Tone(Wave.Square, 0.05f, 988, 988, 0.3f, 0.25f); b.Tone(Wave.Square, 0.12f, 1319, 1319, 0.3f, 0.25f); break;
                case SfxId.Star:
                    foreach (var f in new[] { 1047f, 1319f, 1568f, 2093f, 2637f }) b.Tone(Wave.Triangle, 0.07f, f, f, 0.5f, 0.5f);
                    b.Tone(Wave.Triangle, 0.3f, 2093, 2093, 0.4f, 0.5f, 0.002f, 9f);
                    break;
                case SfxId.Cherry: b.Tone(Wave.Triangle, 0.22f, 520, 1040, 0.5f, 0.5f); break;
                case SfxId.PowerUp:
                    for (int i = 0; i < 8; i++) { float f = 330f * Mathf.Pow(1.122f, i * 2); b.Tone(Wave.Square, 0.05f, f, f, 0.3f, 0.25f); }
                    break;
                case SfxId.Fireball: b.Noise(0.18f, 0.25f, 0.005f, 5000, 1200); b.At(0).Tone(Wave.Square, 0.16f, 900, 300, 0.2f, 0.5f); break;
                case SfxId.FireHit: b.Noise(0.16f, 0.35f, 0.001f, 3000, 600); break;
                case SfxId.CrateBreak: b.Noise(0.22f, 0.45f, 0.001f, 2200, 500); b.At(0).Tone(Wave.Square, 0.1f, 180, 90, 0.3f, 0.5f); break;
                case SfxId.Checkpoint:
                    b.Tone(Wave.Triangle, 0.12f, 784, 784, 0.45f, 0.5f);
                    b.Tone(Wave.Triangle, 0.35f, 1047, 1047, 0.45f, 0.5f, 0.002f, 7f);
                    break;
                case SfxId.EnemyShot: b.Tone(Wave.Square, 0.09f, 700, 380, 0.3f, 0.5f); break;
                case SfxId.UiMove: b.Tone(Wave.Square, 0.04f, 880, 880, 0.22f, 0.25f); break;
                case SfxId.UiSelect: b.Tone(Wave.Square, 0.05f, 660, 660, 0.3f, 0.25f); b.Tone(Wave.Square, 0.08f, 990, 990, 0.3f, 0.25f); break;
                case SfxId.UiBack: b.Tone(Wave.Square, 0.09f, 620, 380, 0.28f, 0.25f); break;
                case SfxId.Tally: b.Tone(Wave.Triangle, 0.035f, 1400, 1400, 0.35f, 0.5f); break;
                case SfxId.Respawn: b.Tone(Wave.Triangle, 0.3f, 300, 900, 0.45f, 0.5f, 0.01f); break;
                case SfxId.Win:
                    foreach (var f in new[] { 523f, 659f, 784f }) b.Tone(Wave.Square, 0.1f, f, f, 0.32f, 0.25f);
                    b.Tone(Wave.Square, 0.4f, 1047, 1047, 0.35f, 0.25f, 0.002f, 6f);
                    break;
            }
            return b.Finish();
        }

        enum Wave { Square, Triangle }

        sealed class Builder
        {
            readonly int rate;
            readonly System.Random rng;
            float[] buf = new float[0];
            int cursor;
            int writeAt = -1;

            public Builder(int rate, int seed) { this.rate = rate; rng = new System.Random(seed); }

            /// <summary>The next sound starts at this time (seconds) instead of after the previous one.</summary>
            public Builder At(float seconds) { writeAt = (int)(seconds * rate); return this; }

            int Begin(int length)
            {
                int start = writeAt >= 0 ? writeAt : cursor;
                writeAt = -1;
                if (start + length > buf.Length) Array.Resize(ref buf, start + length);
                cursor = Mathf.Max(cursor, start + length);
                return start;
            }

            static float Env(float t, float dur, float attack)
            {
                if (t < attack) return t / attack;
                float k = (t - attack) / Mathf.Max(1e-4f, dur - attack);
                return Mathf.Clamp01(1f - k) * Mathf.Clamp01(1f - k);
            }

            public Builder Tone(Wave wave, float dur, float f0, float f1, float vol, float duty, float attack = 0.003f, float vibrato = 0f)
            {
                int n = (int)(dur * rate);
                int start = Begin(n);
                double phase = 0;
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)rate;
                    float f = Mathf.Lerp(f0, f1, i / (float)n);
                    if (vibrato > 0f) f *= 1f + 0.03f * Mathf.Sin(t * vibrato * Mathf.PI * 2f);
                    phase += f / rate;
                    float p = (float)(phase - Math.Floor(phase));
                    float s = wave == Wave.Square ? (p < duty ? 1f : -1f) : (p < 0.5f ? 4f * p - 1f : 3f - 4f * p);
                    buf[start + i] += s * vol * Env(t, dur, attack);
                }
                return this;
            }

            /// <summary>Noise through a sweeping one-pole low-pass (cutoff Hz from c0 to c1).</summary>
            public Builder Noise(float dur, float vol, float attack, float c0, float c1 = -1f)
            {
                if (c1 < 0f) c1 = c0;
                int n = (int)(dur * rate);
                int start = Begin(n);
                float y = 0f;
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)rate;
                    float cutoff = Mathf.Lerp(c0, c1, i / (float)n);
                    float a = 1f - Mathf.Exp(-2f * Mathf.PI * cutoff / rate);
                    float x = (float)(rng.NextDouble() * 2.0 - 1.0);
                    y += a * (x - y);
                    buf[start + i] += y * vol * 2.2f * Env(t, dur, attack);
                }
                return this;
            }

            public float[] Finish()
            {
                float peak = 0f;
                foreach (var s in buf) peak = Mathf.Max(peak, Mathf.Abs(s));
                float gain = peak > 0f ? 0.8f / peak : 1f;
                for (int i = 0; i < buf.Length; i++) buf[i] *= gain;
                // Short fade-out to avoid clicks.
                int fade = Mathf.Min(buf.Length, rate / 200);
                for (int i = 0; i < fade; i++) buf[buf.Length - 1 - i] *= i / (float)fade;
                return buf;
            }
        }

        // ------------------------------------------------------------------ wav

        static void WriteWav(string path, float[] samples, int rate)
        {
            using (var fs = new FileStream(path, FileMode.Create))
            using (var w = new BinaryWriter(fs))
            {
                int bytes = samples.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + bytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(rate);
                w.Write(rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(bytes);
                foreach (var s in samples) w.Write((short)(Mathf.Clamp(s, -1f, 1f) * short.MaxValue));
            }
        }
    }
}
