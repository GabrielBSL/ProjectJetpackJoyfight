using AG.Scenario.VFX;
using UnityEngine;
using Utils.Objects;
using Utils.Tween;

namespace AG.Enemy
{
    [RequireComponent(typeof(EnemyController), typeof(Rigidbody2D))]
    public class EnemyAnimation : MonoBehaviour
    {
        private EnemyController _controller;

        [Header("Main")]
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer[] renderers;

        [Header("On Hit")]
        [SerializeField] private Material hitMaterial;
        [SerializeField] private float hitBlinkDuration;

        [Header("On Death Effect")]
        [SerializeField] private SingleParticleEffect deathParticleEffect;

        private AnimationCallback _animationCallback;
        private Rigidbody2D _rigidbody2D;
        private Material _normalMaterial;
        private Color[] _originalColors;

        private bool _normalAnimations = true;
        private bool _facingRight;

        protected virtual void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out _rigidbody2D);

            _normalMaterial = renderers[0].material;
            _originalColors = new Color[renderers.Length];

            for (int i = 0; i < renderers.Length; i++)
            {
                _originalColors[i] = renderers[i].color;
            }

            animator.TryGetComponent(out _animationCallback);
        }

        private void OnEnable()
        {
            _animationCallback.eventCallback.AddListener(ReceiveAttackAnimationCallback);
            _animationCallback.endAnimation += ReceiveEndAnimation;
            _controller.PlayAnimation += PlaySpecialAnimation;
            _controller.onReceiveHit += StartBlink;
            _controller.onDeath += ReceiveDeathConfirmation;
        }
        private void OnDisable()
        {
            _animationCallback.eventCallback.RemoveListener(ReceiveAttackAnimationCallback);
            _animationCallback.endAnimation -= ReceiveEndAnimation;
            _controller.PlayAnimation -= PlaySpecialAnimation;
            _controller.onReceiveHit -= StartBlink;
            _controller.onDeath -= ReceiveDeathConfirmation;
        }

        private void FixedUpdate()
        {
            PlayNormalAnimation();
        }

        private void PlayNormalAnimation()
        {
            if (!_normalAnimations)
            {
                return;
            }

            if(Mathf.Abs(_rigidbody2D.velocity.x) < .01f)
            {
                animator.Play("idle");
                return;
            }

            animator.Play("walk");

            if(_rigidbody2D.velocity.x > .01f && !_facingRight)
            {
                _facingRight = true;
                transform.eulerAngles = Vector3.one;
            }
            else if(_rigidbody2D.velocity.x < -.01f && _facingRight)
            {
                _facingRight = false;
                transform.eulerAngles = new Vector3(-1, 1, 1);
            }
        }

        private void PlaySpecialAnimation(string animationName)
        {
            _normalAnimations = false;
            animator.Play(animationName, 0, 0f);
        }

        private void ReceiveEndAnimation()
        {
            _normalAnimations = true;
            _controller.LockMovement?.Invoke(false);
        }

        private void ReceiveDeathConfirmation()
        {
            var deathEffect = PoolingHandler.Queue<SingleParticleEffect>(deathParticleEffect.gameObject, PoolKey.enemyDeathEffect, transform.position);
            deathEffect.Play();
        }

        private void StartBlink(float healthRatio)
        {
            ApplyBlinkEffect(hitMaterial, new Color(1, healthRatio, healthRatio));
            TweenHandler.CallbackReceiver(hitBlinkDuration, () => { ApplyBlinkEffect(_normalMaterial); });
        }

        private void ApplyBlinkEffect(Material materialToApply)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].color = _originalColors[i];
                renderers[i].material = materialToApply;
            }
        }
        private void ApplyBlinkEffect(Material materialToApply, Color color)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].color = color;
                renderers[i].material = materialToApply;
            }
        }

        private void ReceiveAttackAnimationCallback(int id)
        {
            _controller.attackAnimationCallback?.Invoke(id);
        }
    }
}
