using Main.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Main.Player
{
    public class PlayerFocus : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Middle Point")]
        [SerializeField] private Transform middlePoint;
        [SerializeField] private float minimalDistanceFromMiddlePoint = .2f;

        [Header("Ratios")]
        [SerializeField] private float horizontalRatio = .9f;
        [SerializeField] private float verticalRatio = 1.3f;

        [Header("Detection")]
        [SerializeField] private Transform cameraFocusPoint;
        [SerializeField] private float focusMaxDistance = 5;
        [SerializeField] private float mouseMaxDistanceReference = 15;

        private Camera _mainCam;

        private void Awake()
        {
            _mainCam = Camera.main;
            TryGetComponent(out _controller);
        }

        private void Update()
        {
            SetMouseReferenceValues();
        }

        private void SetMouseReferenceValues()
        {
            var mousePosition = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            GetMouseAngle(mousePosition);
            SetCameraFocusPointPosition(mousePosition);
        }

        private void GetMouseAngle(Vector2 mousePosition)
        {
            if ((mousePosition - (Vector2)middlePoint.position).sqrMagnitude < Mathf.Pow(minimalDistanceFromMiddlePoint, 2))
            {
                return;
            }

            Vector2 direction = (mousePosition - (Vector2)middlePoint.position).normalized;
            var mousePointerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            _controller.onFocusPointUpdate?.Invoke(mousePointerAngle);
        }

        private void SetCameraFocusPointPosition(Vector2 mousePosition)
        {
            float mouseDistanceFromMiddlePoint = ((mousePosition - (Vector2)middlePoint.position) * new Vector2(horizontalRatio, verticalRatio)).sqrMagnitude;
            float focusDistance = Mathf.Lerp(0, focusMaxDistance, mouseDistanceFromMiddlePoint / (mouseMaxDistanceReference * mouseMaxDistanceReference));

            Vector2 focusPointNewPosition = (mousePosition - (Vector2)middlePoint.position).normalized * focusDistance;
            cameraFocusPoint.position = (Vector2)middlePoint.position + focusPointNewPosition;
        }

        public Transform CameraFocusTranform() 
        {
            return cameraFocusPoint;
        }
    }
}