using Main.Events;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils.Tween;

namespace Main.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Inputs")]
        [SerializeField] private InputAction horizontalInput;
        [SerializeField] private InputAction verticalInput;

        [Header("Horizontal")]
        [SerializeField] private float maxHorizontalSpeed = 8;
        [SerializeField, Range(0f, 1f)] private float minHorizontalInput = .25f;
        [SerializeField] private float horizontalAccelerationSpeed = 8;
        [SerializeField] private float horizontalDeaccelerationSpeed = 12;

        [Header("Floating movement")]
        [SerializeField] private float initialVerticalImpulse = 15;
        [SerializeField] private float maxUpperSpeed = 8;
        [SerializeField] private float floatingAcceleration = 12;
        [SerializeField] private float maxFallSpeed = 20;
        [SerializeField] private float gravitationForceOnFloatingEnd = .8f;
        [SerializeField] private float gravitationForceOnFalling =1.5f;

        [Header("Jetpack")]
        [SerializeField] private float jetpackFuelSize = 100;
        [SerializeField] private float jetpackWastePerSec = 20;
        [SerializeField] private float jetpackReplenishmentOnAir = 50;
        [SerializeField] private float jetpackReplenishmentOnGround = 250;
        [SerializeField] private float jetpackReplenishmentDelayAfterUse = .2f;
        [SerializeField] private float jetpackReplenishmentDelayAfterEmpty = .33f;

        [Header("Dash")]
        [SerializeField] private float dashForce = 20;
        [SerializeField] private float horizontalInputOverride = .15f;
        [SerializeField] private float doubleTapDelay = .2f;
        [SerializeField] private float dashDelay = 1.5f;

        private Rigidbody2D rb2d;

        private float _initialGravityScale;
        private float _horizontalDirection = 0;

        private float _currentDashDirection;
        private float _currentJetpackFuel;

        private float _verticalSpeedBonusMultiplier = 1;
        private float _minimalVerticalSpeedBonusMultiplier = .2f;
        private float _verticalSpeedBonusAddtive = 0;

        private float _horizontalSpeedBonusMultiplier = 1;
        private float _minimalHorizontalSpeedBonusMultiplier = .2f;
        private float _horizontalSpeedBonusAddtive = 0;

        private bool _isFloating;
        private bool _isOnGround;
        private bool _isOnDashDelay;
        private bool _isOnDoubleTapDelay;
        private bool _isOnJetpackAirUseDelay;
        private bool _onJetpackReplenishmentDelay;
        private bool _onHorizontalInputOverride;
        private bool _horizontalInputReading = true;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out rb2d);

            horizontalInput.performed += ctx => TranslateHorizontalInput(ctx.ReadValue<float>());
            horizontalInput.canceled += _ => TranslateHorizontalInput(0);

            verticalInput.performed += _ => TranslateVerticalInput(true);
            verticalInput.canceled += _ => TranslateVerticalInput(false);

            _currentJetpackFuel = jetpackFuelSize;
        }

        private void OnEnable()
        {
            horizontalInput.Enable();
            verticalInput.Enable();
            _controller.onGround.AddListener(ReceiveGroundFeedback);
            GameEvents.onStickMovement += TranslateScreenJoystickInput;
            GameEvents.onImpulseButtonStatus += TranslateVerticalInput;
        }

        private void OnDisable()
        {
            horizontalInput.Disable();
            verticalInput.Disable();
            _controller.onGround.RemoveListener(ReceiveGroundFeedback);
            GameEvents.onStickMovement -= TranslateScreenJoystickInput;
            GameEvents.onImpulseButtonStatus -= TranslateVerticalInput;
        }

        private void Start()
        {
            _initialGravityScale = rb2d.gravityScale;

            _controller.onMaxSpeedUpdate?.Invoke(maxHorizontalSpeed);
            _controller.onJetpackMaxTankUpdate?.Invoke(jetpackFuelSize);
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
            if (!_horizontalInputReading || _onHorizontalInputOverride)
            {
                return;
            }

            //Recebe o valor do direcional da esquerda e da direita, traduzindo-os em velocidade horizontal para o personagem em forma de força
            //Verifica a diferença entre a velocidade desejada e a velocidade atual e multiplica o resultado na aplicação da força.
            //Quandto mais perto da velocidade máxima, menor é a força aplicada e quando mais longe, maior é a força

            //O resultado disso é um movimento mais natural do personagem
            float directionReference = _horizontalDirection;

            float targetSpeed = directionReference * (maxHorizontalSpeed + _horizontalSpeedBonusAddtive) * _horizontalSpeedBonusMultiplier;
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
                if(_currentJetpackFuel == 0)
                {
                    _isFloating = false;

                    if (!_onJetpackReplenishmentDelay)
                    {
                        _onJetpackReplenishmentDelay = true;
                        TweenHandler.Callback(jetpackReplenishmentDelayAfterEmpty, () => { _onJetpackReplenishmentDelay = false; });
                    }
                }
                else
                {
                    _currentJetpackFuel = Mathf.Max(_currentJetpackFuel - (jetpackWastePerSec * Time.fixedDeltaTime), 0); 

                    float targetSpeed = (maxUpperSpeed + _verticalSpeedBonusAddtive) * _verticalSpeedBonusMultiplier;
                    float speedDifference = targetSpeed - rb2d.velocity.y;

                    rb2d.AddForce(Vector2.up * (floatingAcceleration * speedDifference));
                }
            }

            else if (_isOnGround)
            {
                _currentJetpackFuel = Mathf.Min(_currentJetpackFuel + (jetpackReplenishmentOnGround * Time.fixedDeltaTime), jetpackFuelSize);

                var gravityMultiplier = rb2d.velocity.y > 0 ? gravitationForceOnFloatingEnd : gravitationForceOnFalling;
                rb2d.gravityScale = _initialGravityScale * gravityMultiplier;

                var fallVelocityClamp = Mathf.Max(rb2d.velocity.y, -maxFallSpeed);
                rb2d.velocity = new Vector2(rb2d.velocity.x, fallVelocityClamp);
            }

            //Special case when the player is on air but not using jetpack
            else
            {
                if (!_onJetpackReplenishmentDelay && !_isOnJetpackAirUseDelay)
                {
                    _currentJetpackFuel = Mathf.Min(_currentJetpackFuel + (jetpackReplenishmentOnAir * Time.fixedDeltaTime), jetpackFuelSize);
                }
            }
            
            _controller.onJetpackCurrentTankUpdate?.Invoke(_currentJetpackFuel);
        }

        private void TranslateScreenJoystickInput(Vector2 direction) 
        {
            TranslateHorizontalInput(Mathf.Clamp(direction.x, -1, 1));
        }

        //Input readers
        private void TranslateHorizontalInput(float value)
        {
            if(MathF.Abs(value) < minHorizontalInput)
            {
                value = 0;
            }

            if (_horizontalDirection == 0)
            {
                if (_isOnDoubleTapDelay && Mathf.Sign(value) == Mathf.Sign(_currentDashDirection) && !_isOnDashDelay)
                {
                    _isOnDashDelay = true;
                    TweenHandler.Callback(dashDelay, () => { _isOnDashDelay = false; });

                    _onHorizontalInputOverride = true;
                    TweenHandler.Callback(horizontalInputOverride, () => { _onHorizontalInputOverride = false; });

                    rb2d.AddForce(Vector2.right * dashForce * Mathf.Sign(_currentDashDirection), ForceMode2D.Impulse);
                }

                if (Mathf.Abs(value) > 0 && !_isOnDoubleTapDelay)
                {
                    _isOnDoubleTapDelay = true;
                    TweenHandler.Callback(doubleTapDelay, () => { _isOnDoubleTapDelay = false; });
                    _currentDashDirection = value;
                }
            }

            _horizontalDirection = value;
            _controller.onHorizontalMovement?.Invoke(_horizontalDirection);
        }

        private void TranslateVerticalInput(bool context)
        {
            if(_currentJetpackFuel == 0)
            {
                return;
            }

            if (_isOnGround && context)
            {
                rb2d.AddForce(Vector2.up * initialVerticalImpulse, ForceMode2D.Impulse);
            }
            else if(!_isOnGround && !context)
            {
                _isOnJetpackAirUseDelay = true;
                TweenHandler.Callback(jetpackReplenishmentDelayAfterUse, () => { _isOnJetpackAirUseDelay = false; });
            }

            _isFloating = context;
        }

        public void AddVerticalSpeedBonusMultiplier(float value)
        {
            _verticalSpeedBonusMultiplier = Mathf.Max(_minimalVerticalSpeedBonusMultiplier, _verticalSpeedBonusMultiplier + value);
        }

        public void AddHorizontalSpeedBonusMultiplier(float value)
        {
            _horizontalSpeedBonusMultiplier = Mathf.Max(_minimalHorizontalSpeedBonusMultiplier, _horizontalSpeedBonusMultiplier + value);
            _controller.onMaxSpeedUpdate?.Invoke((maxHorizontalSpeed + _horizontalSpeedBonusAddtive) * _horizontalSpeedBonusMultiplier);
        }
    }
}