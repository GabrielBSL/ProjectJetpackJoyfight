using UnityEngine;

namespace Main
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth;

        private float _currentHealth;

        public bool CanTakeDamage = true;

        protected virtual void Start()
        {
            _currentHealth = maxHealth;
        }

        public virtual bool ReceiveDamage(float damage, Vector2 contact)
        {
            if (!CanTakeDamage)
            {
                return false;
            }

            _currentHealth -= damage;

            if (_currentHealth <= 0)
            {
                StartDeathSequence();
            }

            return true;
        }

        protected virtual void StartDeathSequence()
        {
            CanTakeDamage = false;
        }

        protected virtual float MaxHealth()
        {
            return maxHealth;
        }

        protected virtual float CurrentHealth()
        {
            return _currentHealth;
        }
    }
}