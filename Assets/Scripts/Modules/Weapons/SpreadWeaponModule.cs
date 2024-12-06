using Main.Weapons;
using UnityEngine;


namespace Main.Modules.Weapons
{
    [CreateAssetMenu(fileName = "scrObj_Module_Weapon_Spread", menuName = "Custom/Modules/Weapon/WeaponSpread")]
    public class SpreadWeaponModule : WeaponModule
    {
        [SerializeField] private float spreadMultiplierAdd = 1;

        public override void AttachWeapon(Weapon weapon)
        {
            base.AttachWeapon(weapon);
            weapon.AddSpreadBonus(spreadMultiplierAdd);
        }
        public override void DetachWeapon()
        {
            if(AttachedWeapon != null)
            {
                AttachedWeapon.AddSpreadBonus(-spreadMultiplierAdd);
            }
            base.DetachWeapon();
        }
    }
}
