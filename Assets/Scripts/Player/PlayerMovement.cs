using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AG.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Inputs")]
        [SerializeField] private InputAction horizontalInput;
        [SerializeField] private InputAction verticalInput;

        [Header("Horizontal")]
        [SerializeField] private float maxHorizontalSpeed = 8;
        [SerializeField] private float horizontalAccelerationSpeed = 8;
        [SerializeField] private float horizontalDeaccelerationSpeed = 12;

        [Header("Vertical")]
        [SerializeField] private float initialVerticalImpulse = 15;
        [SerializeField] private float maxUpperSpeed = 8;
        [SerializeField] private float floatingAcceleration = 12;
        [SerializeField] private float maxFallSpeed = 20;
        [SerializeField] private float gravitationForceOnFloatingEnd = .8f;
        [SerializeField] private float gravitationForceOnFalling =1.5f;

        [Header("Dash")]
        [SerializeField] private float dashForce = 20;
        [SerializeField] private float horizontalInputOverride = .15f;
        [SerializeField] private float doubleTapDelay = .2f;
        [SerializeField] private float dashDelay = 1.5f;

        private Rigidbody2D rb2d;

        private float _initialGravityScale;
        private float _horizontalDirection = 0;

        //Dash Timers
        private float _doubleTapDelayTimer = 0;
        private float _dashDelayTimer = 0;
        private float _horizontalInputOverrideTimer;

        private float _currentDashDirection;

        private bool _isFloating;
        private bool _isOnGround;
        private bool _horizontalInputReading = true;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out rb2d);

            horizontalInput.performed += ctx => TranslateHorizontalInput(ctx.ReadValue<float>());
            horizontalInput.canceled += _ => TranslateHorizontalInput(0);

            verticalInput.performed += _ => TranslateVerticalInput(true);
            verticalInput.canceled += _ => TranslateVerticalInput(false);
        }

        private void OnEnable()
        {
            horizontalInput.Enable();
            verticalInput.Enable();
            _controller.onGround.AddListener(ReceiveGroundFeedback);
        }

        private void OnDisable()
        {
            horizontalInput.Disable();
            verticalInput.Disable();
            _controller.onGround.RemoveListener(ReceiveGroundFeedback);
        }

        private void Start()
        {
            _initialGravityScale = rb2d.gravityScale;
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

        private void ReceiveGroundFeedback(bool onGround)
        {
            _isOnGround = onGround;
        }

        private void SetDesiredHorizontalVelocity()
        {
            if (!_horizontalInputReading || _horizontalInputOverrideTimer > 0)
            {
                return;
            }

            //Recebe o valor do direcional da esquerda e da direita, traduzindo-os em velocidade horizontal para o personagem em forma de força
            //Verifica a diferença entre a velocidade desejada e a velocidade atual e multiplica o resultado na aplicação da força.
            //Quandto mais perto da velocidade máxima, menor é a força aplicada e quando mais longe, maior é a força

            //O resultado disso é um movimento mais natural do personagem
            float directionReference = _horizontalDirection;

            float targetSpeed = directionReference * maxHorizontalSpeed;
            float speedDifference = targetSpeed - rb2d.velocity.x;
            float accelerationRate = Mathf.Sign(rb2d.velocity.x) == MathF.Sign(targetSpeed) && targetSpeed != 0
                ? horizontalAccelerationSpeed
                : horizontalDeaccelerationSpeed;

            rb2d.AddForce(Vector2.right * (accelerationRate * speedDifference));
        }

        private void SetDesiredVerticalVelocity()
        {
            if (_isFloating)
            {
                float targetSpeed = maxUpperSpeed;
                float speedDifference = targetSpeed - rb2d.velocity.y;

                rb2d.AddForce(Vector2.up * (floatingAcceleration * speedDifference));
            }

            else if (_isOnGround)
            {
                var gravityMultiplier = rb2d.velocity.y > 0 ? gravitationForceOnFloatingEnd : gravitationForceOnFalling;
                rb2d.gravityScale = _initialGravityScale * gravityMultiplier;

                var fallVelocityClamp = Mathf.Max(rb2d.velocity.y, -maxFallSpeed);
                rb2d.velocity = new Vector2(rb2d.velocity.x, fallVelocityClamp);
            }
        }

        //Input readers
        private void TranslateHorizontalInput(float value)
        {
            if (_horizontalDirection == 0)
            {
                if (_doubleTapDelayTimer > 0 && Mathf.Sign(value) == Mathf.Sign(_currentDashDirection) && _dashDelayTimer == 0)
                {
                    _dashDelayTimer = dashDelay;
                    _horizontalInputOverrideTimer = horizontalInputOverride;
                    rb2d.AddForce(Vector2.right * dashForce * Mathf.Sign(_currentDashDirection), ForceMode2D.Impulse);
                }

                if (Mathf.Abs(value) > 0 && _doubleTapDelayTimer == 0)
                {
                    _doubleTapDelayTimer = doubleTapDelay;
                    _currentDashDirection = value;
                }
            }

            _horizontalDirection = value;
            _controller.onHorizontalMovement?.Invoke(_horizontalDirection);
        }

        private void TranslateVerticalInput(bool context)
        {
            _isFloating = context;

            if (_isOnGround && context)
            {
                rb2d.AddForce(Vector2.up * initialVerticalImpulse, ForceMode2D.Impulse);
            }
        }
    }

}