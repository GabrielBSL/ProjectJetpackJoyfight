using UnityEngine;

namespace Main.Enemy
{
    public class EnemyHealth : Health
    {
        private EnemyController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        public override bool ReceiveDamage(float damage, Vector2 contact)
        {
            if (base.ReceiveDamage(damage, contact))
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