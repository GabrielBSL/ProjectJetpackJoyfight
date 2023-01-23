using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInputs inputActions;

    [Header("Shouder")]
    [SerializeField] private Transform shouderPoint;
    [SerializeField] private Transform middlePoint;
    [SerializeField] private float minimalDistanceFromShouderPoint = .2f;

    [Header("Camera")]
    [SerializeField] private Transform cameraFocusPoint;
    [SerializeField] private float focusMaxDistance;
    [SerializeField] private float mouseMaxDistanceReference;

    private PlayerAttack playerAttack;
    private PlayerAnimation playerAnimation;
    private PlayerMovement playerMovement;
    private PlayerCollision playerCollision;
    private PlayerHealth playerHealth;

    private Camera _mainCam;
    private Vector2 _mousePosition;

    private Rigidbody2D _rigidbody2D;
    public float mousePointerAngle { get; private set; }

    public bool FacingRight { get; set; } = true;
    public bool OnGround { get; set; } = true;

    private void Awake()
    {
        inputActions = new PlayerInputs();

        inputActions.Character.Horizontal_Movement.performed += ctx => ReceiveHorizontalInput(ctx.ReadValue<float>());
        inputActions.Character.Horizontal_Movement.canceled += _ => ReceiveHorizontalInput(0);

        inputActions.Character.Vertical_Movement.performed += _ => ReceiveVerticalInput(true);
        inputActions.Character.Vertical_Movement.canceled += _ => ReceiveVerticalInput(false);

        inputActions.Character.Weapon_Shoot.performed += _ => ReceiveWeaponShootInput(true);
        inputActions.Character.Weapon_Shoot.canceled += _ => ReceiveWeaponShootInput(false);

        _mainCam = Camera.main;

        TryGetComponent(out playerAttack);
        TryGetComponent(out playerAnimation);
        TryGetComponent(out playerMovement);
        TryGetComponent(out playerCollision);
        TryGetComponent(out playerHealth);

        playerAttack.controller = this;
        playerAnimation.controller = this;
        playerMovement.controller = this;
        playerCollision.controller = this;
        playerHealth.controller = this;

        TryGetComponent(out _rigidbody2D);
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    //INPUT FUCTIONS
    private void ReceiveHorizontalInput(float value)
    {
        playerMovement.TranslateHorizontalInput(value);
        playerAnimation.TranslateHorizontalInput(value);
    }

    private void ReceiveVerticalInput(bool context)
    {
        playerMovement.TranslateVerticalInput(context);
    }

    private void ReceiveWeaponShootInput(bool context)
    {
        playerAttack.InterpretWeaponShoot(context);
    }

    void Update()
    {
        SetMouseReferenceValues();
        playerAttack.SetWeaponRotation(_mousePosition);
    }

    public void NotifyFlip(bool isRight)
    {
        FacingRight = isRight;
        playerAttack.FlipWeapon(isRight);
        playerAnimation.RevertAnimation();
    }

    private void SetMouseReferenceValues()
    {
        _mousePosition = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        GetMouseAngle();
        SetCameraFocusPointPosition();
    }

    private void GetMouseAngle()
    {
        if ((_mousePosition - (Vector2)middlePoint.position).sqrMagnitude < Mathf.Pow(minimalDistanceFromShouderPoint, 2))
        {
            return;
        }

        Vector2 direction = (_mousePosition - (Vector2)middlePoint.position).normalized;
        mousePointerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void SetCameraFocusPointPosition()
    {
        float mouseDistanceFromMiddlePoint = (_mousePosition - (Vector2)middlePoint.position).sqrMagnitude;
        float focusDistance = Mathf.Lerp(0, focusMaxDistance, mouseDistanceFromMiddlePoint / (mouseMaxDistanceReference * mouseMaxDistanceReference));

        Vector2 focusPointNewPosition = (_mousePosition - (Vector2)middlePoint.position).normalized * focusDistance;
        cameraFocusPoint.position = (Vector2)middlePoint.position + focusPointNewPosition;
    }


    //GETS
    public Vector2 Shoulder()
    {
        return shouderPoint.position;
    }
    public Vector2 Middle()
    {
        return middlePoint.position;
    }
    public Rigidbody2D Rigidbody2D()
    {
        return _rigidbody2D;
    }
}
