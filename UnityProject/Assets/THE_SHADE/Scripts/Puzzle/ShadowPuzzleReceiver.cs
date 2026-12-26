using System;
using UnityEngine;

namespace TheShade.Puzzle
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ShadowPuzzleReceiver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Light puzzleLight;
        [SerializeField] private BoxCollider receiverRegion;
        [SerializeField] private LayerMask shadowCasterLayers;

        [Header("Sampling")]
        [SerializeField, Range(3, 15)] private int sampleGrid = 9;
        [SerializeField, Min(0.1f)] private float sampleInterval = 0.15f;
        [SerializeField, Min(1f)] private float maxRayDistance = 48f;
        [SerializeField, Min(0.001f)] private float rayStartOffset = 0.035f;
        [SerializeField, Range(0.1f, 1f)] private float sampleInset = 0.88f;

        [Header("Activation Hysteresis")]
        [SerializeField, Range(0.05f, 1f)] private float requiredShadowCoverage = 0.28f;
        [SerializeField, Range(0f, 0.95f)] private float releaseShadowCoverage = 0.12f;
        [SerializeField, Min(0f)] private float stableActivationSeconds = 0.42f;

        private float nextSampleTime;
        private float lastSampleTime;
        private float stableTimer;
        private int lastHitCount;
        private int lastSampleCount;

        public bool IsActive { get; private set; }
        public float ShadowCoverage { get; private set; }
        public float RequiredShadowCoverage => requiredShadowCoverage;
        public int LastHitCount => lastHitCount;
        public int LastSampleCount => lastSampleCount;
        public event Action<ShadowPuzzleReceiver> Activated;
        public event Action<ShadowPuzzleReceiver> Deactivated;

        public void Configure(
            Light light,
            BoxCollider region,
            LayerMask casterLayers,
            int gridSize = 9,
            float activateCoverage = 0.28f,
            float deactivateCoverage = 0.12f)
        {
            puzzleLight = light;
            receiverRegion = region;
            shadowCasterLayers = casterLayers;
            sampleGrid = Mathf.Clamp(gridSize, 3, 15);
            requiredShadowCoverage = Mathf.Clamp(activateCoverage, 0.05f, 1f);
            releaseShadowCoverage = Mathf.Clamp(deactivateCoverage, 0f, requiredShadowCoverage - 0.01f);
            ResetState();
        }

        public void ResetState()
        {
            stableTimer = 0f;
            nextSampleTime = 0f;
            lastSampleTime = 0f;
            lastHitCount = 0;
            lastSampleCount = 0;
            ShadowCoverage = 0f;

            if (IsActive)
            {
                IsActive = false;
                Deactivated?.Invoke(this);
            }
        }

        private void Awake()
        {
            if (receiverRegion == null)
                receiverRegion = GetComponent<BoxCollider>();
            ValidateSettings();
        }

        private void OnValidate()
        {
            ValidateSettings();
        }

        private void ValidateSettings()
        {
            sampleGrid = Mathf.Clamp(sampleGrid, 3, 15);
            sampleInterval = Mathf.Max(0.05f, sampleInterval);
            maxRayDistance = Mathf.Max(1f, maxRayDistance);
            rayStartOffset = Mathf.Max(0.001f, rayStartOffset);
            sampleInset = Mathf.Clamp(sampleInset, 0.1f, 1f);
            requiredShadowCoverage = Mathf.Clamp01(requiredShadowCoverage);
            releaseShadowCoverage = Mathf.Clamp(releaseShadowCoverage, 0f, Mathf.Max(0f, requiredShadowCoverage - 0.01f));
            stableActivationSeconds = Mathf.Max(0f, stableActivationSeconds);
        }

        private void Update()
        {
            if (Time.time < nextSampleTime)
                return;

            float now = Time.time;
            float elapsed = lastSampleTime <= 0f
                ? sampleInterval
                : Mathf.Clamp(now - lastSampleTime, 0f, sampleInterval * 1.5f);

            lastSampleTime = now;
            nextSampleTime = now + sampleInterval;

            ShadowCoverage = MeasureShadowCoverage();

            if (!IsActive)
            {
                if (ShadowCoverage >= requiredShadowCoverage)
                    stableTimer += elapsed;
                else
                    stableTimer = 0f;

                if (stableTimer >= stableActivationSeconds)
                    SetActive(true);
            }
            else if (ShadowCoverage <= releaseShadowCoverage)
            {
                stableTimer = 0f;
                SetActive(false);
            }
        }

        private float MeasureShadowCoverage()
        {
            lastHitCount = 0;
            lastSampleCount = 0;

            if (puzzleLight == null
                || receiverRegion == null
                || puzzleLight.type != LightType.Directional
                || shadowCasterLayers.value == 0)
                return 0f;

            Vector3 towardLightSource = -puzzleLight.transform.forward.normalized;
            if (towardLightSource.sqrMagnitude < 0.9f)
                return 0f;

            Vector3 size = receiverRegion.size;
            Vector3 center = receiverRegion.center;
            float halfWidth = size.x * 0.5f * sampleInset;
            float halfHeight = size.z * 0.5f * sampleInset;
            int grid = Mathf.Max(3, sampleGrid);

            for (int y = 0; y < grid; y++)
            {
                float v = grid == 1 ? 0.5f : y / (float)(grid - 1);
                float localZ = center.z + Mathf.Lerp(-halfHeight, halfHeight, v);

                for (int x = 0; x < grid; x++)
                {
                    float u = grid == 1 ? 0.5f : x / (float)(grid - 1);
                    float localX = center.x + Mathf.Lerp(-halfWidth, halfWidth, u);
                    Vector3 localPoint = new Vector3(localX, center.y, localZ);
                    Vector3 worldPoint = receiverRegion.transform.TransformPoint(localPoint);
                    Vector3 origin = worldPoint + towardLightSource * rayStartOffset;

                    lastSampleCount++;
                    if (Physics.Raycast(
                        origin,
                        towardLightSource,
                        out _,
                        maxRayDistance,
                        shadowCasterLayers,
                        QueryTriggerInteraction.Ignore))
                    {
                        lastHitCount++;
                    }
                }
            }

            return lastSampleCount > 0
                ? lastHitCount / (float)lastSampleCount
                : 0f;
        }

        private void SetActive(bool active)
        {
            if (IsActive == active)
                return;

            IsActive = active;
            if (active)
                Activated?.Invoke(this);
            else
                Deactivated?.Invoke(this);
        }

        private void OnDrawGizmosSelected()
        {
            if (receiverRegion == null)
                receiverRegion = GetComponent<BoxCollider>();
            if (receiverRegion == null)
                return;

            Gizmos.color = IsActive
                ? new Color(0.15f, 0.9f, 0.55f, 0.9f)
                : new Color(0.2f, 0.7f, 0.95f, 0.75f);
            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = receiverRegion.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(receiverRegion.center, receiverRegion.size);
            Gizmos.matrix = oldMatrix;
        }
    }
}