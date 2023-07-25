using UnityEngine;
using UnityEngine.InputSystem;

namespace AG.Player
{
    public class PlayerFocus : MonoBehaviour
    {
        private PlayerController _ontroller;

        [Header("Middle Point")]
        [SerializeField] private Transform middlePoint;
        [SerializeField] private float minimalDistanceFromMiddlePoint = .2f;

        [Header("Ratios")]
        [SerializeField] private float horizontalRatio = .9f;
        [SerializeField] private float verticalRatio = 1.3f;

        [Header("Camera")]
        [SerializeField] private Transform cameraFocusPoint;
        [SerializeField] private float focusMaxDistance = 5;
        [SerializeField] private float mouseMaxDistanceReference = 15;

        private Camera _mainCam;

        private void Awake()
        {
            _mainCam = Camera.main;
            TryGetComponent(out _ontroller);
        }

        private void Update()
        {
            SetMouseReferenceValues();
        }

        private void SetMouseReferenceValues()
        {
            var mousePosition = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            _ontroller.onMousePositionUpdate?.Invoke(mousePosition);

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

            _ontroller.onMouseAngleUpdate?.Invoke(mousePointerAngle);
        }

        private void SetCameraFocusPointPosition(Vector2 mousePosition)
        {
            float mouseDistanceFromMiddlePoint = ((mousePosition - (Vector2)middlePoint.position) * new Vector2(horizontalRatio, verticalRatio)).sqrMagnitude;
            float focusDistance = Mathf.Lerp(0, focusMaxDistance, mouseDistanceFromMiddlePoint / (mouseMaxDistanceReference * mouseMaxDistanceReference));

            Vector2 focusPointNewPosition = (mousePosition - (Vector2)middlePoint.position).normalized * focusDistance;
            cameraFocusPoint.position = (Vector2)middlePoint.position + focusPointNewPosition;
        }
    }

}