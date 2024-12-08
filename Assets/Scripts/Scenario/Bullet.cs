using Main.Common;
using System.Collections;
using UnityEngine;
using Utils.Tween;

namespace Main.Scenario
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        public float Lifetime { get; set; } = 10;
        public float Damage { get; set; } = 1;
        public float Pierce { get; set; } = 0;
        public float Bounce { get; set; } = 0;

        [SerializeField] private TagsEnum[] enemyTags;
        [SerializeField] private TagsEnum[] obstacleTags;

        private Rigidbody2D _rigidbody2D;
        private int _lifetimeTween;

        private void Awake()
        {
            TryGetComponent(out _rigidbody2D);
        }

        private void OnEnable()
        {
            _lifetimeTween = TweenHandler.Callback(Lifetime, () => { gameObject.SetActive(false); });
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            bool isEnemy = false;
            for (int i = 0; i < enemyTags.Length; i++)
            {
                if (collision.CompareTag(Tags.Tag(enemyTags[i])))
                {
                    isEnemy = true; 
                    break;
                }
            }
            
            if (isEnemy)
            {
                collision.TryGetComponent(out Health detectedHealth);
                detectedHealth?.ReceiveDamage(Damage, transform.position);

                if (Pierce <= 0)
                {
                    Deactivate();
                }

                Pierce--;
                return;
            }

            //bool isObstacle = obstacleLayers == (obstacleLayers | (1 << collision.gameObject.layer));

            bool isObstacle = false;
            for (int i = 0; i < enemyTags.Length; i++)
            {
                if (collision.CompareTag(Tags.Tag(obstacleTags[i])))
                {
                    isObstacle = true;
                    break;
                }
            }

            if (isObstacle)
            {
                if (Bounce <= 0)
                {
                    Deactivate();
                    return;
                }

                //Instead of transform.position for closest point reference, we use this calculation to avoid cases where tranform.position is inside wall, causing the normal to be (0, 0)
                Vector3 bulletReferencePoint = transform.position - transform.up * 3;

                // Gets the aproximate normal
                Vector3 collisionPoint = collision.ClosestPoint(bulletReferencePoint);
                Vector2 normal = (bulletReferencePoint - collisionPoint).normalized;

                // Gets the reflected direction
                Vector2 bounceDirection = Vector2.Reflect(_rigidbody2D.velocity.normalized, normal);

                _rigidbody2D.velocity = bounceDirection * _rigidbody2D.velocity.magnitude;
                transform.up = bounceDirection;

                Bounce--;
                return;
            }
        }

        private void Deactivate()
        {
            TweenHandler.StopTween(_lifetimeTween);
            gameObject.SetActive(false);
        }

        public Rigidbody2D Rb2D()
        {
            return _rigidbody2D;
        }
    }
}
