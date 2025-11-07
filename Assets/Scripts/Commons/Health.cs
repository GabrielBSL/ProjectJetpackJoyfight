using Main.Common;
using UnityEngine;

namespace Main
{
    public class Health : MonoBehaviour
    {
        [SerializeField] protected float maxHealth;

        protected float _currentHealth;

        public bool CanTakeDamage = true;

        protected virtual void Start()
        {
            _currentHealth = maxHealth;
        }

        public virtual bool ReceiveDamage(float damage, Status[] statusesToApply, Vector2 contact)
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

        public virtual void AddToHealth(float healthToAdd)
        {
            _currentHealth = Mathf.Clamp(0, maxHealth, _currentHealth + healthToAdd);

            if( _currentHealth == 0)
            {
                StartDeathSequence();
            }
        }

        protected virtual void StartDeathSequence()
        {
            CanTakeDamage = false;
        }
    }
}