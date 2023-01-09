using UnityEngine;
using Utils;

public class PlayerCollision : MonoBehaviour
{
    [HideInInspector] public PlayerController controller;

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

        _detectionBoxYOffset = new Vector2(0, _boxCollider.bounds.extents.y + (detectionBoxSize.y / 2));
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        DetectGround();
    }

    private void DetectGround()
    {
        _detectioBoxCenter = (Vector2)_boxCollider.bounds.center - _detectionBoxYOffset;
        controller.OnGround = Drawing2D.OverlapBox(_detectioBoxCenter, detectionBoxSize, groundLayer, notDetectedColor, detectedColor);
    }
}
