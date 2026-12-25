using UnityEngine;
using UnityEngine.EventSystems;

namespace TheShade.Input
{
    public sealed class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.5f, 1f)] private float handleTravel = 0.82f;
        private int activePointerId = int.MinValue;

        private void Awake()
        {
            if (background == null)
                background = transform as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;
            activePointerId = eventData.pointerId;
            UpdateAxis(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                UpdateAxis(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;
            activePointerId = int.MinValue;
            MobileInputState.MoveAxis = Vector2.zero;
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }

        private void UpdateAxis(PointerEventData eventData)
        {
            if (background == null)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Rect rect = background.rect;
            float radiusX = Mathf.Max(1f, rect.width * 0.5f);
            float radiusY = Mathf.Max(1f, rect.height * 0.5f);
            Vector2 axis = Vector2.ClampMagnitude(
                new Vector2(localPoint.x / radiusX, localPoint.y / radiusY), 1f);

            MobileInputState.MoveAxis = axis;
            if (handle != null)
            {
                float travel = Mathf.Min(radiusX, radiusY) * handleTravel;
                handle.anchoredPosition = axis * travel;
            }
        }

        private void OnDisable()
        {
            if (activePointerId != int.MinValue)
                MobileInputState.MoveAxis = Vector2.zero;
            activePointerId = int.MinValue;
            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }
    }
}
