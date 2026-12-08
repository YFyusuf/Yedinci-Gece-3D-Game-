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

        /// <summary>Başın kapı kasasına çarpması: tok, ağır bir darbe ve ardından sönen bir kulak çınlaması.</summary>
        public float[] HeadImpact()
        {
            var buf = new float[Samples(3.2f)];
            AddThump(buf, 0, 58f, 0.12f, 1f);
            AddThump(buf, 0, 140f, 0.05f, 0.5f);
            AddNoiseBurst(buf, 0, 700f, 0.05f, 0.7f);
            AddClick(buf, Samples(0.004f), 900f, 0.5f, 3f); // ahşabın tok sesi

            // Kulak çınlaması: yüksek, ince, yavaşça kaybolan bir ton.
            int start = Samples(0.15f);
            for (int i = start; i < buf.Length; i++)
            {
                float t = (i - start) / (float)Rate;
                float env = Mathf.Clamp01(t / 0.4f) * Mathf.Exp(-t / 1.1f);
                buf[i] += 0.05f * env * Mathf.Sin(2f * Mathf.PI * 5600f * t);
            }
            return Normalize(buf, 0.9f);
        }

        /// <summary>
        /// Arkada hafif, kısık gerilim: çok alçak, yavaşça nefes alan bir uğultu, hafif ortaçağ aralığı (tritone)
        /// ve uzaktan rüzgâr gibi süzülmüş hışırtı. Kesintisiz döner.
        /// </summary>
        public float[] TensionDrone(float seconds)
        {
            int loop = Samples(seconds), fade = Samples(2f);
            var buf = new float[loop + fade];
            // Döngü başa sarınca ses atlamasın: frekanslar ve dalgalanmalar süreye tam bölünsün.
            float F(float hz) => Mathf.Round(hz * seconds) / seconds;
            float a1 = F(55f), a2 = F(55.4f), tri = F(77.8f), high = F(233f);
            float lfo1 = 1f / seconds, lfo2 = 3f / seconds;

            float lp = 0f, aLp = OnePole(400f);
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float breathe = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * lfo1 * t);
                float uneasy = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * lfo2 * t + 1.3f);
                float tone = Mathf.Sin(2f * Mathf.PI * a1 * t) + 0.8f * Mathf.Sin(2f * Mathf.PI * a2 * t)
                             + 0.35f * uneasy * Mathf.Sin(2f * Mathf.PI * tri * t)
                             + 0.06f * uneasy * Mathf.Sin(2f * Mathf.PI * high * t);
                lp += aLp * (Noise() - lp);
                buf[i] = breathe * (0.5f * tone + 1.2f * lp);
            }

            var output = new float[loop];
            for (int i = 0; i < loop; i++)
            {
                float w = i < fade ? i / (float)fade : 1f;
                output[i] = buf[i] * w + (i < fade ? buf[loop + i] * (1f - w) : 0f);
            }
            return Normalize(output, 0.7f);
        }

        /// <summary>
        /// Final için sade, duygusal piyano: La minör – Fa – Do – Sol, yavaş arpejler üstünde basit bir ezgi.
        /// Kuyruğu başa eklenir; kesintisiz döner.
        /// </summary>
        public float[] FinalePiano()
        {
            const float beat = 60f / 66f;
            int[][] arps =
            {
                new[] { 45, 52, 57, 60, 64, 60, 57, 52 }, // Am
                new[] { 41, 48, 53, 57, 60, 57, 53, 48 }, // F
                new[] { 48, 55, 60, 64, 67, 64, 60, 55 }, // C
                new[] { 43, 50, 55, 59, 62, 59, 55, 50 }, // G
            };
            // (nota, vuruş sayısı) — her ölçü 4 vuruş
            (int note, float beats)[][] melody =
            {
                new[] { (76, 2f), (74, 1f), (72, 1f) },
                new[] { (72, 2f), (69, 2f) },
                new[] { (67, 1f), (72, 1f), (76, 2f) },
                new[] { (74, 4f) },
                new[] { (76, 1f), (81, 1f), (79, 2f) },
                new[] { (77, 1f), (76, 1f), (72, 2f) },
                new[] { (76, 1f), (74, 1f), (72, 2f) },
                new[] { (71, 2f), (74, 2f) },
            };

            int bars = melody.Length;
            int loop = Samples(bars * 4f * beat);
            var buf = new float[loop + Samples(4f)];

            for (int bar = 0; bar < bars; bar++)
            {
                var arp = arps[bar % arps.Length];
                for (int k = 0; k < arp.Length; k++)
                    AddPianoNote(buf, Samples((bar * 4f + k * 0.5f) * beat), arp[k], 0.22f * (k == 0 ? 1.4f : 1f), 2.6f);

                float at = bar * 4f;
                foreach (var (note, beats) in melody[bar])
                {
                    AddPianoNote(buf, Samples(at * beat), note, 0.42f, 1.2f + beats * beat);
                    at += beats;
                }
            }

            // Basit oda yankısı (geri beslemeli gecikme).
            int d1 = Samples(0.083f), d2 = Samples(0.131f);
            for (int i = d2; i < buf.Length; i++) buf[i] += 0.28f * buf[i - d1] + 0.18f * buf[i - d2];

            var output = new float[loop];
            for (int i = 0; i < buf.Length; i++) output[i % loop] += buf[i];
            return Normalize(output, 0.75f);
        }

        /// <summary>
        /// "Devam Et" sonu için ağır, hüzünlü parça: Re minör – Si bemol – Sol minör – La; yavaşça kabaran yaylı sesi
        /// üstünde seyrek piyano. Kesintisiz döner.
        /// </summary>
        public float[] SorrowPiece()
        {
            const float beat = 60f / 50f;
            int[][] chords =
            {
                new[] { 38, 50, 57, 62, 65 }, // Dm
                new[] { 34, 46, 53, 58, 62 }, // Bb
                new[] { 31, 43, 50, 55, 58 }, // Gm
                new[] { 33, 45, 52, 57, 61 }, // A
            };
            (int note, float beats)[][] melody =
            {
                new[] { (69, 2f), (65, 2f) },
                new[] { (65, 2f), (62, 2f) },
                new[] { (62, 1f), (64, 1f), (65, 2f) },
                new[] { (64, 4f) },
                new[] { (69, 1f), (72, 1f), (70, 2f) },
                new[] { (69, 2f), (65, 2f) },
                new[] { (67, 1f), (65, 1f), (64, 2f) },
                new[] { (62, 4f) },
            };

            int bars = melody.Length;
            float barSeconds = 4f * beat;
            int loop = Samples(bars * barSeconds);
            var buf = new float[loop + Samples(6f)];

            for (int bar = 0; bar < bars; bar++)
            {
                var chord = chords[bar % chords.Length];
                int start = Samples(bar * barSeconds);
                for (int k = 0; k < chord.Length; k++)
                    AddPad(buf, start, chord[k], k == 0 ? 0.16f : 0.1f, barSeconds + 1.5f);

                // Seyrek piyano: ölçü başında bas, yarısında akorun bir notası.
                AddPianoNote(buf, start, chord[1], 0.2f, 3f);
                AddPianoNote(buf, start + Samples(2f * beat), chord[3], 0.12f, 2.5f);

                float at = bar * 4f;
                foreach (var (note, beats) in melody[bar])
                {
                    AddPianoNote(buf, Samples(at * beat), note, 0.32f, 1.6f + beats * beat);
                    at += beats;
                }
            }

            int d1 = Samples(0.11f), d2 = Samples(0.173f), d3 = Samples(0.29f);
            for (int i = d3; i < buf.Length; i++) buf[i] += 0.3f * buf[i - d1] + 0.2f * buf[i - d2] + 0.12f * buf[i - d3];

            var output = new float[loop];
            for (int i = 0; i < buf.Length; i++) output[i % loop] += buf[i];
            return Normalize(output, 0.75f);
        }

        // Yaylı gibi yumuşak zemin sesi: yavaş giriş ve çıkış, hafif titreşim, iki yakın ses (koro etkisi).
        static void AddPad(float[] buf, int start, int midi, float amp, float seconds)
        {
            float f = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
            int len = Samples(seconds);
            float attack = Mathf.Min(1.6f, seconds * 0.4f), release = 1.5f;
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Clamp01(t / attack) * Mathf.Clamp01((seconds - t) / release);
                float vib = 1f + 0.003f * Mathf.Sin(2f * Mathf.PI * 5f * t);
                float v = Mathf.Sin(2f * Mathf.PI * f * vib * t) + 0.8f * Mathf.Sin(2f * Mathf.PI * f * 1.004f * t)
                          + 0.25f * Mathf.Sin(2f * Mathf.PI * f * 2f * t);
                buf[start + i] += amp * env * v;
            }
        }

        // Yumuşak piyano tonu: birkaç harmonik, hızlı vuruş, üst harmonikler daha çabuk söner.
        static void AddPianoNote(float[] buf, int start, int midi, float amp, float decay)
        {
            float f = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
            int len = Samples(decay * 2.5f);
            for (int i = 0; i < len && start + i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                float attack = Mathf.Clamp01(t / 0.006f);
                float v = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t / decay)
                          + 0.45f * Mathf.Sin(2f * Mathf.PI * f * 2.002f * t) * Mathf.Exp(-t / (decay * 0.5f))
                          + 0.2f * Mathf.Sin(2f * Mathf.PI * f * 3.005f * t) * Mathf.Exp(-t / (decay * 0.3f))
                          + 0.08f * Mathf.Sin(2f * Mathf.PI * f * 4.01f * t) * Mathf.Exp(-t / (decay * 0.2f));
                buf[start + i] += amp * attack * v;
            }
        }

        /// <summary>Lastik fren cızırtısı, ardından çarpma (6. bölüm: kavşak).</summary>
        public float[] BrakeAndCrash()
        {
            float screech = 1.1f;
            var buf = new float[Samples(screech + 2.2f)];
            var bp = Biquad.BandPass(2600f, 6f);
            for (int i = 0; i < Samples(screech); i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Clamp01(t / 0.08f) * (0.6f + 0.4f * t / screech);
                float f = 2300f + 300f * Mathf.Sin(2f * Mathf.PI * 7f * t) - 250f * t;
                float tone = Mathf.Sin(2f * Mathf.PI * f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * f * 1.5f * t) * 0.2f;
                buf[i] += env * (0.35f * tone + 0.6f * bp.Process(Noise()));
            }
            int hit = Samples(screech);
            AddThump(buf, hit, 55f, 0.18f, 1.2f);
            AddThump(buf, hit, 120f, 0.08f, 0.7f);
            AddNoiseBurst(buf, hit, 2500f, 0.12f, 1f);
            for (int k = 0; k < 14; k++) // dağılan cam ve metal
                AddPing(buf, hit + Samples(Range(0.01f, 0.5f)), Range(2500f, 6500f), Range(0.02f, 0.08f), Range(0.05f, 0.15f));
            FadeOut(buf, 0.6f);
            return Normalize(buf, 0.95f);
        }

        /// <summary>Kalın cam kırılması (4. bölüm: cam kapı).</summary>
        public float[] GlassBreak()
        {
            var buf = new float[Samples(2.2f)];
            AddThump(buf, 0, 70f, 0.1f, 0.8f);
            AddNoiseBurst(buf, 0, 5000f, 0.08f, 0.8f);
            for (int k = 0; k < 22; k++)
                AddPing(buf, Samples(Range(0f, 0.9f)), Range(2800f, 7500f), Range(0.02f, 0.1f), Range(0.05f, 0.2f));
            FadeOut(buf, 0.5f);
            return Normalize(buf, 0.9f);
        }

        /// <summary>Ahşap bir sandalyenin devrilip yere düşmesi: kısa bir sürtünme, iki tok vuruş.</summary>
        public float[] ChairTip()
        {
            var buf = new float[Samples(1.2f)];
            AddNoiseBurst(buf, 0, 900f, 0.06f, 0.25f);
            int first = Samples(0.18f);
            AddThump(buf, first, 95f, 0.07f, 0.9f);
            AddClick(buf, first, 700f, 0.7f, 4f);
            int second = Samples(0.34f);
            AddThump(buf, second, 120f, 0.05f, 0.5f);
            AddClick(buf, second, 950f, 0.45f, 4f);
            AddClick(buf, Samples(0.45f), 1200f, 0.2f, 4f);
            return Normalize(buf, 0.8f);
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
