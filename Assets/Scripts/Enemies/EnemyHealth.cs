using Main.Common;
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

        protected override void StartDeathSequence()
        {
            base.StartDeathSequence();
            _controller.onDeath?.Invoke();
        }

        public override bool ReceiveDamage(float damage, Status[] statusesToApply, Vector2 contact)
        {
            if (!base.ReceiveDamage(damage, statusesToApply, contact))
            {
                return false;
            }
            _controller.onDamageTaken?.Invoke(_currentHealth / maxHealth);
            _controller.ApplyStatuses(statusesToApply);

            return true;
        }

        public void ReceiveStatus(Status[] statuses)
        {

        }
    }
}