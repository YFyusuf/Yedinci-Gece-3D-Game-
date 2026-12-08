using System;
using System.IO;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Geçici sesleri matematikle üretir (yağmur, gök gürültüsü, gıcırtı...). Hiçbir dosya indirilmez.
    /// Gerçek ses kayıtları bulununca bunların yerine geçer; sadece prototip içindir.
    /// </summary>
    public sealed class SoundSynth
    {
        public const int Rate = 44100;
        readonly System.Random rng;

        public SoundSynth(int seed) => rng = new System.Random(seed);

        float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);
        float Range(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        static int Samples(float seconds) => Mathf.CeilToInt(seconds * Rate);
        static float OnePole(float cutoffHz) => 1f - Mathf.Exp(-2f * Mathf.PI * cutoffHz / Rate);

        // ---------------- sesler ----------------

        /// <summary>Kesintisiz döngü: hışırtı + çatıdaki uğultu + tek tek damlalar.</summary>
        public float[] Rain(float seconds)
        {
            int loop = Samples(seconds), fade = Samples(1f);
            var buf = new float[loop + fade];

            float lpHi = 0f, lpLo = 0f, brown = 0f, roof = 0f;
            float aHi = OnePole(5000f), aLo = OnePole(350f), aRoof = OnePole(180f);
            for (int i = 0; i < buf.Length; i++)
            {
                float n = Noise();
                lpHi += aHi * (n - lpHi);
                lpLo += aLo * (n - lpLo);
                brown = brown * 0.995f + n * 0.05f;
                roof += aRoof * (brown - roof);
                float t = i / (float)Rate;
                float swell = 1f + 0.15f * Mathf.Sin(2f * Mathf.PI * 0.11f * t) + 0.08f * Mathf.Sin(2f * Mathf.PI * 0.37f * t);
                buf[i] = (lpHi - lpLo) * 0.5f * swell + roof * 1.5f;
            }

            int drops = (int)(buf.Length / (float)Rate * 140f);
            for (int d = 0; d < drops; d++)
                AddPing(buf, rng.Next(buf.Length), Range(1500f, 5200f), Range(0.004f, 0.014f), Range(0.03f, 0.18f));

            var output = new float[loop];
            for (int i = 0; i < loop; i++)
            {
                float w = i < fade ? i / (float)fade : 1f;
                output[i] = buf[i] * w + (i < fade ? buf[loop + i] * (1f - w) : 0f);
            }
            return Normalize(output, 0.8f);
        }

        /// <summary>Çatırtı + uzun, dalgalanan gürleme.</summary>
        public float[] Thunder(float seconds)
        {
            var buf = new float[Samples(seconds)];
            float brown = 0f, rumble = 0f, crack = 0f;
            float aRumble = OnePole(140f), aCrack = OnePole(2500f);
            float crackAt = Range(0.05f, 0.3f);

            var swellTimes = new float[4];
            var swellWidths = new float[4];
            for (int s = 0; s < 4; s++)
            {
                swellTimes[s] = Range(0.2f, seconds * 0.5f);
                swellWidths[s] = Range(0.4f, 1.2f);
            }

            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float n = Noise();
                brown = brown * 0.996f + n * 0.06f;
                rumble += aRumble * (brown - rumble);
                crack += aCrack * (n - crack);

                float env = 0f;
                for (int s = 0; s < 4; s++)
                {
                    float x = (t - swellTimes[s]) / swellWidths[s];
                    env += Mathf.Exp(-x * x);
                }
                env *= Mathf.Exp(-t / (seconds * 0.45f)) * Mathf.Clamp01(t / 0.08f);

                float ct = t - crackAt;
                float crackEnv = ct < 0f ? 0f : Mathf.Exp(-ct / 0.35f) * Mathf.Clamp01(ct / 0.01f);
                buf[i] = rumble * env * 3f + crack * crackEnv * 0.8f;
            }
            FadeOut(buf, 0.5f);
            return Normalize(buf, 0.95f);
        }

        /// <summary>Menteşe gıcırtısı: kısa, yumuşak, titrek perdeli sürtünme. Tiz kısmı süzülür.</summary>
        public float[] Creak(float seconds, float basePitch)
        {
            var buf = new float[Samples(seconds)];
            var bp1 = Biquad.BandPass(Range(650f, 800f), 4f);
            var bp2 = Biquad.BandPass(Range(1300f, 1500f), 5f);
            float lp = 0f, aLp = OnePole(1800f);
            float phase = 0f;
            float p1 = Range(0f, 6f);

            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float f = basePitch * (1f + 0.18f * Mathf.Sin(2f * Mathf.PI * 2.2f * t + p1));
                f *= 1f + 0.03f * Noise();

                float impulse = 0f;
                phase += f / Rate;
                if (phase >= 1f)
                {
                    phase -= 1f;
                    impulse = Range(0.6f, 1f);
                }

                // yavaşça başlar, ortada tepe yapar, yumuşakça söner
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / seconds));
                env *= env;
                float x = impulse + Noise() * 0.01f;
                float y = bp1.Process(x) + 0.25f * bp2.Process(x);
                lp += aLp * (y - lp);
                buf[i] = lp * env;
            }
            return Normalize(buf, 0.5f);
        }

        /// <summary>Kapanan kapının gümlemesi + mandal tıkı. Önünde kısa bir gıcırtı olabilir.</summary>
        public float[] DoorClose(float creakSeconds, float basePitch)
        {
            var creak = creakSeconds > 0f ? Creak(creakSeconds, basePitch) : new float[0];
            var buf = new float[creak.Length + Samples(0.6f)];
            for (int i = 0; i < creak.Length; i++) buf[i] = creak[i] * 0.6f;

            int at = creak.Length;
            AddThump(buf, at, 75f, 0.09f, 1f);
            AddNoiseBurst(buf, at, 900f, 0.06f, 0.6f);
            AddClick(buf, at + Samples(0.03f), 3200f, 0.45f);
            return Normalize(buf, 0.9f);
        }

        /// <summary>Kilitli kapı kolunun takırtısı.</summary>
        public float[] LockedRattle()
        {
            var buf = new float[Samples(0.5f)];
            float t = 0f;
            for (int k = 0; k < 3; k++)
            {
                AddClick(buf, Samples(t), Range(2600f, 4200f), Range(0.4f, 0.7f));
                AddThump(buf, Samples(t), 140f, 0.03f, 0.3f);
                t += Range(0.09f, 0.15f);
            }
            return Normalize(buf, 0.8f);
        }

        /// <summary>Yumuşak ahşap kayma sesi (çekmece / sürgülü pencere) ve sonunda hafif dayanma tıkı.</summary>
        public float[] Slide(float seconds, float bodyHz, float endHit)
        {
            var buf = new float[Samples(seconds + 0.15f)];
            var body = Biquad.BandPass(bodyHz, 2f);
            float grain = 0f, aGrain = OnePole(25f);
            float lp = 0f, aLp = OnePole(bodyHz * 1.8f);
            int length = Samples(seconds);
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)Rate;
                grain += aGrain * (Mathf.Abs(Noise()) - grain);
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / seconds));
                lp += aLp * (body.Process(Noise()) - lp);
                buf[i] = lp * (0.6f + 0.8f * grain) * env;
            }
            AddThump(buf, length, 110f, 0.04f, endHit * 0.5f);
            return Normalize(buf, 0.45f);
        }

        /// <summary>İskarpin adımı: sert topuk "tak"ı, ardından daha hafif taban vuruşu (parke zemin).</summary>
        public float[] Footstep()
        {
            var buf = new float[Samples(0.25f)];
            // topuk: sert, kısa, tiz bir tak + parkenin tok cevabı
            AddClick(buf, 0, Range(1900f, 2500f), 0.9f, 4f);
            AddNoiseBurst(buf, 0, 4500f, 0.008f, 0.35f);
            AddThump(buf, 0, Range(170f, 210f), 0.018f, 0.5f);
            // taban: biraz sonra, daha yumuşak
            int sole = Samples(Range(0.07f, 0.1f));
            AddClick(buf, sole, Range(1300f, 1700f), 0.35f, 3f);
            AddNoiseBurst(buf, sole, 2500f, 0.012f, 0.2f);
            return Normalize(buf, 0.7f);
        }

        /// <summary>Saat tik-takı.</summary>
        public float[] Tick(float pitchHz)
        {
            var buf = new float[Samples(0.08f)];
            AddClick(buf, 0, pitchHz, 1f);
            return Normalize(buf, 0.6f);
        }

        // ---------------- yapı taşları ----------------

        void AddPing(float[] buf, int start, float freq, float decay, float amp)
        {
            int len = Samples(decay * 5f);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                buf[start + i] += amp * Mathf.Sin(2f * Mathf.PI * freq * t * (1f - 0.3f * t / (decay * 5f))) * Mathf.Exp(-t / decay);
            }
        }

        static void AddThump(float[] buf, int start, float freq, float decay, float amp)
        {
            int len = Samples(decay * 6f);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float f = freq * (1f + 0.6f * Mathf.Exp(-t / 0.01f)); // vuruşta hafif perde düşüşü
                buf[start + i] += amp * Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t / decay);
            }
        }

        void AddNoiseBurst(float[] buf, int start, float cutoff, float decay, float amp)
        {
            float lp = 0f, a = OnePole(cutoff);
            int len = Samples(decay * 6f);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                lp += a * (Noise() - lp);
                buf[start + i] += amp * 3f * lp * Mathf.Exp(-t / decay);
            }
        }

        void AddClick(float[] buf, int start, float freq, float amp, float q = 10f)
        {
            var bp = Biquad.BandPass(freq, q);
            int len = Samples(0.06f);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float x = i < Samples(0.003f) ? Noise() : 0f;
                buf[start + i] += amp * 6f * bp.Process(x);
            }
        }

        static void FadeOut(float[] buf, float seconds)
        {
            int len = Mathf.Min(buf.Length, Samples(seconds));
            for (int i = 0; i < len; i++) buf[buf.Length - 1 - i] *= i / (float)len;
        }

        static float[] Normalize(float[] buf, float peak)
        {
            float max = 1e-6f;
            foreach (var s in buf) max = Mathf.Max(max, Mathf.Abs(s));
            float k = peak / max;
            for (int i = 0; i < buf.Length; i++) buf[i] *= k;
            return buf;
        }

        // ---------------- dosya ----------------

        /// <summary>16-bit mono WAV olarak yazar.</summary>
        public static void WriteWav(string path, float[] samples)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var w = new BinaryWriter(File.Create(path)))
            {
                int dataBytes = samples.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + dataBytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);      // PCM
                w.Write((short)1);      // mono
                w.Write(Rate);
                w.Write(Rate * 2);      // byte rate
                w.Write((short)2);      // block align
                w.Write((short)16);     // bit
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(dataBytes);
                foreach (var s in samples) w.Write((short)(Mathf.Clamp(s, -1f, 1f) * short.MaxValue));
            }
        }

        /// <summary>Rezonans filtresi (RBJ band-pass, tepe kazancı 1).</summary>
        sealed class Biquad
        {
            readonly float b0, b2, a1, a2;
            float x1, x2, y1, y2;

            Biquad(float b0, float b2, float a1, float a2)
            {
                this.b0 = b0; this.b2 = b2; this.a1 = a1; this.a2 = a2;
            }

            public static Biquad BandPass(float freq, float q)
            {
                float w0 = 2f * Mathf.PI * freq / Rate;
                float alpha = Mathf.Sin(w0) / (2f * q);
                float a0 = 1f + alpha;
                return new Biquad(alpha / a0, -alpha / a0, -2f * Mathf.Cos(w0) / a0, (1f - alpha) / a0);
            }

            public float Process(float x)
            {
                float y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x;
                y2 = y1; y1 = y;
                return y;
            }
        }
    }
}
