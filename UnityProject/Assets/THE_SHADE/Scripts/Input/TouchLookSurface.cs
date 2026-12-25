using UnityEngine;
using UnityEngine.EventSystems;

namespace TheShade.Input
{
    public sealed class TouchLookSurface : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField, Range(0.05f, 1f)] private float sensitivity = 0.22f;
        private int activePointerId = int.MinValue;
        private Vector2 previousPosition;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;
            activePointerId = eventData.pointerId;
            previousPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;
            Vector2 delta = eventData.position - previousPosition;
            previousPosition = eventData.position;
            MobileInputState.AddLookDelta(delta * sensitivity);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                activePointerId = int.MinValue;
        }

        private void OnDisable() => activePointerId = int.MinValue;
    }
}
