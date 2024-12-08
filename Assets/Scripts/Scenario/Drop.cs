using Main.Common;
using Main.Effects;
using Main.Player;
using Unity.VisualScripting;
using UnityEngine;

namespace Main.Scenario
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Drop : MonoBehaviour
    {
        [SerializeField] private Effect pickupEffect;

        [Header("Behavior")]
        [SerializeField] private float horizontalDeaceleration;
        [SerializeField] private float maxVerticalFallVelocity = -10f;
        [SerializeField] private float groundDistance = .5f;

        private Rigidbody2D _rb2d;
        private bool _picked;

        private void Awake()
        {
            TryGetComponent(out _rb2d);
        }

        private void FixedUpdate()
        {
            if(Mathf.Abs(_rb2d.velocity.x) > 0)
            {
                float newXVelocity = _rb2d.velocity.x + (horizontalDeaceleration * Time.fixedDeltaTime * Mathf.Sign(_rb2d.velocity.x) * -1);
                if(Mathf.Sign(_rb2d.velocity.x) != Mathf.Sign(newXVelocity))
                {
                    newXVelocity = 0;
                }

                _rb2d.velocity = new Vector2(newXVelocity, Mathf.Max(_rb2d.velocity.y, maxVerticalFallVelocity));
            }
        }

        public void Pickup(PlayerController player)
        {
            if (_picked)
            {
                return;
            }

            pickupEffect.ApplyEffect(player);
            _picked = true;

            gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(!collision.CompareTag(Tags.Tag(TagsEnum.Ground)))
            {
                return;
            }

            Vector3 dropReferencePoint = transform.position + new Vector3(0, groundDistance);
            Vector3 collisionPoint = collision.ClosestPoint(dropReferencePoint);

            if(collisionPoint.y > transform.position.y)
            {
                return;
            }

            transform.position = new Vector3(transform.position.x, collisionPoint.y + groundDistance);
            _rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        public Rigidbody2D RB2D()
        {
            return _rb2d;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawLine(transform.position, transform.position - new Vector3(0, groundDistance));
        }
    }
}
