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
        [SerializeField, Min(0.03f)] private float sampleInterval = 0.12f;
        [SerializeField, Min(1f)] private float directionalProbeDistance = 250f;
        [SerializeField] private UnityEvent onShadowActivated;
        [SerializeField] private UnityEvent onShadowDeactivated;

        private float nextSampleTime;

        public bool IsActive { get; private set; }
        public float ShadowCoverage { get; private set; }

        private void Awake()
        {
            if (receiverRegion == null)
                receiverRegion = GetComponent<BoxCollider>();
        }

        private void Update()
        {
            if (puzzleLight == null || receiverRegion == null || Time.time < nextSampleTime)
                return;
            nextSampleTime = Time.time + sampleInterval;
            EvaluateShadowCoverage();
        }

        public void EvaluateShadowCoverage()
        {
            Vector3 normal = receiverRegion.transform.up;
            int totalSamples = sampleGrid * sampleGrid;
            int shadowedSamples = 0;
            Vector3 half = receiverRegion.size * 0.5f;

            for (int row = 0; row < sampleGrid; row++)
            {
                for (int column = 0; column < sampleGrid; column++)
                {
                    float u = (column + 0.5f) / sampleGrid;
                    float v = (row + 0.5f) / sampleGrid;
                    Vector3 localPoint = new Vector3(
                        Mathf.Lerp(-half.x, half.x, u), half.y,
                        Mathf.Lerp(-half.z, half.z, v));
                    Vector3 point = receiverRegion.transform.TransformPoint(receiverRegion.center + localPoint);

                    if (IsSampleShadowed(point, normal))
                        shadowedSamples++;
                }
            }

            ShadowCoverage = totalSamples > 0 ? (float)shadowedSamples / totalSamples : 0f;
            bool active = ShadowCoverage >= requiredShadowCoverage;
            if (active == IsActive)
                return;

            IsActive = active;
            if (IsActive)
                onShadowActivated?.Invoke();
            else
                onShadowDeactivated?.Invoke();
        }

        private bool IsSampleShadowed(Vector3 point, Vector3 surfaceNormal)
        {
            Vector3 origin = point + surfaceNormal * 0.025f;
            Vector3 direction;
            float distance;

            if (puzzleLight.type == LightType.Directional)
            {
                direction = -puzzleLight.transform.forward;
                distance = directionalProbeDistance;
            }
            else
            {
                Vector3 toLight = puzzleLight.transform.position - origin;
                distance = toLight.magnitude;
                if (distance <= 0.05f || distance > puzzleLight.range)
                    return false;

                direction = toLight / distance;
                if (puzzleLight.type == LightType.Spot
                    && Vector3.Angle(puzzleLight.transform.forward, -direction) > puzzleLight.spotAngle * 0.5f)
                    return false;
            }

            if (Vector3.Dot(surfaceNormal, direction) <= 0f)
                return false;

            return Physics.Raycast(
                origin, direction, distance, shadowCasterLayers,
                QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmosSelected()
        {
            BoxCollider box = receiverRegion != null ? receiverRegion : GetComponent<BoxCollider>();
            if (box == null)
                return;

            Gizmos.color = IsActive ? Color.green : Color.cyan;
            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = box.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
            Gizmos.matrix = oldMatrix;
        }
    }
}
