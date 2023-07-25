using UnityEngine;

namespace AG.Enemy
{
    public class EnemyHealth : Health
    {
        private EnemyController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        public override bool ReceiveDamage(float damage)
        {
            if (base.ReceiveDamage(damage))
            {
                _controller.onReceiveHit?.Invoke(CurrentHealth() / MaxHealth());
                return true;
            }

            return false;
        }

        protected override void StartDeathSequence()
        {
            base.StartDeathSequence();
            _controller.onDeath?.Invoke();
        }
    }
}