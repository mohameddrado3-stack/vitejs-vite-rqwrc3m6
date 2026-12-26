using UnityEngine;

namespace TheShade.World
{
    [DisallowMultipleComponent]
    public sealed class LightFlicker : MonoBehaviour
    {
        [SerializeField] private Light targetLight;
        [SerializeField, Min(0f)] private float baseIntensity = 1f;
        [SerializeField, Range(0f, 0.35f)] private float amplitude = 0.12f;
        [SerializeField, Min(0.1f)] private float frequency = 3.2f;
        [SerializeField] private float phase;

        public void Configure(Light light, float intensity, float flickerAmplitude, float flickerFrequency, float flickerPhase)
        {
            targetLight = light;
            baseIntensity = Mathf.Max(0f, intensity);
            amplitude = Mathf.Clamp(flickerAmplitude, 0f, 0.35f);
            frequency = Mathf.Max(0.1f, flickerFrequency);
            phase = flickerPhase;
            if (targetLight != null)
                targetLight.intensity = baseIntensity;
        }

        private void Awake()
        {
            if (targetLight == null)
                targetLight = GetComponent<Light>();
        }

        private void Update()
        {
            if (targetLight == null || !targetLight.enabled)
                return;

            float noise = Mathf.PerlinNoise(Time.time * frequency, phase);
            float targetIntensity = baseIntensity * (1f + (noise - 0.5f) * 2f * amplitude);
            targetLight.intensity = Mathf.Lerp(targetLight.intensity, targetIntensity, Time.deltaTime * 7f);
        }
    }
}