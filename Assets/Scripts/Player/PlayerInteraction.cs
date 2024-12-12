using Main.Common;
using Main.Events;
using Main.Scenario;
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

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void OnEnable()
        {
            GameEvents.onInteractionCommand += Interact;
        }

        private void OnDisable()
        {
            GameEvents.onInteractionCommand -= Interact;
        }

        private void FixedUpdate()
        {
            Vector2 size = new Vector2(upRightDetectionBox.x - downLeftDetectionBox.x, upRightDetectionBox.y - downLeftDetectionBox.y);
            Vector2 center = (Vector2)transform.position + (size / 2);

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

                GameEvents.onInteractableDetected(false);
                _interactableDetected = false;
                return;
            }

            _interactableDetected = true;

            if(_lastInteractable == null)
            {
                GameEvents.onInteractableDetected(true);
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

        private void Interact()
        {
            if(_lastInteractable == null)
            {
                return;
            }

            _lastInteractable.Interact(_controller);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Tags.Tag(TagsEnum.Drop)))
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