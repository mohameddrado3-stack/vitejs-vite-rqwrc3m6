using System;
using UnityEngine;
using TheShade.CameraSystem;
using TheShade.Input;
using TheShade.Audio;

namespace TheShade.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputRouter))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private OrbitCameraRig cameraRig;
        [SerializeField] private CharacterAnimatorBridge animatorBridge;

        [Header("Movement Speeds (metres per second)")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.35f;
        [SerializeField, Min(0.1f)] private float runSpeed = 4.4f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6f;
        [SerializeField, Min(0.1f)] private float acceleration = 18f;
        [SerializeField, Min(0.1f)] private float deceleration = 22f;
        [SerializeField, Min(90f)] private float turnRate = 720f;
        [SerializeField, Min(1f)] private float characterHeight = 1.8f;
        [SerializeField, Min(0.1f)] private float characterRadius = 0.32f;

        [Header("Jump Physics")]
        [SerializeField] private float gravity = -24f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.1f;
        [SerializeField, Range(0f, 0.3f)] private float coyoteTime = 0.1f;
        [SerializeField, Range(0f, 0.3f)] private float jumpBufferTime = 0.14f;
        [SerializeField, Range(0.01f, 0.2f)] private float inputDeadZone = 0.035f;

        private CharacterController characterController;
        private PlayerInputRouter input;
        private FootstepAudio footstepAudio;
        private Vector3 verticalVelocity;
        private Vector3 horizontalVelocity;
        private float lastGroundedAt = float.NegativeInfinity;
        private float jumpPressedAt = float.NegativeInfinity;
        private bool wasGrounded;
        private bool movementEnabled = true;
        private float currentTurnRate;

        public bool IsGrounded => characterController != null && characterController.isGrounded;
        public float CurrentSpeed => horizontalVelocity.magnitude;
        public event Action InteractPressed;
        public event Action<int> LightRotationRequested;

        private void OnValidate()
        {
            walkSpeed = Mathf.Max(0.1f, walkSpeed);
            runSpeed = Mathf.Max(walkSpeed + 0.1f, runSpeed);
            sprintSpeed = Mathf.Max(runSpeed + 0.1f, sprintSpeed);
            acceleration = Mathf.Max(0.1f, acceleration);
            deceleration = Mathf.Max(0.1f, deceleration);
            turnRate = Mathf.Max(90f, turnRate);
            characterHeight = Mathf.Max(1f, characterHeight);
            characterRadius = Mathf.Clamp(characterRadius, 0.1f, characterHeight * 0.45f);
            gravity = Mathf.Min(-1f, gravity);
            jumpHeight = Mathf.Max(0f, jumpHeight);
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputRouter>();
            footstepAudio = GetComponent<FootstepAudio>();

            if (animatorBridge == null)
                animatorBridge = GetComponentInChildren<CharacterAnimatorBridge>();

            characterController.height = characterHeight;
            characterController.radius = Mathf.Min(characterRadius, characterHeight * 0.45f);
            characterController.center = new Vector3(0f, characterHeight * 0.5f, 0f);
            characterController.minMoveDistance = 0f;
            characterController.skinWidth = 0.035f;
            characterController.stepOffset = 0.28f;
            characterController.slopeLimit = 48f;
        }

        private void Start()
        {
            wasGrounded = characterController.isGrounded;
            if (wasGrounded)
                lastGroundedAt = Time.time;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit == null)
                return;

            if (hit.normal.y < 0.25f)
            {
                float velocityIntoSurface = Vector3.Dot(horizontalVelocity, hit.normal);
                if (velocityIntoSurface < 0f)
                    horizontalVelocity -= hit.normal * velocityIntoSurface;
            }

            if (hit.normal.y < -0.5f && verticalVelocity > 0f)
                verticalVelocity = 0f;
        }

        private void Update()
        {
            if (!movementEnabled || input == null)
                return;

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
                return;

            if (cameraRig != null)
                cameraRig.ApplyLookDelta(input.ConsumeLookDelta());

            if (input.ConsumeJump())
                jumpPressedAt = Time.time;

            if (input.ConsumeInteract())
            {
                animatorBridge?.TriggerInteract();
                InteractPressed?.Invoke();
            }

            int lightRotationStep = input.ConsumeLightRotation();
            if (lightRotationStep != 0)
                LightRotationRequested?.Invoke(lightRotationStep);

            bool groundedBeforeMove = characterController.isGrounded;
            if (groundedBeforeMove)
                lastGroundedAt = Time.time;

            Vector2 moveInput = input.Move;
            float inputAmount = Mathf.Clamp01(moveInput.magnitude);

            Vector3 forward = cameraRig != null ? cameraRig.PlanarForward : transform.forward;
            Vector3 right = cameraRig != null ? cameraRig.PlanarRight : transform.right;
            Vector3 moveDirection = Vector3.ClampMagnitude(
                forward * moveInput.y + right * moveInput.x,
                1f);

            bool sprinting = input.SprintHeld && inputAmount > inputDeadZone;
            float fullSpeed = sprinting
                ? sprintSpeed
                : Mathf.Lerp(walkSpeed, runSpeed, Mathf.InverseLerp(0.35f, 1f, inputAmount));

            Vector3 targetVelocity = inputAmount <= inputDeadZone
                ? Vector3.zero
                : moveDirection * fullSpeed;

            float accelerationRate = targetVelocity.sqrMagnitude > horizontalVelocity.sqrMagnitude
                ? acceleration
                : deceleration;

            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                targetVelocity,
                accelerationRate * deltaTime);

            currentTurnRate = 0f;
            if (moveDirection.sqrMagnitude > 0.0025f)
            {
                Vector3 previousForward = transform.forward;
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    turnRate * deltaTime);

                currentTurnRate = Vector3.SignedAngle(
                    previousForward,
                    transform.forward,
                    Vector3.up) / deltaTime;
            }

            bool hasBufferedJump = Time.time - jumpPressedAt <= jumpBufferTime;
            bool canUseCoyoteTime = Time.time - lastGroundedAt <= coyoteTime;

            if (hasBufferedJump && canUseCoyoteTime)
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpPressedAt = float.NegativeInfinity;
                lastGroundedAt = float.NegativeInfinity;
                animatorBridge?.TriggerJump();
            }

            if (groundedBeforeMove && verticalVelocity.y < 0f)
                verticalVelocity.y = -2.2f;

            verticalVelocity.y += gravity * deltaTime;
            characterController.Move((horizontalVelocity + verticalVelocity) * deltaTime);

            bool groundedAfterMove = characterController.isGrounded;
            footstepAudio?.UpdateMovement(horizontalVelocity.magnitude, groundedAfterMove, deltaTime);
            if (!wasGrounded && groundedAfterMove)
                animatorBridge?.TriggerLand();

            wasGrounded = groundedAfterMove;

            float normalizedSpeed = sprintSpeed > 0f
                ? Mathf.Clamp01(CurrentSpeed / sprintSpeed)
                : 0f;

            Vector3 localVelocity = sprintSpeed > 0f
                ? transform.InverseTransformDirection(horizontalVelocity) / sprintSpeed
                : Vector3.zero;

            Vector2 localDirection = new Vector2(localVelocity.x, localVelocity.z);
            animatorBridge?.UpdateLocomotion(
                normalizedSpeed,
                inputAmount,
                groundedAfterMove,
                verticalVelocity.y,
                sprinting,
                localDirection,
                currentTurnRate);
        }

        public void ConfigureAnimatorBridge(CharacterAnimatorBridge bridge)
        {
            animatorBridge = bridge;
        }

        public void ConfigureCameraRig(OrbitCameraRig rig)
        {
            cameraRig = rig;
        }

        public void ConfigureFootstepAudio(FootstepAudio audio)
        {
            footstepAudio = audio;
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
            if (!enabled)
            {
                horizontalVelocity = Vector3.zero;
                verticalVelocity = Vector3.zero;
                jumpPressedAt = float.NegativeInfinity;
                currentTurnRate = 0f;
                animatorBridge?.UpdateLocomotion(
                    0f,
                    0f,
                    characterController != null && characterController.isGrounded,
                    0f,
                    false,
                    Vector2.zero,
                    0f);
            }
        }

        public bool ConsumeInteract()
        {
            return input != null && input.ConsumeInteract();
        }
    }
}
