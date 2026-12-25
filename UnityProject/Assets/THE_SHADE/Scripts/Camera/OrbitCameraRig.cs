using UnityEngine;

namespace TheShade.CameraSystem
{
    public sealed class OrbitCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField, Range(2f, 7f)] private float distance = 4.7f;
        [SerializeField, Range(0.2f, 1f)] private float minimumDistance = 0.45f;
        [SerializeField, Range(-5f, 35f)] private float pitch = 13f;
        [SerializeField] private float minimumPitch = -12f;
        [SerializeField] private float maximumPitch = 58f;
        [SerializeField] private float positionDamping = 0.075f;
        [SerializeField] private float rotationDamping = 15f;
        [SerializeField] private float collisionRadius = 0.22f;
        [SerializeField] private float collisionPadding = 0.12f;

        private readonly RaycastHit[] collisionHits = new RaycastHit[24];
        private readonly Collider[] overlapHits = new Collider[16];
        private float yaw;
        private Vector3 positionVelocity;
        private const float ZoomSensitivity = 1f;

        public Vector3 PlanarForward => (Quaternion.Euler(0f, yaw, 0f) * Vector3.forward).normalized;
        public Vector3 PlanarRight => Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        public float Distance => distance;
        public float MinimumDistance => minimumDistance;
        public float MaximumDistance => 7f;

        private void Awake()
        {
            if (controlledCamera == null)
                controlledCamera = Camera.main;

            if (controlledCamera != null)
                yaw = controlledCamera.transform.eulerAngles.y;
        }

        public void ApplyLookDelta(Vector2 lookDelta)
        {
            yaw += lookDelta.x;
            pitch = Mathf.Clamp(pitch - lookDelta.y, minimumPitch, maximumPitch);
        }

        public void ApplyZoomDelta(float delta)
        {
            distance = Mathf.Clamp(
                distance - delta * ZoomSensitivity,
                minimumDistance,
                MaximumDistance);
        }

        private void LateUpdate()
        {
            if (target == null || controlledCamera == null)
                return;

            float deltaTime = Time.unscaledDeltaTime;
            if (deltaTime <= 0f)
                return;

            Vector3 pivot = target.position + targetOffset;
            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 backward = orbitRotation * Vector3.back;
            float resolvedDistance = ResolveCameraDistance(pivot, backward);

            Vector3 desiredPosition = pivot + backward * resolvedDistance;
            Transform cameraTransform = controlledCamera.transform;
            cameraTransform.position = Vector3.SmoothDamp(
                cameraTransform.position,
                desiredPosition,
                ref positionVelocity,
                positionDamping,
                Mathf.Infinity,
                deltaTime);

            Quaternion desiredRotation = Quaternion.LookRotation(
                pivot - cameraTransform.position,
                Vector3.up);

            cameraTransform.rotation = Quaternion.Slerp(
                cameraTransform.rotation,
                desiredRotation,
                1f - Mathf.Exp(-rotationDamping * deltaTime));
        }

        private float ResolveCameraDistance(Vector3 pivot, Vector3 backward)
        {
            float result = distance;

            int overlapCount = Physics.OverlapSphereNonAlloc(
                pivot,
                collisionRadius,
                overlapHits,
                collisionMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < overlapCount; i++)
            {
                Transform hitTransform = overlapHits[i] != null ? overlapHits[i].transform : null;
                if (IsTargetOrChild(hitTransform))
                    continue;

                result = minimumDistance;
                break;
            }

            int hitCount = Physics.SphereCastNonAlloc(
                pivot,
                collisionRadius,
                backward,
                collisionHits,
                distance,
                collisionMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = collisionHits[i].transform;
                if (IsTargetOrChild(hitTransform))
                    continue;

                result = Mathf.Min(
                    result,
                    Mathf.Clamp(
                        collisionHits[i].distance - collisionPadding,
                        minimumDistance,
                        distance));
            }

            return result;
        }

        private bool IsTargetOrChild(Transform candidate)
        {
            return candidate == null
                || candidate == target
                || (target != null && candidate.IsChildOf(target));
        }

        public void SetTarget(Transform value)
        {
            target = value;
            positionVelocity = Vector3.zero;
        }

        public void SetDistance(float value)
        {
            distance = Mathf.Clamp(value, minimumDistance, MaximumDistance);
        }
    }
}
