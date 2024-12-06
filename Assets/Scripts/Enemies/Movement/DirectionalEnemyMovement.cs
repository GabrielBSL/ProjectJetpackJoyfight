using UnityEngine;
using Utils.References;

namespace Main.Enemy.Movement
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DirectionalEnemyMovement : EnemyMovement
    {
        [Header("Direction")]
        [SerializeField] private float speed = 4;
        [SerializeField] [Range(0, 360)] private float initialMoveAngle = 45;

        [Header("Collision")]
        [SerializeField] private float distanceFromColliderCenter;
        [SerializeField] private float overlapBoxSize;
        [SerializeField] private LayerMask collisionLayerMask;

        [Header("Debug")]
        [SerializeField] private bool showGizmos;
        [SerializeField] private Color lineColor;
        [SerializeField] private Color colliionCheckColor;

        private Vector2 _direction;
        private BoxCollider2D _boxCollider2D;

        protected override void Awake()
        {
            base.Awake();

            TryGetComponent(out _boxCollider2D);

            Vector2 directionPoint = Position.GetFinalLinePointInAngle(transform.position, initialMoveAngle);
            Vector2 normalizedDirection = (directionPoint - (Vector2)transform.position).normalized;

            _direction = normalizedDirection * speed;
        }

        private void FixedUpdate()
        {
            if (Locked)
            {
                return;
            }

            EnemyRB2D().velocity = _direction;
        }

        //WIP
        private void OnCollisionEnter2D(Collision2D collision)
        {
            bool upCheck = Physics2D.OverlapBox(_boxCollider2D.bounds.center + new Vector3(0, distanceFromColliderCenter), new Vector2(_boxCollider2D.bounds.size.x - .1f, overlapBoxSize), 0, collisionLayerMask);
            bool rightCheck = Physics2D.OverlapBox(_boxCollider2D.bounds.center + new Vector3(distanceFromColliderCenter, 0), new Vector2(overlapBoxSize, _boxCollider2D.bounds.size.y - .1f), 0, collisionLayerMask);

            if(upCheck || rightCheck)
            {
                _direction *= new Vector2(rightCheck ? -1 : 1, upCheck ? -1 : 1);
                return;
            }

            bool downCheck = Physics2D.OverlapBox(_boxCollider2D.bounds.center - new Vector3(0, distanceFromColliderCenter), new Vector2(_boxCollider2D.bounds.size.x - .1f, overlapBoxSize), 0, collisionLayerMask);
            bool leftCheck = Physics2D.OverlapBox(_boxCollider2D.bounds.center - new Vector3(distanceFromColliderCenter, 0), new Vector2(overlapBoxSize, _boxCollider2D.bounds.size.y - .1f), 0, collisionLayerMask);

            if (downCheck || leftCheck)
            {
                _direction *= new Vector2(leftCheck ? -1 : 1, downCheck ? -1 : 1);
                return;
            }

            _direction *= -1f;
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
            {
                return;
            }

            if(_boxCollider2D == null)
            {
                TryGetComponent(out _boxCollider2D);
            }

            if (_boxCollider2D)
            {
                Gizmos.color = colliionCheckColor;

                Gizmos.DrawWireCube(_boxCollider2D.bounds.center + new Vector3(0, distanceFromColliderCenter), new Vector2(_boxCollider2D.bounds.size.x - .1f, overlapBoxSize));
                Gizmos.DrawWireCube(_boxCollider2D.bounds.center + new Vector3(distanceFromColliderCenter, 0), new Vector2(overlapBoxSize, _boxCollider2D.bounds.size.y - .1f));
                Gizmos.DrawWireCube(_boxCollider2D.bounds.center - new Vector3(0, distanceFromColliderCenter), new Vector2(_boxCollider2D.bounds.size.x - .1f, overlapBoxSize));
                Gizmos.DrawWireCube(_boxCollider2D.bounds.center - new Vector3(distanceFromColliderCenter, 0), new Vector2(overlapBoxSize, _boxCollider2D.bounds.size.y - .1f));
            }

            Gizmos.color = lineColor;
            Gizmos.DrawLine(transform.position, Position.GetFinalLinePointInAngle(transform.position, initialMoveAngle));
        }
    }
}
