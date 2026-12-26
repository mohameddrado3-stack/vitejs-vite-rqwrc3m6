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
        private Vector2 secondaryPosition;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (primaryPointerId == int.MinValue)
            {
                primaryPointerId = eventData.pointerId;
                previousPrimaryPosition = eventData.position;
                return;
            }

            if (secondaryPointerId == int.MinValue && eventData.pointerId != primaryPointerId)
            {
                secondaryPointerId = eventData.pointerId;
                secondaryPosition = eventData.position;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == secondaryPointerId)
            {
                secondaryPosition = eventData.position;
                return;
            }

            if (eventData.pointerId != primaryPointerId)
                return;

            previousPrimaryPosition = eventData.position;

            if (secondaryPointerId != int.MinValue)
                return;

            Vector2 delta = eventData.delta;
            float width = Mathf.Max(1f, Screen.width);
            float height = Mathf.Max(1f, Screen.height);

            Vector2 degrees = new Vector2(
                delta.x / width * horizontalDegreesPerScreenWidth,
                delta.y / height * verticalDegreesPerScreenHeight);

            MobileInputState.AddLookDelta(degrees);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == primaryPointerId)
            {
                if (secondaryPointerId != int.MinValue)
                {
                    primaryPointerId = secondaryPointerId;
                    previousPrimaryPosition = secondaryPosition;
                    secondaryPointerId = int.MinValue;
                }
                else
                {
                    primaryPointerId = int.MinValue;
                }

                return;
            }

            if (eventData.pointerId == secondaryPointerId)
                secondaryPointerId = int.MinValue;
        }

        private void OnDisable()
        {
            primaryPointerId = int.MinValue;
            secondaryPointerId = int.MinValue;
        }
    }
}
