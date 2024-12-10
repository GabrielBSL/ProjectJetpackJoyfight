using Main.Common;
using Main.Scenario;
using UnityEngine;

namespace Main.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteraction : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Detection")]
        [SerializeField] private Vector2 downLeftDetectionBox;
        [SerializeField] private Vector2 upRightDetectionBox;

        [Header("Debug")]
        [SerializeField] private bool showGizmos;
        [SerializeField] private Color notDetectedColor;
        [SerializeField] private Color detectedColor;

        private bool _interactableDetected;

        private void Awake()
        {
            TryGetComponent(out _controller);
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