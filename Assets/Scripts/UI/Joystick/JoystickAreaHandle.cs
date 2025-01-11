using Main.Events;
using Main.Events.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Main.UI 
{
    public class JoystickAreaHandle : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Objects")]
        [SerializeField] private RectTransform joystick;
        [SerializeField] private RectTransform joystickHandle;

        [Header("Values")]
        [SerializeField] private float deadZone;
        [SerializeField] private float handleMovementArea;

        private Vector2 _pointerDownPosition;
        private Vector2 _currentJoystickHandlePos;
        private Vector2 _dragDirection;

        private float _currentDragDistance;

        private void Awake()
        {
            joystick.gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            joystick.gameObject.SetActive(true);
            joystick.position = eventData.position;
            joystickHandle.position = eventData.position;
            _pointerDownPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            _dragDirection = eventData.position - _pointerDownPosition;
            _currentJoystickHandlePos = _pointerDownPosition + _dragDirection;

            _currentDragDistance = Vector2.Distance(_currentJoystickHandlePos, _pointerDownPosition);

            if (_currentDragDistance > handleMovementArea)
            {
                joystickHandle.position = _pointerDownPosition + (_dragDirection * handleMovementArea / _currentDragDistance);
            }
            else
            {
                joystickHandle.position = _currentJoystickHandlePos;
            }

            StickMovementEvent stickMovementEvent = new StickMovementEvent(Vector2.zero);

            if (_currentDragDistance > deadZone)
            {
                stickMovementEvent = new StickMovementEvent((_currentJoystickHandlePos - _pointerDownPosition).normalized);
            }

            EventBus.Raise(stickMovementEvent);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            joystick.gameObject.SetActive(false); 
            
            StickMovementEvent stickMovementEvent = new StickMovementEvent(Vector2.zero);
            EventBus.Raise(stickMovementEvent);
        }
    }
}
;