using UnityEngine;
using UnityEngine.EventSystems;

namespace TheShade.Input
{
    public sealed class TouchLookSurface : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField, Range(90f, 540f)] private float horizontalDegreesPerScreenWidth = 260f;
        [SerializeField, Range(60f, 360f)] private float verticalDegreesPerScreenHeight = 190f;

        private int primaryPointerId = int.MinValue;
        private int secondaryPointerId = int.MinValue;
        private Vector2 previousPrimaryPosition;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (primaryPointerId == int.MinValue)
            {
                primaryPointerId = eventData.pointerId;
                previousPrimaryPosition = eventData.position;
                return;
            }

            if (secondaryPointerId == int.MinValue && eventData.pointerId != primaryPointerId)
                secondaryPointerId = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == secondaryPointerId)
                return;

            if (eventData.pointerId != primaryPointerId || secondaryPointerId != int.MinValue)
                return;

            Vector2 delta = eventData.position - previousPrimaryPosition;
            previousPrimaryPosition = eventData.position;

            float width = Mathf.Max(1f, Screen.width);
            float height = Mathf.Max(1f, Screen.height);

            Vector2 degrees = new Vector2(
                delta.x / width * horizontalDegreesPerScreenWidth,
                delta.y / height * verticalDegreesPerScreenHeight);

            MobileInputState.AddLookDelta(degrees);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == primaryPointerId
                || eventData.pointerId == secondaryPointerId)
            {
                primaryPointerId = int.MinValue;
                secondaryPointerId = int.MinValue;
            }
        }

        private void OnDisable()
        {
            primaryPointerId = int.MinValue;
            secondaryPointerId = int.MinValue;
        }
    }
}
