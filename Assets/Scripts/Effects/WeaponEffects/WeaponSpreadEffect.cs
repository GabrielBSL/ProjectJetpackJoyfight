using Main.Weapons;
using UnityEngine;


namespace Main.Effects.WeaponEffects
{
    [CreateAssetMenu(fileName = "scrObj_Effect_Weapon_Spread", menuName = "Custom/Effect/Weapon/WeaponSpread")]
    public class WeaponSpreadEffect : WeaponEffect
    {
        [SerializeField] private float spreadMultiplierAdd = 1;

        public override void ApplyEffect(Weapon weapon)
        {
            base.ApplyEffect(weapon);
            weapon.AddSpreadBonus(spreadMultiplierAdd);
        }
        public override void RemoveEffect(Weapon weapon)
        {
            base.RemoveEffect(weapon);
            weapon.AddSpreadBonus(-spreadMultiplierAdd);
        }
    }
}
