using UnityEngine;
using UnityEngine.EventSystems;

namespace TheShade.Input
{
    public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum ActionType { Jump, Interact, Sprint }
        [SerializeField] private ActionType actionType;

        public void OnPointerDown(PointerEventData eventData)
        {
            switch (actionType)
            {
                case ActionType.Jump:
                    MobileInputState.PressJump();
                    break;
                case ActionType.Interact:
                    MobileInputState.PressInteract();
                    break;
                case ActionType.Sprint:
                    MobileInputState.SetSprintHeld(true);
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (actionType == ActionType.Sprint)
                MobileInputState.SetSprintHeld(false);
        }

        private void OnDisable()
        {
            if (actionType == ActionType.Sprint)
                MobileInputState.SetSprintHeld(false);
        }
    }
}
