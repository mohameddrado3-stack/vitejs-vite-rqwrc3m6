using UnityEngine;

namespace TheShade.Input
{
    public static class MobileInputState
    {
        public static Vector2 MoveAxis { get; set; }
        public static bool SprintHeld { get; private set; }
        private static Vector2 lookDelta;
        private static bool jumpPressed;
        private static bool interactPressed;

        public static void AddLookDelta(Vector2 delta) => lookDelta += delta;
        public static Vector2 ConsumeLookDelta()
        {
            Vector2 value = lookDelta;
            lookDelta = Vector2.zero;
            return value;
        }

        public static void PressJump() => jumpPressed = true;
        public static bool ConsumeJump()
        {
            bool value = jumpPressed;
            jumpPressed = false;
            return value;
        }

        public static void PressInteract() => interactPressed = true;
        public static bool ConsumeInteract()
        {
            bool value = interactPressed;
            interactPressed = false;
            return value;
        }

        public static void SetSprintHeld(bool held) => SprintHeld = held;
        public static void Reset()
        {
            MoveAxis = Vector2.zero;
            lookDelta = Vector2.zero;
            jumpPressed = false;
            interactPressed = false;
            SprintHeld = false;
        }
    }
}
