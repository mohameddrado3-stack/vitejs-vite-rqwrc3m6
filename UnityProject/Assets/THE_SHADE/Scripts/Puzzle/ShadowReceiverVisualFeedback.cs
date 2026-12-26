using UnityEngine;

namespace TheShade.Puzzle
{
    [DisallowMultipleComponent]
    public sealed class ShadowReceiverVisualFeedback : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float responseSpeed = 4.5f;
        [SerializeField] private Color idleColor = new Color(0.06f, 0.18f, 0.22f, 1f);
        [SerializeField] private Color chargedColor = new Color(0.16f, 0.78f, 0.88f, 1f);
        [SerializeField] private Color solvedColor = new Color(1f, 0.68f, 0.24f, 1f);

        private ShadowPuzzleReceiver receiver;
        private Renderer targetRenderer;
        private Light accentLight;
        private MaterialPropertyBlock propertyBlock;
        private float displayedCoverage;

        public void Configure(ShadowPuzzleReceiver source, Renderer target, Light glow)
        {
            receiver = source;
            targetRenderer = target;
            accentLight = glow;
            if (propertyBlock == null)
                propertyBlock = new MaterialPropertyBlock();
        }

        private void Awake()
        {
            if (propertyBlock == null)
                propertyBlock = new MaterialPropertyBlock();
        }

        private void Update()
        {
            if (receiver == null || targetRenderer == null)
                return;

            float required = Mathf.Max(0.01f, receiver.RequiredShadowCoverage);
            float targetCoverage = Mathf.Clamp01(receiver.ShadowCoverage / required);
            displayedCoverage = Mathf.Lerp(
                displayedCoverage,
                targetCoverage,
                1f - Mathf.Exp(-responseSpeed * Time.deltaTime));

            Color surfaceColor = receiver.IsActive
                ? solvedColor
                : Color.Lerp(idleColor, chargedColor, displayedCoverage);
            Color emission = receiver.IsActive
                ? new Color(1f, 0.48f, 0.12f, 1f)
                : Color.Lerp(
                    new Color(0.015f, 0.045f, 0.055f, 1f),
                    new Color(0.10f, 0.48f, 0.62f, 1f),
                    displayedCoverage);

            propertyBlock.Clear();
            propertyBlock.SetColor("_BaseColor", surfaceColor);
            propertyBlock.SetColor("_Color", surfaceColor);
            propertyBlock.SetColor("_EmissionColor", emission);
            targetRenderer.SetPropertyBlock(propertyBlock);

            if (accentLight != null)
            {
                float targetIntensity = receiver.IsActive
                    ? 1.65f
                    : Mathf.Lerp(0.12f, 0.78f, displayedCoverage);
                accentLight.intensity = Mathf.Lerp(
                    accentLight.intensity,
                    targetIntensity,
                    1f - Mathf.Exp(-responseSpeed * Time.deltaTime));
                accentLight.color = receiver.IsActive
                    ? new Color(1f, 0.62f, 0.28f)
                    : Color.Lerp(new Color(0.05f, 0.26f, 0.34f), new Color(0.18f, 0.78f, 0.92f), displayedCoverage);
            }
        }

        private void OnDisable()
        {
            if (targetRenderer != null)
                targetRenderer.SetPropertyBlock(null);
        }
    }
}