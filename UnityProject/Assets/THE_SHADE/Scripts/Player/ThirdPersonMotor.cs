using UnityEngine;
using TheShade.CameraSystem;
using TheShade.Input;

namespace TheShade.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputRouter))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private OrbitCameraRig cameraRig;
        [SerializeField] private CharacterAnimatorBridge animatorBridge;

        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.35f;
        [SerializeField, Min(0.1f)] private float runSpeed = 4.4f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6f;
        [SerializeField, Min(0.1f)] private float acceleration = 18f;
        [SerializeField, Min(0.1f)] private float deceleration = 22f;
        [SerializeField, Min(0.1f)] private float turnRate = 720f;
        [SerializeField] private float gravity = -24f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.1f;

        private CharacterController characterController;
        private PlayerInputRouter input;
        private Vector3 verticalVelocity;
        private Vector3 horizontalVelocity;
        private bool wasGrounded;
        private bool movementEnabled = true;

        public bool IsGrounded => characterController != null && characterController.isGrounded;
        public float CurrentSpeed => horizontalVelocity.magnitude;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputRouter>();
            if (animatorBridge == null)
                animatorBridge = GetComponentInChildren<CharacterAnimatorBridge>();

            characterController.height = 1.8f;
            characterController.radius = 0.32f;
            characterController.center = new Vector3(0f, 0.9f, 0f);
            characterController.minMoveDistance = 0f;
            characterController.skinWidth = 0.035f;
            characterController.stepOffset = 0.28f;
            characterController.slopeLimit = 48f;
        }

        private void Start()
        {
            wasGrounded = characterController.isGrounded;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (!movementEnabled || input == null)
            {
                cameraRig?.TickFollow(dt);
                return;
            }

            if (cameraRig != null)
                cameraRig.ApplyLookDelta(input.ConsumeLookDelta());

            Vector2 moveInput = input.Move;
            Vector3 forward = cameraRig != null ? cameraRig.PlanarForward : transform.forward;
            Vector3 right = cameraRig != null ? cameraRig.PlanarRight : transform.right;
            Vector3 moveDirection = Vector3.ClampMagnitude(
                forward * moveInput.y + right * moveInput.x, 1f);

            bool sprinting = input.SprintHeld && moveInput.sqrMagnitude > 0.1f;
            float requestedSpeed = sprinting ? sprintSpeed : runSpeed;
            if (moveInput.sqrMagnitude < 0.12f)
                requestedSpeed = 0f;
            else if (moveInput.sqrMagnitude < 0.42f)
                requestedSpeed = walkSpeed;

            Vector3 targetVelocity = moveDirection * requestedSpeed;
            float rate = targetVelocity.sqrMagnitude > horizontalVelocity.sqrMagnitude
                ? acceleration
                : deceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * dt);

            if (moveDirection.sqrMagnitude > 0.0025f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnRate * dt);
            }

            bool groundedBeforeMove = characterController.isGrounded;
            if (groundedBeforeMove && verticalVelocity.y < 0f)
                verticalVelocity.y = -2.2f;

            if (groundedBeforeMove && input.ConsumeJump())
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                animatorBridge?.TriggerJump();
            }
            else
            {
                input.ConsumeJump();
            }

            verticalVelocity.y += gravity * dt;
            characterController.Move((horizontalVelocity + verticalVelocity) * dt);

            bool groundedAfterMove = characterController.isGrounded;
            if (!wasGrounded && groundedAfterMove)
                animatorBridge?.TriggerLand();
            wasGrounded = groundedAfterMove;

            float normalizedSpeed = sprinting
                ? CurrentSpeed / sprintSpeed
                : CurrentSpeed / runSpeed;

            animatorBridge?.UpdateLocomotion(
                normalizedSpeed, moveInput.magnitude, groundedAfterMove,
                verticalVelocity.y, sprinting);

            cameraRig?.TickFollow(dt);
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
            if (!enabled)
            {
                horizontalVelocity = Vector3.zero;
                verticalVelocity = Vector3.zero;
            }
        }

        public bool ConsumeInteract() => input != null && input.ConsumeInteract();
    }
}
