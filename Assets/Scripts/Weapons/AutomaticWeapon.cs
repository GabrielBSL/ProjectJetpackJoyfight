using UnityEngine;

namespace AG.Weapons 
{
    public class AutomaticWeapon : Weapon
    {
        [Header("Automatic Specifics")]
        [SerializeField] private float shootInterval;

        private float weaponCadenceTimer;

        private void Update()
        {
            weaponCadenceTimer = Mathf.Min(shootInterval, weaponCadenceTimer + Time.deltaTime);

            if (!Activated())
            {
                return;
            }

            if (weaponCadenceTimer >= shootInterval)
            {
                Shoot();
                weaponCadenceTimer -= shootInterval;
            }
        }

        public override void SetWeaponActivation(bool newState)
        {
            base.SetWeaponActivation(newState);
        }

        protected override void Shoot()
        {
            base.Shoot();
        }
    }
}
