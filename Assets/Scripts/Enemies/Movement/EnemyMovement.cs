using UnityEngine;

namespace Main.Enemy.Movement
{
    [RequireComponent(typeof(EnemyController), typeof(Rigidbody2D))]
    public class EnemyMovement : MonoBehaviour
    {
        private EnemyController _controller;
        private Rigidbody2D _rigidbody2D;

        protected bool Locked { get; private set; }

        protected virtual void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out _rigidbody2D);
        }

        private void OnEnable()
        {
            _controller.LockMovement += LockMovement;
        }
        private void OnDisable()
        {
            _controller.LockMovement -= LockMovement;
        }

        private void LockMovement(bool toLock)
        {
            Locked = toLock;

            if (toLock)
            {
                _rigidbody2D.velocity = Vector2.zero;
            }
        }

        protected Rigidbody2D EnemyRB2D()
        {
            return _rigidbody2D;
        }
    }
}
