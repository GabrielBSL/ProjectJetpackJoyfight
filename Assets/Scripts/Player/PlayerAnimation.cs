using UnityEngine;
using System.Collections;
using Main.Scenario.VFX;
using Utils.Objects;




#if UNITY_EDITOR
using UnityEditor;
#endif 

namespace Main.Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Rendering")]
        [SerializeField] private GameObject renderParent;

        [Header("Bones")]
        [SerializeField] private Transform spine1;
        [SerializeField] private Transform spine2;
        [SerializeField] private Transform head;

        [Header("Angles")]
        [SerializeField] private Vector2 spine1AngleOpening;
        [SerializeField] private Vector2 spine2AngleOpening;
        [SerializeField] private Vector2 headAngleOpening;
        [SerializeField] private Vector2 angleActivation;

        [Header("Damage")]
        [SerializeField] private float flickeringPerSecondFirstHalf = .05f;
        [SerializeField] private float flickeringPerSecondSecondHalf = .025f;

        [Header("VFX")]
        [SerializeField] private SingleParticleEffect damageVFX;

        private Animator _animator;
        private Rigidbody2D _rb2d;

        private bool _facingRight = true;
        private float _targetPointerAngle;
        private float _walkMaxSpeedReference;

        private void Awake()
        {
            TryGetComponent(out _animator);
            TryGetComponent(out _controller);
            TryGetComponent(out _rb2d);
        }

        private void OnEnable()
        {
            _controller.onDamageTaken.AddListener(ReceiveDamageTaken);
            _controller.onHorizontalMovement.AddListener(TranslateHorizontalInput);
            _controller.onFocusPointUpdate.AddListener(ReceiveFocusPointAngle);
            _controller.onMaxSpeedUpdate.AddListener(ReceiveMaxSpeedUpdate);
            _controller.onGround.AddListener(ReceiveOnGroundUpdate);
        }
        private void OnDisable()
        {
            _controller.onDamageTaken.RemoveListener(ReceiveDamageTaken);
            _controller.onHorizontalMovement.RemoveListener(TranslateHorizontalInput);
            _controller.onFocusPointUpdate.RemoveListener(ReceiveFocusPointAngle);
            _controller.onMaxSpeedUpdate.RemoveListener(ReceiveMaxSpeedUpdate);
            _controller.onGround.RemoveListener(ReceiveOnGroundUpdate);
        }

        // Update is called once per frame
        void Update()
        {
            SetBonesAnglesAndCharRotation();
        }

        private void FixedUpdate()
        {
            _animator.SetFloat("vertical", _rb2d.velocity.y);
        }

        private void SetBonesAnglesAndCharRotation()
        {
            float lerpAngle;

            if (_facingRight)
            {
                if (_targetPointerAngle < angleActivation.x || _targetPointerAngle > angleActivation.y)
                {
                    FlipPlayer(false);
                }
            }

            else
            {
                if (_targetPointerAngle < 90 - (angleActivation.y - 90) && _targetPointerAngle > -90 + (-90 - angleActivation.x))
                {
                    FlipPlayer(true);
                }
            }

            if (_facingRight)
            {
                lerpAngle = (_targetPointerAngle - angleActivation.x) / (angleActivation.y - angleActivation.x);

                spine1.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(90 + spine1AngleOpening.x, 90 + spine1AngleOpening.y, lerpAngle));
                spine2.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(spine2AngleOpening.x, spine2AngleOpening.y, lerpAngle));
                head.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(headAngleOpening.x, headAngleOpening.y, lerpAngle));
            }
            else
            {
                var maxAngleUpward = 90 - (angleActivation.y - 90);
                var maxAngleDownward = -90 + (-90 - angleActivation.x);

                float spine1Angle;
                float spine2Angle;
                float headAngle;

                if (_targetPointerAngle > 0)
                {
                    lerpAngle = (180 - _targetPointerAngle) / (180 - maxAngleUpward);

                    spine1Angle = Mathf.Lerp(90 + (spine1AngleOpening.y + spine1AngleOpening.x) / 2, 90 + spine1AngleOpening.y, lerpAngle);
                    spine2Angle = Mathf.Lerp((spine2AngleOpening.y + spine2AngleOpening.x) / 2, spine2AngleOpening.y, lerpAngle);
                    headAngle = Mathf.Lerp((headAngleOpening.y + headAngleOpening.x) / 2, headAngleOpening.y, lerpAngle);
                }

                else
                {
                    lerpAngle = (180 + _targetPointerAngle) / (maxAngleDownward + 180);

                    spine1Angle = Mathf.Lerp(90 + spine1AngleOpening.x, 90 + (spine1AngleOpening.y + spine1AngleOpening.x) / 2, 1 - lerpAngle);
                    spine2Angle = Mathf.Lerp(spine2AngleOpening.x, (spine2AngleOpening.y + spine2AngleOpening.x) / 2, 1 - lerpAngle);
                    headAngle = Mathf.Lerp(headAngleOpening.x, (headAngleOpening.y + headAngleOpening.x) / 2, 1 - lerpAngle);
                }

                spine1.localEulerAngles = new Vector3(0, 0, spine1Angle);
                spine2.localEulerAngles = new Vector3(0, 0, spine2Angle);
                head.localEulerAngles = new Vector3(0, 0, headAngle);
            }
        }

        private void FlipPlayer(bool isRight)
        {
            _controller.onCharacterFlip?.Invoke(isRight);
            _facingRight = isRight;

            RevertAnimation();
            transform.eulerAngles = new Vector3(0, 180 - (isRight ? 180 : 0), 0);

            var currentVelocityHorizontal = _rb2d.velocity.x;
            _animator.SetBool("forwards", currentVelocityHorizontal != 0 && (_facingRight == currentVelocityHorizontal > 0));
        }

        private void TranslateHorizontalInput(float value)
        {
            var isWalkingForwards = value != 0 && (_facingRight == value > 0);
            float absValue = Mathf.Abs(value);
            float newWalkAnimSpeed = _walkMaxSpeedReference * absValue / _walkMaxSpeedReference;

            newWalkAnimSpeed *= isWalkingForwards ? 1 : -1;
            if(newWalkAnimSpeed == 0)
            {
                newWalkAnimSpeed = 1;
            }

            _animator.SetFloat("walkSpeed", newWalkAnimSpeed);
            _animator.SetFloat("horizontal", absValue);
            _animator.SetBool("forwards", isWalkingForwards);
        }

        private void ReceiveDamageTaken(float invincibilityDuration, Vector2 contactPoint)
        {
            var damageVFXObject = PoolingHandler.Queue<SingleParticleEffect>(this, damageVFX.gameObject, contactPoint);
            damageVFXObject.Play();

            StartCoroutine(FlickeringCoroutine(invincibilityDuration));
        }

        private IEnumerator FlickeringCoroutine(float invincibilityDuration)
        {
            float timePassed = 0;
            float halfDuration = invincibilityDuration / 2;
            bool renderStatus = true;

            while (timePassed < halfDuration)
            {
                renderStatus = !renderStatus;
                renderParent.SetActive(renderStatus);
                _controller.onPlayerRenderUpdate?.Invoke(renderStatus);

                yield return new WaitForSeconds(flickeringPerSecondFirstHalf);
                timePassed += flickeringPerSecondFirstHalf;
            }

            while (timePassed < invincibilityDuration)
            {
                renderStatus = !renderStatus;

                renderParent.SetActive(renderStatus);
                _controller.onPlayerRenderUpdate?.Invoke(renderStatus);

                yield return new WaitForSeconds(flickeringPerSecondSecondHalf);
                timePassed += flickeringPerSecondSecondHalf;
            }

            renderParent.SetActive(true);
            _controller.onPlayerRenderUpdate?.Invoke(true);
        }

        private void ReceiveFocusPointAngle(float angle)
        {
            _targetPointerAngle = angle;
        }

        private void ReceiveMaxSpeedUpdate(float newMaxSpeed)
        {
            _walkMaxSpeedReference = newMaxSpeed;
        }

        private void ReceiveOnGroundUpdate(bool isOnGround)
        {
            _animator.SetBool("onGround", isOnGround);
        }

        private void RevertAnimation()
        {
            _animator.SetFloat("walkSpeed", _animator.GetFloat("walkSpeed") * -1);
        }
    }

}