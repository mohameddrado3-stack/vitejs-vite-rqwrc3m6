using UnityEngine;

namespace TheShade.Audio
{
    public static class ProceduralSoundLibrary
    {
        private const int SampleRate = 48000;
        private static AudioClip stoneFootstep;
        private static AudioClip lightClick;
        private static AudioClip sealChime;
        private static AudioClip gateRumble;

        public static AudioClip StoneFootstep => stoneFootstep != null ? stoneFootstep : stoneFootstep = CreateStoneFootstep();
        public static AudioClip LightClick => lightClick != null ? lightClick : lightClick = CreateLightClick();
        public static AudioClip SealChime => sealChime != null ? sealChime : sealChime = CreateSealChime();
        public static AudioClip GateRumble => gateRumble != null ? gateRumble : gateRumble = CreateGateRumble();

        private static AudioClip CreateStoneFootstep()
        {
            const float duration = 0.145f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[count];
            uint random = 0xA341316Cu;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float normalized = t / duration;
                float envelope = Mathf.Exp(-t * 28f) * Mathf.Pow(1f - normalized, 1.7f);
                float low = Mathf.Sin(2f * Mathf.PI * (88f - 24f * normalized) * t) * 0.42f;
                random ^= random << 13;
                random ^= random >> 17;
                random ^= random << 5;
                float noise = ((random & 0xFFFFu) / 32767.5f) - 1f;
                float grit = noise * (0.18f + 0.08f * (1f - normalized));
                samples[i] = Mathf.Clamp((low + grit) * envelope * 0.38f, -1f, 1f);
            }

            return CreateClip("THE_SHADE_Stone_Footstep", samples);
        }

        private static AudioClip CreateLightClick()
        {
            const float duration = 0.075f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float frequency = Mathf.Lerp(620f, 430f, t / duration);
                float envelope = Mathf.Exp(-t * 42f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.16f;
            }

            return CreateClip("THE_SHADE_Light_Console_Click", samples);
        }

        private static AudioClip CreateSealChime()
        {
            const float duration = 0.92f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[count];
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float value = 0f;

                for (int note = 0; note < notes.Length; note++)
                {
                    float start = note * 0.17f;
                    float local = t - start;
                    if (local < 0f)
                        continue;

                    float envelope = Mathf.Exp(-local * 4.2f) * Mathf.Clamp01((duration - start - local) * 8f);
                    float fundamental = Mathf.Sin(2f * Mathf.PI * notes[note] * local);
                    float harmonic = Mathf.Sin(2f * Mathf.PI * notes[note] * 2f * local) * 0.18f;
                    value += (fundamental + harmonic) * envelope * 0.11f;
                }

                samples[i] = Mathf.Clamp(value, -1f, 1f);
            }

            return CreateClip("THE_SHADE_First_Seal_Chime", samples);
        }

        private static AudioClip CreateGateRumble()
        {
            const float duration = 1.25f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] samples = new float[count];
            uint random = 0xC8013EA4u;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float fadeIn = Mathf.SmoothStep(0f, 1f, t / 0.18f);
                float fadeOut = Mathf.SmoothStep(1f, 0f, (t - 0.8f) / 0.45f);
                float envelope = fadeIn * fadeOut;
                random ^= random << 13;
                random ^= random >> 17;
                random ^= random << 5;
                float noise = ((random & 0xFFFFu) / 32767.5f) - 1f;
                float bass = Mathf.Sin(2f * Mathf.PI * 54f * t) * 0.55f;
                samples[i] = Mathf.Clamp((bass + noise * 0.22f) * envelope * 0.18f, -1f, 1f);
            }

            return CreateClip("THE_SHADE_Gate_Stone_Rumble", samples);
        }

        private static AudioClip CreateClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}