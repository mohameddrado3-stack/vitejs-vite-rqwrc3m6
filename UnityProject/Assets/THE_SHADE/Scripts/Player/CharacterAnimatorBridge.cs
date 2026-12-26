using UnityEngine;

namespace TheShade.Player
{
    [RequireComponent(typeof(Animator))]
    public sealed class CharacterAnimatorBridge : MonoBehaviour
    {
        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        private static readonly int MoveAmountHash = Animator.StringToHash("MoveAmount");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");
        private static readonly int TurnRateHash = Animator.StringToHash("TurnRate");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        private static readonly int SprintHash = Animator.StringToHash("Sprint");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int LandHash = Animator.StringToHash("Land");
        private static readonly int InteractHash = Animator.StringToHash("Interact");

        [SerializeField] private Animator animator;
        [SerializeField, Range(0.03f, 0.4f)] private float blendDamping = 0.12f;

        [Header("Grounded Foot Placement")]
        [SerializeField] private bool enableFootPlacement = true;
        [SerializeField, Range(0f, 1f)] private float footPlacementWeight = 0.78f;
        [SerializeField] private LayerMask footGroundMask = ~0;
        [SerializeField, Min(0.05f)] private float footRayStartHeight = 0.3f;
        [SerializeField, Min(0.1f)] private float footRayDistance = 0.8f;
        [SerializeField, Range(0f, 0.12f)] private float footHeightOffset = 0.035f;
        [SerializeField, Range(0f, 0.35f)] private float maximumFootCorrection = 0.24f;
        [SerializeField, Range(0.04f, 0.3f)] private float ikWeightDamping = 0.12f;

        private readonly RaycastHit[] footRayHits = new RaycastHit[8];
        private Transform characterRoot;
        private float currentIkWeight;
        private bool grounded = true;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            if (animator != null)
                animator.applyRootMotion = false;
        }

        public void Configure(Animator value)
        {
            Configure(value, value != null ? value.transform : null);
        }

        public void Configure(Animator value, Transform playerRoot)
        {
            animator = value;
            characterRoot = playerRoot;

            if (animator != null)
                animator.applyRootMotion = false;
        }

        public void UpdateLocomotion(
            float speed,
            float moveAmount,
            bool isGrounded,
            float verticalSpeed,
            bool sprinting)
        {
            UpdateLocomotion(speed, moveAmount, isGrounded, verticalSpeed, sprinting, Vector2.zero, 0f);
        }

        public void UpdateLocomotion(
            float speed,
            float moveAmount,
            bool isGrounded,
            float verticalSpeed,
            bool sprinting,
            Vector2 localDirection,
            float turnRateDegreesPerSecond)
        {
            if (animator == null)
                return;

            grounded = isGrounded;
            float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);

            animator.SetFloat(MoveSpeedHash, Mathf.Clamp01(speed), blendDamping, deltaTime);
            animator.SetFloat(MoveAmountHash, Mathf.Clamp01(moveAmount), blendDamping, deltaTime);
            animator.SetFloat(MoveXHash, Mathf.Clamp(localDirection.x, -1f, 1f), blendDamping, deltaTime);
            animator.SetFloat(MoveYHash, Mathf.Clamp(localDirection.y, -1f, 1f), blendDamping, deltaTime);
            animator.SetFloat(TurnRateHash, Mathf.Clamp(turnRateDegreesPerSecond / 360f, -1f, 1f), blendDamping, deltaTime);
            animator.SetBool(GroundedHash, isGrounded);
            animator.SetFloat(VerticalSpeedHash, verticalSpeed);
            animator.SetBool(SprintHash, sprinting);
        }

        public void TriggerJump()
        {
            if (animator != null)
                animator.SetTrigger(JumpHash);
        }

        public void TriggerLand()
        {
            if (animator == null)
                return;

            animator.ResetTrigger(JumpHash);
            animator.SetTrigger(LandHash);
        }

        public void TriggerInteract()
        {
            if (animator != null)
                animator.SetTrigger(InteractHash);
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (animator == null || !animator.isHuman)
                return;

            float targetWeight = enableFootPlacement && grounded ? footPlacementWeight : 0f;
            float blendSpeed = 1f / Mathf.Max(0.04f, ikWeightDamping);
            currentIkWeight = Mathf.MoveTowards(currentIkWeight, targetWeight, Time.deltaTime * blendSpeed);
            ApplyFootPlacement(AvatarIKGoal.LeftFoot, HumanBodyBones.LeftFoot, currentIkWeight);
            ApplyFootPlacement(AvatarIKGoal.RightFoot, HumanBodyBones.RightFoot, currentIkWeight);
        }

        private void ApplyFootPlacement(AvatarIKGoal goal, HumanBodyBones bone, float weight)
        {
            Transform foot = animator.GetBoneTransform(bone);
            if (foot == null || weight <= 0.001f)
            {
                animator.SetIKPositionWeight(goal, 0f);
                animator.SetIKRotationWeight(goal, 0f);
                return;
            }

            Vector3 footPosition = foot.position;
            Vector3 rayOrigin = footPosition + Vector3.up * footRayStartHeight;
            float rayLength = footRayStartHeight + footRayDistance;

            int hitCount = Physics.RaycastNonAlloc(
                rayOrigin,
                Vector3.down,
                footRayHits,
                rayLength,
                footGroundMask,
                QueryTriggerInteraction.Ignore);

            Transform ignoredRoot = characterRoot != null ? characterRoot : transform;
            RaycastHit hit = default;
            bool hasGroundHit = false;
            float closestDistance = float.PositiveInfinity;

            for (int i = 0; i < hitCount; i++)
            {
                Collider candidate = footRayHits[i].collider;
                if (candidate == null)
                    continue;

                Transform candidateTransform = candidate.transform;
                if (candidateTransform == ignoredRoot || candidateTransform.IsChildOf(ignoredRoot))
                    continue;

                if (footRayHits[i].distance >= closestDistance)
                    continue;

                hit = footRayHits[i];
                closestDistance = hit.distance;
                hasGroundHit = true;
            }

            if (!hasGroundHit)
            {
                animator.SetIKPositionWeight(goal, 0f);
                animator.SetIKRotationWeight(goal, 0f);
                return;
            }

            float targetY = hit.point.y + footHeightOffset;
            float correction = Mathf.Clamp(
                targetY - footPosition.y,
                -maximumFootCorrection,
                maximumFootCorrection);

            Vector3 targetPosition = footPosition + Vector3.up * correction;
            Quaternion groundAlignment = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Quaternion targetRotation = groundAlignment * foot.rotation;

            animator.SetIKPositionWeight(goal, weight);
            animator.SetIKRotationWeight(goal, weight * 0.85f);
            animator.SetIKPosition(goal, targetPosition);
            animator.SetIKRotation(goal, targetRotation);
        }
    }
}
