using UnityEngine;
using Utils.Graphics;

namespace AG.Player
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

        private Vector2 _detectioBoxCenter;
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
            _detectioBoxCenter = (Vector2)_boxCollider.bounds.center - _detectionBoxYOffset;
            bool groundDetected = Drawer2D.OverlapBox(_detectioBoxCenter, detectionBoxSize, groundLayer, notDetectedColor, detectedColor);

            _controller.onGround?.Invoke(groundDetected);
        }
    }
}
