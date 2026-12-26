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
        [SerializeField, Range(0.05f, 1f)] private float minimumDistance = 0.45f;
        [SerializeField, Range(-5f, 35f)] private float pitch = 13f;
        [SerializeField] private float minimumPitch = -12f;
        [SerializeField] private float maximumPitch = 58f;
        [SerializeField, Min(0.01f)] private float positionDamping = 0.075f;
        [SerializeField, Min(0.1f)] private float rotationDamping = 15f;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.12f;
        [SerializeField, Min(0.05f)] private float overlapEscapeDistance = 0.08f;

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

        private void OnValidate()
        {
            minimumDistance = Mathf.Clamp(minimumDistance, 0.05f, 1f);
            distance = Mathf.Clamp(distance, minimumDistance, MaximumDistance);
            maximumPitch = Mathf.Max(minimumPitch + 1f, maximumPitch);
            pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);
            positionDamping = Mathf.Max(0.01f, positionDamping);
            rotationDamping = Mathf.Max(0.1f, rotationDamping);
            collisionRadius = Mathf.Max(0.05f, collisionRadius);
            collisionPadding = Mathf.Max(0f, collisionPadding);
            overlapEscapeDistance = Mathf.Max(0.05f, overlapEscapeDistance);
        }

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
            SetDistance(distance - delta * ZoomSensitivity);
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
            float currentDistance = Vector3.Distance(cameraTransform.position, pivot);
            Vector3 currentPosition = cameraTransform.position;
            bool transitionBlocked = TryResolveTransitionPath(
                currentPosition,
                desiredPosition,
                out Vector3 safeTransitionPosition);

            // Never smooth the camera through a wall. Collision correction takes priority over damping.
            if (transitionBlocked || currentDistance > resolvedDistance + 0.01f)
            {
                cameraTransform.position = transitionBlocked
                    ? safeTransitionPosition
                    : desiredPosition;
                positionVelocity = Vector3.zero;
            }
            else
            {
                cameraTransform.position = Vector3.SmoothDamp(
                    currentPosition,
                    desiredPosition,
                    ref positionVelocity,
                    positionDamping,
                    Mathf.Infinity,
                    deltaTime);
            }

            Vector3 lookDirection = pivot - cameraTransform.position;
            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
                cameraTransform.rotation = Quaternion.Slerp(
                    cameraTransform.rotation,
                    desiredRotation,
                    1f - Mathf.Exp(-rotationDamping * deltaTime));
            }
        }

        private bool TryResolveTransitionPath(
            Vector3 currentPosition,
            Vector3 desiredPosition,
            out Vector3 safePosition)
        {
            safePosition = desiredPosition;
            Vector3 delta = desiredPosition - currentPosition;
            float pathDistance = delta.magnitude;

            if (pathDistance <= 0.001f)
                return false;

            Vector3 direction = delta / pathDistance;
            int hitCount = Physics.SphereCastNonAlloc(
                currentPosition,
                collisionRadius,
                direction,
                collisionHits,
                pathDistance,
                collisionMask,
                QueryTriggerInteraction.Ignore);

            float nearestDistance = float.PositiveInfinity;
            bool foundObstruction = false;

            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = collisionHits[i].transform;
                if (IsTargetOrChild(hitTransform))
                    continue;

                float hitDistance = collisionHits[i].distance;
                if (hitDistance >= nearestDistance)
                    continue;

                nearestDistance = hitDistance;
                foundObstruction = true;
            }

            if (!foundObstruction)
                return false;

            float safeDistance = Mathf.Clamp(
                nearestDistance - collisionPadding,
                0f,
                pathDistance);

            safePosition = currentPosition + direction * safeDistance;
            return true;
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

                result = Mathf.Min(result, overlapEscapeDistance);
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

                float safeHitDistance = Mathf.Max(
                    overlapEscapeDistance,
                    collisionHits[i].distance - collisionPadding);
                result = Mathf.Min(result, safeHitDistance);
            }

            return Mathf.Clamp(result, overlapEscapeDistance, distance);
        }

        private bool IsTargetOrChild(Transform candidate)
        {
            return candidate == null
                || candidate == target
                || (target != null && candidate.IsChildOf(target));
        }

        public void Configure(Transform targetTransform, Camera camera)
        {
            controlledCamera = camera;
            SetTarget(targetTransform);
            if (controlledCamera != null)
                yaw = controlledCamera.transform.eulerAngles.y;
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
