using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInputs inputActions;

    [SerializeField] private Transform shouderPoint;
    [SerializeField] private Transform middlePoint;
    [SerializeField] private float minimalDistanceFromShouderPoint = .2f;

    private PlayerAttack playerAttack;
    private PlayerAnimation playerAnimation;
    private PlayerMovement playerMovement;

    private Camera _mainCam;
    private Vector2 _mousePosition;

    private Rigidbody2D _rigidbody2D;
    public float mousePointerAngle { get; private set; }

    [HideInInspector] public bool FacingRight = true;
    [HideInInspector] public bool OnGround = true;

    private void Awake()
    {
        inputActions = new PlayerInputs();

        inputActions.Character.Horizontal_Movement.performed += ctx => ReceiveHorizontalInput(ctx.ReadValue<float>());
        inputActions.Character.Horizontal_Movement.canceled += _ => ReceiveHorizontalInput(0);

        inputActions.Character.Weapon_Shoot.performed += _ => ReceiveWeaponShootInput(true);
        inputActions.Character.Weapon_Shoot.canceled += _ => ReceiveWeaponShootInput(false);

        _mainCam = Camera.main;

        TryGetComponent(out playerAttack);
        TryGetComponent(out playerAnimation);
        TryGetComponent(out playerMovement);

        playerAnimation.controller = this;
        playerAttack.controller = this;
        playerMovement.controller = this;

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
    private void ReceiveWeaponShootInput(bool context)
    {
        playerAttack.InterpretWeaponShoot(context);
    }

    void Update()
    {
        SetMousePointerAngle();
        playerAttack.SetWeaponRotation(_mousePosition);
    }

    public void NotifyFlip(bool isRight)
    {
        FacingRight = isRight;
        playerAttack.FlipWeapon(isRight);

        if(Mathf.Abs(playerMovement.CurrentSpeed()) > .1f && OnGround)
        {
            playerAnimation.RevertAnimation();
        }
    }

    private void SetMousePointerAngle()
    {
        _mousePosition = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if ((_mousePosition - (Vector2)middlePoint.position).sqrMagnitude < Mathf.Pow(minimalDistanceFromShouderPoint, 2))
        {
            return;
        }

        Vector2 direction = (_mousePosition - (Vector2)middlePoint.position).normalized;
        mousePointerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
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
