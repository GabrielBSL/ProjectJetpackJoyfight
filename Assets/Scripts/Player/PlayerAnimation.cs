using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif 

namespace AG.Player
{
    [CustomEditor(typeof(PlayerAnimation))]
    public class PlayerAnimatorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            PlayerAnimation playerAnimator = (PlayerAnimation)target;

            var playerCamera = playerAnimator.GetComponent<PlayerFocus>();

            // Check if the desired component is enabled
            if (!playerCamera.enabled)
            {
                // Show a warning message box
                EditorGUILayout.HelpBox("PlayerAnimation uses PlayerCamera events to calculate bone angles, setting it disabled is not recommended", MessageType.Warning);
            }

            // Draw the rest of the Inspector normally
            DrawDefaultInspector();
        }
    }

    [RequireComponent(typeof(PlayerFocus))]
    public class PlayerAnimation : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Bones")]
        [SerializeField] private Transform spine1;
        [SerializeField] private Transform spine2;
        [SerializeField] private Transform head;

        [Header("Angles")]
        [SerializeField] private Vector2 spine1AngleOpening;
        [SerializeField] private Vector2 spine2AngleOpening;
        [SerializeField] private Vector2 headAngleOpening;
        [SerializeField] private Vector2 angleActivation;

        private Animator _animator;
        private Rigidbody2D _rb2d;

        private bool _facingRight = true;
        private float _mousePointerAngle;

        private void Awake()
        {
            TryGetComponent(out _animator);
            TryGetComponent(out _controller);
            TryGetComponent(out _rb2d);
        }

        private void OnEnable()
        {
            _controller.onHorizontalMovement.AddListener(TranslateHorizontalInput);
            _controller.onMouseAngleUpdate.AddListener(ReceiveMousePointerAngle);
        }
        private void OnDisable()
        {
            _controller.onHorizontalMovement.RemoveListener(TranslateHorizontalInput);
            _controller.onMouseAngleUpdate.RemoveListener(ReceiveMousePointerAngle);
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
                if (_mousePointerAngle < angleActivation.x || _mousePointerAngle > angleActivation.y)
                {
                    FlipPlayer(false);
                }
            }

            else
            {
                if (_mousePointerAngle < 90 - (angleActivation.y - 90) && _mousePointerAngle > -90 + (-90 - angleActivation.x))
                {
                    FlipPlayer(true);
                }
            }

            if (_facingRight)
            {
                lerpAngle = (_mousePointerAngle - angleActivation.x) / (angleActivation.y - angleActivation.x);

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

                if (_mousePointerAngle > 0)
                {
                    lerpAngle = (180 - _mousePointerAngle) / (180 - maxAngleUpward);

                    spine1Angle = Mathf.Lerp(90 + (spine1AngleOpening.y + spine1AngleOpening.x) / 2, 90 + spine1AngleOpening.y, lerpAngle);
                    spine2Angle = Mathf.Lerp((spine2AngleOpening.y + spine2AngleOpening.x) / 2, spine2AngleOpening.y, lerpAngle);
                    headAngle = Mathf.Lerp((headAngleOpening.y + headAngleOpening.x) / 2, headAngleOpening.y, lerpAngle);
                }

                else
                {
                    lerpAngle = (180 + _mousePointerAngle) / (maxAngleDownward + 180);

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
            _animator.SetBool("backwards", currentVelocityHorizontal != 0 && (_facingRight == currentVelocityHorizontal > 0));
        }

        private void TranslateHorizontalInput(float value)
        {
            var isWalkingBackwards = value != 0 && (_facingRight == value > 0);

            _animator.SetFloat("animSpeed", isWalkingBackwards ? 1 : -1);
            _animator.SetFloat("horizontal", Mathf.Abs(value));
            _animator.SetBool("backwards", isWalkingBackwards);
        }

        private void ReceiveMousePointerAngle(float angle)
        {
            _mousePointerAngle = angle;
        }

        private void RevertAnimation()
        {
            _animator.SetFloat("animSpeed", _animator.GetFloat("animSpeed") * -1);
        }
    }

}