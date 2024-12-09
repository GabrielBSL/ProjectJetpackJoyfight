using UnityEngine;
using Utils.Graphics;

namespace Main.Player
{
    public class PlayerCollision : MonoBehaviour
    {
        private PlayerController _controller;

        private BoxCollider2D _boxCollider;

        [Header("Geral")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Color notDetectedColor;
        [SerializeField] private Color detectedColor;

        [Header("Ground")]
        [SerializeField] private Vector2 detectionBoxSize;

        private Vector2 _detectionBoxCenter;
        private Vector2 _detectionBoxYOffset;

        private void Awake()
        {
            TryGetComponent(out _boxCollider);
            TryGetComponent(out _controller);

            _detectionBoxYOffset = new Vector2(0, _boxCollider.bounds.extents.y + (detectionBoxSize.y / 2));
        }

        // Update is called once per frame
        private void FixedUpdate()
        {
            DetectGround();
        }

        private void DetectGround()
        {
            _detectionBoxCenter = (Vector2)_boxCollider.bounds.center - _detectionBoxYOffset;
            bool groundDetected = Physics2DDrawer.OverlapBox(_detectionBoxCenter, detectionBoxSize, groundLayer, notDetectedColor, detectedColor);

            _controller.onGround?.Invoke(groundDetected);
        }

        private void OnDrawGizmos()
        {
            if (Application.isPlaying)
            {
                return;
            }

            TryGetComponent(out _boxCollider);

            _detectionBoxYOffset = new Vector2(0, _boxCollider.bounds.extents.y + (detectionBoxSize.y / 2));
            _detectionBoxCenter = (Vector2)_boxCollider.bounds.center - _detectionBoxYOffset;

            Gizmos.color = notDetectedColor;
            Gizmos.DrawWireCube(_detectionBoxCenter, detectionBoxSize);
        }
    }
}
