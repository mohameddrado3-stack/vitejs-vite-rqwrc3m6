using UnityEngine;
using UnityEngine.EventSystems;
using TheShade.CameraSystem;

namespace TheShade.Input
{
    public sealed class TouchPinchZoom : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private OrbitCameraRig cameraRig;
        [SerializeField, Range(0.5f, 3f)] private float zoomSensitivity = 1.45f;

        private int firstPointerId = int.MinValue;
        private int secondPointerId = int.MinValue;
        private Vector2 firstPosition;
        private Vector2 secondPosition;
        private float startingDistance;
        private float startingCameraDistance;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (firstPointerId == int.MinValue)
            {
                firstPointerId = eventData.pointerId;
                firstPosition = eventData.position;
                return;
            }

            if (secondPointerId != int.MinValue || eventData.pointerId == firstPointerId)
                return;

            secondPointerId = eventData.pointerId;
            secondPosition = eventData.position;
            startingDistance = Vector2.Distance(firstPosition, secondPosition);

            if (cameraRig != null)
                startingCameraDistance = cameraRig.Distance;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == firstPointerId)
                firstPosition = eventData.position;
            else if (eventData.pointerId == secondPointerId)
                secondPosition = eventData.position;
            else
                return;

            if (secondPointerId == int.MinValue || cameraRig == null)
                return;

            float currentDistance = Vector2.Distance(firstPosition, secondPosition);
            float screenScale = Mathf.Max(1f, Screen.width);
            float normalizedChange = (currentDistance - startingDistance) / screenScale;
            float worldChange = normalizedChange * 7f * zoomSensitivity;

            cameraRig.SetDistance(startingCameraDistance - worldChange);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == firstPointerId)
            {
                if (secondPointerId != int.MinValue)
                {
                    firstPointerId = secondPointerId;
                    firstPosition = secondPosition;
                    secondPointerId = int.MinValue;
                }
                else
                {
                    firstPointerId = int.MinValue;
                }

                startingDistance = 0f;
                return;
            }

            if (eventData.pointerId == secondPointerId)
            {
                secondPointerId = int.MinValue;
                startingDistance = 0f;
            }
        }

        private void OnDisable()
        {
            ResetPointers();
        }

        private void ResetPointers()
        {
            firstPointerId = int.MinValue;
            secondPointerId = int.MinValue;
            startingDistance = 0f;
        }
    }
}
