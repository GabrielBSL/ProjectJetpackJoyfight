using Main.Events;
using Main.UI;
using UnityEngine;
using Utils.Tween;

namespace Main.Player
{
    public class PlayerHealth : Health
    {
        private PlayerController _controller;

        [SerializeField] private float invencibilityAfterDamageDuration = 2f;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        public override bool ReceiveDamage(float damage, Vector2 contact)
        {
            if (!base.ReceiveDamage(damage, contact))
            {
                return false;
            }

            if (_currentHealth > 0)
            {
                _controller.onDamageTaken?.Invoke(invencibilityAfterDamageDuration, contact);
                CanTakeDamage = false;
                TweenHandler.Callback(invencibilityAfterDamageDuration, () => { CanTakeDamage = true; });

                CanvasManager.instance?.ReceivePlayerHealth(maxHealth, _currentHealth);
            }

            return true;
        }

        public override void AddToHealth(float healthToAdd)
        {
            base.AddToHealth(healthToAdd);
            CanvasManager.instance?.ReceivePlayerHealth(maxHealth, _currentHealth);
        }
    }
}