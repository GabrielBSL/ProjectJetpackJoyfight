using Main.Common;
using Main.Events;
using Main.Events.UI;
using Main.Scenario;
using Main.UI;
using System;
using UnityEngine;

namespace Main.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteraction : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Detection")]
        [SerializeField] private LayerMask interactableLayer;
        [SerializeField] private Vector2 downLeftDetectionBox;
        [SerializeField] private Vector2 upRightDetectionBox;

        [Header("Debug")]
        [SerializeField] private bool showGizmos;
        [SerializeField] private Color notDetectedColor;
        [SerializeField] private Color detectedColor;

        private Interactable _lastInteractable;
        private bool _interactableDetected;

        private Vector2 _downLeft;
        private Vector2 _upRight;

        private void Awake()
        {
            TryGetComponent(out _controller);

            _downLeft = downLeftDetectionBox;
            _upRight = upRightDetectionBox;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ActionButtonCommandEvent>(Interact);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ActionButtonCommandEvent>(Interact);
        }

        private void FixedUpdate()
        {
            Vector2 size = new Vector2(_upRight.x - _downLeft.x, _upRight.y - _downLeft.y);
            Vector2 center = (Vector2)transform.position + (_upRight + _downLeft) / 2;

            Collider2D[] hit = Physics2D.OverlapBoxAll(center, size, 0, interactableLayer);

            float closestDistance = float.MaxValue;
            int closestIndex = -1;

            if (hit.Length == 0)
            {
                if(_lastInteractable != null)
                {
                    _lastInteractable.Highlight(false);
                    _lastInteractable = null;
                }

                CanvasManager.instance?.ReceiveInteractionUpdate(false);
                _controller.onInteractableDetected?.Invoke(false);

                _interactableDetected = false;
                return;
            }

            _interactableDetected = true;

            if(_lastInteractable == null)
            {
                CanvasManager.instance?.ReceiveInteractionUpdate(true);
                _controller.onInteractableDetected?.Invoke(true);
            }

            for (int i = 0; i < hit.Length; i++)
            {
                float sqrDistance = (transform.position - hit[i].transform.position).sqrMagnitude;

                if (sqrDistance < closestDistance)
                {
                    closestDistance = sqrDistance;
                    closestIndex = i;
                }
            }

            for (int i = 0; i < hit.Length; i++)
            {
                hit[i].TryGetComponent(out Interactable currentInteractable);

                if(currentInteractable == null)
                {
                    Debug.LogWarning(hit[i].name + " is from interactable layer but does not contain a interactable component");
                    continue;
                }

                currentInteractable.Highlight(i == closestIndex);
                if (i == closestIndex)
                {
                   _lastInteractable = currentInteractable;
                }
            }
        }

        private void Interact(ActionButtonCommandEvent eventData)
        {
            if(_lastInteractable == null || !eventData.pressed)
            {
                return;
            }

            _lastInteractable.Interact(_controller);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Tags.ToString(TagsEnum.Drop)))
            {
                collision.TryGetComponent(out Drop drop);

                if(drop == null)
                {
                    return;
                }

                drop.Pickup(_controller);
            }
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
            {
                return;
            }

            Gizmos.color = _interactableDetected ? detectedColor : notDetectedColor;

            Vector2 globalDownLeft = (Vector2)transform.position + downLeftDetectionBox;
            Vector2 globalUpRight = (Vector2)transform.position + upRightDetectionBox;
        
            Gizmos.DrawLine(globalDownLeft, new Vector2(globalDownLeft.x, globalUpRight.y));
            Gizmos.DrawLine(globalDownLeft, new Vector2(globalUpRight.x, globalDownLeft.y));
            Gizmos.DrawLine(globalUpRight, new Vector2(globalDownLeft.x, globalUpRight.y));
            Gizmos.DrawLine(globalUpRight, new Vector2(globalUpRight.x, globalDownLeft.y));
        }
    }
}