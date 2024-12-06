using UnityEngine;

namespace Main.Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyAttack : MonoBehaviour
    {
        private EnemyController _controller;

        protected virtual void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void OnEnable()
        {
            _controller.attackAnimationCallback += ReceiveAttackAnimationCallback;
        }
        private void OnDisable()
        {
            _controller.attackAnimationCallback -= ReceiveAttackAnimationCallback;
        }

        protected virtual void ReceiveAttackAnimationCallback(int id)
        {

        }

        protected EnemyController Controller()
        {
            return _controller;
        }
    }
}
