using System.Collections;
using UnityEngine;
using Utils.Tween;

namespace AG.Scenario
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        public float Lifetime { get; set; } = 10;
        public float Damage { get; set; } = 1;

        [SerializeField] private LayerMask targetLayers;

        private Rigidbody2D _rigidbody2D;
        private int _lifetimeTween;

        private void Awake()
        {
            TryGetComponent(out _rigidbody2D);
        }

        private void OnEnable()
        {
            _lifetimeTween = TweenHandler.CallbackReceiver(Lifetime, () => { gameObject.SetActive(false); });
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            bool isValidTarget = targetLayers == (targetLayers | (1 << collision.gameObject.layer));

            if (isValidTarget)
            {
                TweenHandler.StopTween(_lifetimeTween);
                collision.TryGetComponent(out Health detectedHealth);
                detectedHealth?.ReceiveDamage(Damage);

                gameObject.SetActive(false);
            }
        }

        public Rigidbody2D Rb2D()
        {
            return _rigidbody2D;
        }
    }
}
