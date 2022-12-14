using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform middlePoint;

    private PlayerAttack playerAttack;
    private PlayerAnimation playerAnimation;

    public float mousePointerAngle { get; private set; }

    private Camera _mainCam;

    public bool FacingRight = true;

    private void Awake()
    {
        _mainCam = Camera.main;

        TryGetComponent(out playerAttack);
        TryGetComponent(out playerAnimation);

        playerAnimation.controller = this;
        playerAttack.controller = this;
    }

    public Vector2 Middle()
    {
        return middlePoint.position;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SetMousePointerAngle();
        playerAttack.SetWeaponRotation(mousePointerAngle);
    }

    private void SetMousePointerAngle()
    {
        Vector2 mousePos = _mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)middlePoint.position).normalized;

        mousePointerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
}
