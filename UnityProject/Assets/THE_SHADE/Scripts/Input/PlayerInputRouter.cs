using UnityEngine;
using UnityEngine.InputSystem;

namespace TheShade.Input
{
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputRouter : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 0.5f)] private float interactionBufferSeconds = 0.22f;

        public Vector2 Move { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public int LightRotationStep { get; private set; }

        private float interactionPressedAt = float.NegativeInfinity;

        private void Update()
        {
            Vector2 move = MobileInputState.MoveAxis;
            bool jump = MobileInputState.ConsumeJump();
            bool interact = MobileInputState.ConsumeInteract();
            Vector2 look = MobileInputState.ConsumeLookDelta();
            bool sprint = MobileInputState.SprintHeld;
            int lightRotation = MobileInputState.ConsumeLightRotation();

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                Vector2 keyboardMove = Vector2.zero;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) keyboardMove.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) keyboardMove.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) keyboardMove.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) keyboardMove.x -= 1f;

                if (keyboardMove.sqrMagnitude > 0f)
                    move = keyboardMove.normalized;

                jump |= keyboard.spaceKey.wasPressedThisFrame;
                interact |= keyboard.fKey.wasPressedThisFrame;
                if (keyboard.qKey.wasPressedThisFrame) lightRotation--;
                if (keyboard.eKey.wasPressedThisFrame) lightRotation++;
                sprint |= keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                Vector2 padMove = gamepad.leftStick.ReadValue();
                if (padMove.sqrMagnitude > 0.01f)
                    move = padMove;

                jump |= gamepad.buttonSouth.wasPressedThisFrame;
                interact |= gamepad.buttonWest.wasPressedThisFrame;
                sprint |= gamepad.leftShoulder.isPressed;
                look += gamepad.rightStick.ReadValue() * (180f * Time.deltaTime);
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
                look += mouse.delta.ReadValue() * 0.12f;

            if (interact)
                interactionPressedAt = Time.unscaledTime;

            Move = Vector2.ClampMagnitude(move, 1f);
            LookDelta = look;
            JumpPressed = jump;
            InteractPressed = Time.unscaledTime - interactionPressedAt <= interactionBufferSeconds;
            SprintHeld = sprint;
            LightRotationStep = Mathf.Clamp(lightRotation, -4, 4);
        }

        public Vector2 ConsumeLookDelta()
        {
            Vector2 value = LookDelta;
            LookDelta = Vector2.zero;
            return value;
        }

        public bool ConsumeJump()
        {
            bool value = JumpPressed;
            JumpPressed = false;
            return value;
        }

        public bool ConsumeInteract()
        {
            bool value = Time.unscaledTime - interactionPressedAt <= interactionBufferSeconds;
            if (value)
            {
                interactionPressedAt = float.NegativeInfinity;
                InteractPressed = false;
            }

            return value;
        }

        public int ConsumeLightRotation()
        {
            int value = LightRotationStep;
            LightRotationStep = 0;
            return value;
        }

        private void OnDisable()
        {
            MobileInputState.Reset();
            interactionPressedAt = float.NegativeInfinity;
            Move = Vector2.zero;
            LookDelta = Vector2.zero;
            JumpPressed = false;
            InteractPressed = false;
            SprintHeld = false;
            LightRotationStep = 0;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                OnDisable();
        }
    }
}
