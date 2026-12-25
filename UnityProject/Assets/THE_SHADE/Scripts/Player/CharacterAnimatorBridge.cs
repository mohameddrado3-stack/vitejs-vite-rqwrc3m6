using UnityEngine;

namespace TheShade.Player
{
    [RequireComponent(typeof(Animator))]
    public sealed class CharacterAnimatorBridge : MonoBehaviour
    {
        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        private static readonly int MoveAmountHash = Animator.StringToHash("MoveAmount");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");
        private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        private static readonly int SprintHash = Animator.StringToHash("Sprint");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int LandHash = Animator.StringToHash("Land");

        [SerializeField] private Animator animator;
        [SerializeField, Range(0.03f, 0.4f)] private float blendDamping = 0.12f;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
        }

        public void UpdateLocomotion(float speed, float moveAmount, bool grounded, float verticalSpeed, bool sprinting)
        {
            if (animator == null)
                return;
            animator.SetFloat(MoveSpeedHash, speed, blendDamping, Time.deltaTime);
            animator.SetFloat(MoveAmountHash, moveAmount, blendDamping, Time.deltaTime);
            animator.SetBool(GroundedHash, grounded);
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
    }
}
