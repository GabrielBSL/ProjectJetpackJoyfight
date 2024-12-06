using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

            if (CurrentHealth() > 0)
            {
                _controller.onDamageTaken?.Invoke(invencibilityAfterDamageDuration, contact);
                StartCoroutine(InvunerabilityTimer());
            }

            return true;
        }

        private IEnumerator InvunerabilityTimer()
        {
            CanTakeDamage = false;

            yield return new WaitForSeconds(invencibilityAfterDamageDuration);

            CanTakeDamage = true;
        }
    }
}