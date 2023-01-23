using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [HideInInspector] public PlayerController controller;

    [Header("Horizontal")]
    [SerializeField] private float maxHorizontalSpeed;
    [SerializeField] private float horizontalAccelerationSpeed;
    [SerializeField] private float horizontalDeaccelerationSpeed;

    [Header("Vertical")]
    [SerializeField] private float initialVerticalImpulse;
    [SerializeField] private float maxUpperSpeed;
    [SerializeField] private float floatingAcceleration;
    [SerializeField] private float maxFallSpeed;
    [SerializeField] private float gravitationForceOnFloatingEnd;
    [SerializeField] private float gravitationForceOnFalling;

    [Header("Dash")]
    [SerializeField] private float dashForce;
    [SerializeField] private float horizontalInputOverride;
    [SerializeField] private float doubleTapDelay;
    [SerializeField] private float dashDelay;

    private float _initialGravityScale;
    private float _horizontalDirection = 0;

    //Dash Timers
    private float _doubleTapDelayTimer = 0;
    private float _dashDelayTimer = 0;
    private float _horizontalInputOverrideTimer;

    private float _currentDashDirection;

    public bool IsFloating { get; private set; }
    public bool IsDashing { get; private set; }
    public bool HorizontalInputReading { get; private set; } = true;

    private void Start()
    {
        _initialGravityScale = controller.Rigidbody2D().gravityScale;
    }

    private void Update()
    {
        UpdateTimers();
    }

    private void UpdateTimers()
    {
        _doubleTapDelayTimer = Mathf.Max(0, _doubleTapDelayTimer - Time.deltaTime);
        _dashDelayTimer = Mathf.Max(0, _dashDelayTimer - Time.deltaTime);
        _horizontalInputOverrideTimer = Mathf.Max(0, _horizontalInputOverrideTimer - Time.deltaTime);
    }

    private void FixedUpdate()
    {
        //Normal movement
        SetDesiredHorizontalVelocity();
        SetDesiredVerticalVelocity();
    }

    private void SetDesiredHorizontalVelocity()
    {
        if(!HorizontalInputReading || _horizontalInputOverrideTimer > 0)
        {
            return;
        }

        //Recebe o valor do direcional da esquerda e da direita, traduzindo-os em velocidade horizontal para o personagem em forma de força
        //Verifica a diferença entre a velocidade desejada e a velocidade atual e multiplica o resultado na aplicação da força.
        //Quandto mais perto da velocidade máxima, menor é a força aplicada e quando mais longe, maior é a força

        //O resultado disso é um movimento mais natural do personagem
        float directionReference = _horizontalDirection;

        float targetSpeed = directionReference * maxHorizontalSpeed;
        float speedDifference = targetSpeed - controller.Rigidbody2D().velocity.x;
        float accelerationRate = Mathf.Sign(controller.Rigidbody2D().velocity.x) == MathF.Sign(targetSpeed) && targetSpeed != 0
            ? horizontalAccelerationSpeed
            : horizontalDeaccelerationSpeed;

        controller.Rigidbody2D().AddForce(Vector2.right * (accelerationRate * speedDifference));
    }

    private void SetDesiredVerticalVelocity()
    {
        if (IsFloating)
        {
            float targetSpeed = maxUpperSpeed;
            float speedDifference = targetSpeed - controller.Rigidbody2D().velocity.y;

            controller.Rigidbody2D().AddForce(Vector2.up * (floatingAcceleration * speedDifference));
        }

        else if(!controller.OnGround)
        {
            var gravityMultiplier = controller.Rigidbody2D().velocity.y > 0 ? gravitationForceOnFloatingEnd : gravitationForceOnFalling;
            controller.Rigidbody2D().gravityScale = _initialGravityScale * gravityMultiplier;

            var fallVelocityClamp = Mathf.Max(controller.Rigidbody2D().velocity.y, -maxFallSpeed);
            controller.Rigidbody2D().velocity = new Vector2(controller.Rigidbody2D().velocity.x, fallVelocityClamp);
        }
    }

    //Input readers
    public void TranslateHorizontalInput(float value)
    {
        if(_horizontalDirection == 0)
        {
            if (_doubleTapDelayTimer > 0 && Mathf.Sign(value) == Mathf.Sign(_currentDashDirection) && _dashDelayTimer == 0)
            {
                _dashDelayTimer = dashDelay;
                _horizontalInputOverrideTimer = horizontalInputOverride;
                controller.Rigidbody2D().AddForce(Vector2.right * dashForce * Mathf.Sign(_currentDashDirection), ForceMode2D.Impulse);
            }

            if (Mathf.Abs(value) > 0 && _doubleTapDelayTimer == 0)
            {
                _doubleTapDelayTimer = doubleTapDelay;
                _currentDashDirection = value;
            }
        }

        _horizontalDirection = value;
    }

    public void TranslateVerticalInput(bool context)
    {
        IsFloating = context;

        if(controller.OnGround && context)
        {
            controller.Rigidbody2D().AddForce(Vector2.up * initialVerticalImpulse, ForceMode2D.Impulse);
        }
    }
}
