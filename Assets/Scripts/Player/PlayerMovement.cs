using Main.Events;
using Main.Events.UI;
using System;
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

        private bool _floating;
        private bool _onGround;
        private bool _onDashDelay;
        private bool _onDoubleTapDelay;
        private bool _jetpackLocked;
        private bool _totallyLocked;
        private bool _onJetpackAirUseDelay;
        private bool _onJetpackReplenishmentDelay;
        private bool _onHorizontalInputOverride;
        private bool _horizontalInputReading = true;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out rb2d);

            horizontalInput.performed += ctx => TranslateHorizontalInput(ctx.ReadValue<float>());
            horizontalInput.canceled += _ => TranslateHorizontalInput(0);

            verticalInput.performed += _ => TranslateVerticalInput(new ActionButtonCommandEvent(true));
            verticalInput.canceled += _ => TranslateVerticalInput(new ActionButtonCommandEvent(false));

            _currentJetpackFuel = jetpackFuelSize;
        }

        private void OnEnable()
        {
            horizontalInput.Enable();
            verticalInput.Enable();
            _controller.onGround.AddListener(ReceiveGroundFeedback);
            _controller.onInteractableDetected.AddListener(ReceiveInteractableStatus);

            EventBus.Subscribe<StickMovementEvent>(TranslateScreenJoystickInput);
            EventBus.Subscribe<ActionButtonCommandEvent>(TranslateVerticalInput);
            EventBus.Subscribe<CinematicUIEvent>(LockPlayerDuringCinematic);
        }

        private void OnDisable()
        {
            horizontalInput.Disable();
            verticalInput.Disable();
            _controller.onGround.RemoveListener(ReceiveGroundFeedback);
            _controller.onInteractableDetected.RemoveListener(ReceiveInteractableStatus);

            EventBus.Unsubscribe<StickMovementEvent>(TranslateScreenJoystickInput);
            EventBus.Unsubscribe<ActionButtonCommandEvent>(TranslateVerticalInput);
            EventBus.Unsubscribe<CinematicUIEvent>(LockPlayerDuringCinematic);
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
            _onGround = onGround;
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
            if (_floating)
            {
                if(_currentJetpackFuel == 0)
                {
                    _floating = false;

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

            else if (_onGround)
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
                if (!_onJetpackReplenishmentDelay && !_onJetpackAirUseDelay)
                {
                    _currentJetpackFuel = Mathf.Min(_currentJetpackFuel + (jetpackReplenishmentOnAir * Time.fixedDeltaTime), jetpackFuelSize);
                }
            }
            
            _controller.onJetpackCurrentTankUpdate?.Invoke(_currentJetpackFuel);
        }

        private void TranslateScreenJoystickInput(StickMovementEvent eventData) 
        {
            TranslateHorizontalInput(Mathf.Clamp(eventData.direction.x, -1, 1));
        }

        //Input readers
        private void TranslateHorizontalInput(float value)
        {
            if(MathF.Abs(value) < minHorizontalInput || _totallyLocked)
            {
                value = 0;
            }

            if (_horizontalDirection == 0)
            {
                if (_onDoubleTapDelay && Mathf.Sign(value) == Mathf.Sign(_currentDashDirection) && !_onDashDelay)
                {
                    _onDashDelay = true;
                    TweenHandler.Callback(dashDelay, () => { _onDashDelay = false; });

                    _onHorizontalInputOverride = true;
                    TweenHandler.Callback(horizontalInputOverride, () => { _onHorizontalInputOverride = false; });

                    rb2d.AddForce(Vector2.right * dashForce * Mathf.Sign(_currentDashDirection), ForceMode2D.Impulse);
                }

                if (Mathf.Abs(value) > 0 && !_onDoubleTapDelay)
                {
                    _onDoubleTapDelay = true;
                    TweenHandler.Callback(doubleTapDelay, () => { _onDoubleTapDelay = false; });
                    _currentDashDirection = value;
                }
            }

            _horizontalDirection = value;
            _controller.onHorizontalMovement?.Invoke(_horizontalDirection);
        }

        private void TranslateVerticalInput(ActionButtonCommandEvent eventData)
        {
            if(_currentJetpackFuel == 0)
            {
                return;
            }

            if (_onGround && eventData.pressed && !_jetpackLocked && !_totallyLocked)
            {
                rb2d.AddForce(Vector2.up * initialVerticalImpulse, ForceMode2D.Impulse);
            }
            else if(!_onGround && !eventData.pressed)
            {
                _onJetpackAirUseDelay = true;
                TweenHandler.Callback(jetpackReplenishmentDelayAfterUse, () => { _onJetpackAirUseDelay = false; });
            }

            _floating = eventData.pressed && !_jetpackLocked && !_totallyLocked;
        }

        private void LockPlayerDuringCinematic(CinematicUIEvent eventData)
        {
            _totallyLocked = eventData.activating;

            if(_totallyLocked)
            {
                _horizontalDirection = 0;
                _controller.onHorizontalMovement?.Invoke(_horizontalDirection);
            }
        }

        private void ReceiveInteractableStatus(bool detected)
        {
            _jetpackLocked = detected;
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