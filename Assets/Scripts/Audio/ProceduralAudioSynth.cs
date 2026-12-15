using UnityEngine;

namespace MonoPath
{
    public static class ProceduralAudioSynth
    {
        public static AudioClip CreateNukeRumble(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(1945);
            float lp1 = 0f, lp2 = 0f, phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float env = Mathf.Clamp01(p * 18f) * Mathf.Pow(1f - p, 1.35f);
                float subFreq = Mathf.Lerp(58f, 26f, p);
                phase += 2f * Mathf.PI * subFreq / sr;
                float sub = Mathf.Sin(phase) * 0.55f;

                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 = lp1 * 0.91f + n * 0.09f;
                lp2 = lp2 * 0.94f + lp1 * 0.06f;
                data[i] = (float)System.Math.Tanh((sub + lp2 * 3.2f) * 1.3f) * env * amp;
            }
            var clip = AudioClip.Create("NukeRumble", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateWarmAmbientPad(float duration)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            float[] freqs = { 73.42f, 110.00f, 146.83f, 220.00f, 261.63f, 329.63f };
            float[] weights = { 0.35f, 0.25f, 0.18f, 0.12f, 0.06f, 0.04f };
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float lfo = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * t / duration);
                float shimmer = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 2f * t / duration);
                float sum = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float mod = k >= 3 ? shimmer : lfo;
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[k] * t) * weights[k] * mod;
                }
                data[i] = sum * 0.32f;
            }
            var clip = AudioClip.Create("WarmAmbient", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateMudFootstep(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(409);
            float lp = 0f, squelchPhase = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float t = (float)i / sr;

                float suctionEnv = Mathf.Sin(Mathf.Clamp01(p * 3.5f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 1.4f);
                float thump = Mathf.Sin(2f * Mathf.PI * (85f - p * 35f) * t) * Mathf.Pow(1f - p, 2.2f);

                float squelchFreq = Mathf.Lerp(650f, 240f, Mathf.Sqrt(p));
                squelchPhase += 2f * Mathf.PI * squelchFreq / sr;
                float squelch = Mathf.Sin(squelchPhase) * Mathf.Sin(p * Mathf.PI) * 0.55f;

                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.84f + n * 0.16f;

                float popDist = Mathf.Abs(p - 0.72f) * 14f;
                float releasePop = Mathf.Exp(-popDist * popDist) * Mathf.Sin(2f * Mathf.PI * 310f * t) * 0.45f;

                data[i] = (thump * 0.35f + squelch * 0.45f + lp * 0.65f + releasePop) * suctionEnv * amp;
            }
            var clip = AudioClip.Create("MudFootstep", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateWindScream(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(777);
            float phase = 0f;
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float p = (float)i / len;

                float vib = Mathf.Sin(2f * Mathf.PI * 11f * t) * 14f;
                float f0 = Mathf.Lerp(430f, 310f, p * p) + vib;
                phase += 2f * Mathf.PI * f0 / sr;

                float vocal = Mathf.Sin(phase) * 0.45f
                            + Mathf.Sin(phase * 2f) * 0.30f
                            + Mathf.Sin(phase * 3f) * 0.18f
                            + Mathf.Sin(phase * 5f) * 0.08f;

                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.78f + n * 0.22f;

                float env = Mathf.Clamp01(p * 10f) * Mathf.Pow(1f - p, 1.15f);
                data[i] = (float)System.Math.Tanh((vocal + lp * 0.25f) * 1.4f) * env * amp;
            }
            var clip = AudioClip.Create("WindScream", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateJumpWhoosh(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(211);
            float lp = 0f, hpPrev = 0f;
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float attack = Mathf.Clamp01(p * 8f);
                float env = attack * Mathf.Pow(1f - p, 1.35f);

                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.78f + n * 0.22f;
                float air = lp - hpPrev * 0.90f;
                hpPrev = lp;

                float freq = Mathf.Lerp(140f, 260f, Mathf.Sqrt(p));
                phase += 2f * Mathf.PI * freq / sr;
                float pushTone = Mathf.Sin(phase) * Mathf.Pow(1f - p, 2.2f);

                data[i] = (air * 0.62f + pushTone * 0.38f) * env * amp;
            }
            var clip = AudioClip.Create("JumpWhoosh", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateSwimStroke(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(307);
            float lp1 = 0f, lp2 = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float t = (float)i / sr;
                float env = Mathf.Sin(p * Mathf.PI) * Mathf.Pow(1f - p * 0.4f, 1.2f);
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 = lp1 * 0.86f + n * 0.14f;
                lp2 = lp2 * 0.92f + lp1 * 0.08f;
                float swirl = Mathf.Sin(2f * Mathf.PI * (160f - p * 70f) * t) * 0.18f;
                data[i] = (lp2 * 2.4f + swirl) * env * amp;
            }
            var clip = AudioClip.Create("SwimStroke", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateDubstepDrop(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(360);
            float lp = 0f;
            float phaseSub = 0f;
            float phaseWob = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float p = (float)i / len;

                float hit = 0f;
                if (t < 0.08f)
                {
                    float hp = t / 0.08f;
                    float click = Mathf.Sin(2f * Mathf.PI * 1850f * t) * Mathf.Exp(-hp * 12f);
                    float stab = (Mathf.Sin(2f * Mathf.PI * 220f * t) + Mathf.Sin(2f * Mathf.PI * 330f * t) * 0.7f) * (1f - hp);
                    hit = click * 0.65f + stab * 0.45f;
                }

                float subFreq = Mathf.Lerp(95f, 36f, Mathf.Clamp01(p * 1.4f));
                phaseSub += 2f * Mathf.PI * subFreq / sr;
                float sub = Mathf.Sin(phaseSub) * 0.55f;

                float lfoRate = (t < 0.85f) ? 4.5f : (t < 1.45f ? 9.0f : 6.0f);
                float lfo = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * lfoRate * t);
                float carrierFreq = (t < 0.75f) ? 55f : (t < 1.35f ? 73.42f : 49f);
                phaseWob += 2f * Mathf.PI * carrierFreq / sr;
                float saw = 2f * ((phaseWob / (2f * Mathf.PI)) % 1f) - 1f;
                float mod = saw * (0.35f + 0.65f * lfo);
                float cutoff = 0.12f + 0.72f * lfo * lfo;
                lp = lp * (1f - cutoff) + mod * cutoff;
                float growl = (float)System.Math.Tanh(lp * 2.8f) * 0.55f;

                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float snareEnv = Mathf.Exp(-Mathf.Abs(t - 0.45f) * 28f) + Mathf.Exp(-Mathf.Abs(t - 1.15f) * 28f);
                float snare = noise * Mathf.Clamp01(snareEnv) * 0.35f;

                float masterEnv = (1f - Mathf.Pow(p, 3.5f));
                data[i] = Mathf.Clamp((hit + sub + growl + snare) * masterEnv * amp, -0.98f, 0.98f);
            }
            var clip = AudioClip.Create("DubstepDrop", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateSweep(float f0, float f1, float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float freq = Mathf.Lerp(f0, f1, p * p);
                phase += 2f * Mathf.PI * freq / sr;
                float env = Mathf.Sin(p * Mathf.PI) * (1f - p * 0.4f);
                data[i] = Mathf.Sin(phase) * env * amp;
            }
            var clip = AudioClip.Create("Sweep", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateFilteredThud(float duration, float amp, float baseFreq)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(42);
            float prev = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float env = (1f - p) * (1f - p);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = prev * 0.8f + noise * 0.2f;
                float thud = Mathf.Sin(2f * Mathf.PI * baseFreq * (1f - p * 0.5f) * ((float)i / sr));
                data[i] = (prev * 0.45f + thud * 0.55f) * env * amp;
            }
            var clip = AudioClip.Create("Thud", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateFilteredNoiseLoop(float duration, float amp, float smooth)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(17);
            float prev = 0f;
            for (int i = 0; i < len; i++)
            {
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = prev * smooth + n * (1f - smooth);
                float lfo = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * ((float)i / len));
                data[i] = prev * amp * lfo;
            }
            var clip = AudioClip.Create("FilteredLoop", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateWaterSplash(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            var rng = new System.Random(99);
            float prev = 0f;
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float t = (float)i / sr;
                float env = Mathf.Sin(Mathf.Min(1f, p * 6f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 1.8f);
                float n = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = prev * 0.75f + n * 0.25f;
                float bubble = Mathf.Sin(2f * Mathf.PI * (340f - p * 210f) * t) * 0.35f;
                data[i] = (prev * 0.75f + bubble) * env * amp;
            }
            var clip = AudioClip.Create("WaterSplash", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateMetallicClick(float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                float t = (float)i / sr;
                float env = Mathf.Pow(1f - p, 2f);
                float s = Mathf.Sin(2f * Mathf.PI * 420f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 630f * t) * 0.3f;
                data[i] = s * env * amp;
            }
            var clip = AudioClip.Create("SwitchClick", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateChord(float[] freqs, float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float p = (float)i / len;
                float env = Mathf.Sin(Mathf.Min(1f, p * 8f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - p, 1.4f);
                float sum = 0f;
                foreach (float f in freqs) sum += Mathf.Sin(2f * Mathf.PI * f * t);
                data[i] = (sum / freqs.Length) * env * amp;
            }
            var clip = AudioClip.Create("Chord", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateArpeggio(float[] freqs, float duration, float amp)
        {
            int sr = 22050;
            int len = Mathf.RoundToInt(sr * duration);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float p = (float)i / len;
                int idx = Mathf.Min(freqs.Length - 1, Mathf.FloorToInt(p * freqs.Length));
                float t = (float)i / sr;
                float env = 1f - p;
                data[i] = Mathf.Sin(2f * Mathf.PI * freqs[idx] * t) * env * amp;
            }
            var clip = AudioClip.Create("Arpeggio", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
