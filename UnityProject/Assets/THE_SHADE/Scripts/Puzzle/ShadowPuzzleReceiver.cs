using UnityEngine;
using UnityEngine.Events;

namespace TheShade.Puzzle
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ShadowPuzzleReceiver : MonoBehaviour
    {
        [SerializeField] private Light puzzleLight;
        [SerializeField] private BoxCollider receiverRegion;
        [SerializeField] private LayerMask shadowCasterLayers;
        [SerializeField, Range(3, 15)] private int sampleGrid = 9;
        [SerializeField, Range(0.05f, 1f)] private float requiredShadowCoverage = 0.38f;
        [SerializeField, Range(0f, 1f)] private float releaseShadowCoverage = 0.28f;
        [SerializeField, Min(0.03f)] private float sampleInterval = 0.12f;
        [SerializeField, Min(0.05f)] private float stateChangeHoldTime = 0.18f;
        [SerializeField, Min(1f)] private float directionalProbeDistance = 250f;
        [SerializeField] private UnityEvent onShadowActivated;
        [SerializeField] private UnityEvent onShadowDeactivated;

        private float nextSampleTime;
        private float candidateStateSince;
        private bool candidateState;

        public bool IsActive { get; private set; }
        public float ShadowCoverage { get; private set; }

        public void Configure(Light light, BoxCollider region, LayerMask casterLayers, int gridSize = 9, float activateCoverage = 0.38f, float deactivateCoverage = 0.12f)
        {
            puzzleLight = light;
            receiverRegion = region;
            shadowCasterLayers = casterLayers;
            sampleGrid = Mathf.Clamp(gridSize, 3, 15);
            requiredShadowCoverage = Mathf.Clamp01(activateCoverage);
            releaseShadowCoverage = Mathf.Clamp(deactivateCoverage, 0f, requiredShadowCoverage);
            nextSampleTime = 0f;
        }

        private void Awake()
        {
            if (receiverRegion == null)
                receiverRegion = GetComponent<BoxCollider>();
        }

        private void OnValidate()
        {
            sampleGrid = Mathf.Clamp(sampleGrid, 3, 15);
            requiredShadowCoverage = Mathf.Clamp01(requiredShadowCoverage);
            releaseShadowCoverage = Mathf.Clamp(releaseShadowCoverage, 0f, requiredShadowCoverage);
            sampleInterval = Mathf.Max(0.03f, sampleInterval);
            stateChangeHoldTime = Mathf.Max(0.05f, stateChangeHoldTime);
            directionalProbeDistance = Mathf.Max(1f, directionalProbeDistance);

            if (receiverRegion == null)
                receiverRegion = GetComponent<BoxCollider>();
        }

        private void Update()
        {
            if (Time.time < nextSampleTime)
                return;

            nextSampleTime = Time.time + sampleInterval;

            if (puzzleLight == null || !puzzleLight.enabled || receiverRegion == null)
            {
                ShadowCoverage = 0f;
                UpdateStableState(false);
                return;
            }

            EvaluateShadowCoverage();
        }

        public void EvaluateShadowCoverage()
        {
            Vector3 surfaceNormal = receiverRegion.transform.up;
            Vector3 half = receiverRegion.size * 0.5f;
            int totalSamples = sampleGrid * sampleGrid;
            int shadowedSamples = 0;

            for (int row = 0; row < sampleGrid; row++)
            {
                float v = (row + 0.5f) / sampleGrid;
                float localZ = Mathf.Lerp(-half.z, half.z, v);

                for (int column = 0; column < sampleGrid; column++)
                {
                    float u = (column + 0.5f) / sampleGrid;
                    float localX = Mathf.Lerp(-half.x, half.x, u);
                    Vector3 localPoint = receiverRegion.center
                        + new Vector3(localX, half.y, localZ);
                    Vector3 worldPoint = receiverRegion.transform.TransformPoint(localPoint);

                    if (IsSampleShadowed(worldPoint, surfaceNormal))
                        shadowedSamples++;
                }
            }

            ShadowCoverage = totalSamples > 0
                ? (float)shadowedSamples / totalSamples
                : 0f;

            bool shouldBeActive = IsActive
                ? ShadowCoverage > releaseShadowCoverage
                : ShadowCoverage >= requiredShadowCoverage;

            UpdateStableState(shouldBeActive);
        }

        private bool IsSampleShadowed(Vector3 point, Vector3 surfaceNormal)
        {
            Vector3 origin = point + surfaceNormal * 0.025f;
            Vector3 direction;
            float maxDistance;

            if (puzzleLight.type == LightType.Area)
                return false;

            if (puzzleLight.type == LightType.Directional)
            {
                direction = -puzzleLight.transform.forward;
                maxDistance = directionalProbeDistance;
            }
            else
            {
                Vector3 toLight = puzzleLight.transform.position - origin;
                maxDistance = toLight.magnitude;

                if (maxDistance <= 0.05f || maxDistance > puzzleLight.range)
                    return false;

                direction = toLight / maxDistance;

                if (puzzleLight.type == LightType.Spot
                    && Vector3.Angle(puzzleLight.transform.forward, -direction)
                        > puzzleLight.spotAngle * 0.5f)
                    return false;
            }

            if (Vector3.Dot(surfaceNormal, direction) <= 0f)
                return false;

            return Physics.Raycast(
                origin,
                direction,
                maxDistance,
                shadowCasterLayers,
                QueryTriggerInteraction.Ignore);
        }

        private void UpdateStableState(bool desiredState)
        {
            if (desiredState == IsActive)
            {
                candidateState = desiredState;
                candidateStateSince = Time.time;
                return;
            }

            if (candidateState != desiredState)
            {
                candidateState = desiredState;
                candidateStateSince = Time.time;
                return;
            }

            if (Time.time - candidateStateSince < stateChangeHoldTime)
                return;

            IsActive = desiredState;

            if (IsActive)
                onShadowActivated?.Invoke();
            else
                onShadowDeactivated?.Invoke();
        }

        public void ResetReceiverState()
        {
            bool wasActive = IsActive;
            IsActive = false;
            candidateState = false;
            candidateStateSince = Time.time;
            ShadowCoverage = 0f;
            nextSampleTime = Time.time + sampleInterval;

            if (wasActive)
                onShadowDeactivated?.Invoke();
        }

        private void OnDisable()
        {
            ResetReceiverState();
        }

        private void OnDrawGizmosSelected()
        {
            BoxCollider box = receiverRegion != null ? receiverRegion : GetComponent<BoxCollider>();
            if (box == null)
                return;

            Gizmos.color = IsActive ? Color.green : Color.cyan;
            Matrix4x4 previousMatrix = Gizmos.matrix;
            Gizmos.matrix = box.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
            Gizmos.matrix = previousMatrix;
        }
    }
}
