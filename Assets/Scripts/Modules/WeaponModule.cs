using Main.Effects.WeaponEffects;
using Main.Enums;
using Main.Player;
using Main.Scenario;
using Main.Weapons;
using UnityEngine;

namespace Main.Modules
{
    [CreateAssetMenu(menuName = "Custom/Module/Weapon", fileName = "scrObj_Module_Weapon")]
    public class WeaponModule : ScriptableObject, PickupItem
    {
        [SerializeField] protected string weaponModuleName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected WeaponEffect[] moduleEffects;
        [SerializeField] protected Rarity moduleRarity;
        [SerializeField] protected Pools modulePool;

        public PickupType _pickupType { get; private set; } = PickupType.weaponModule;

        public bool Attached { get; private set; }

        public virtual void AttachWeapon(Weapon weapon)
        {
            if(Attached)
            {
                return;
            }

            for(int i = 0; i < moduleEffects.Length; i++)
            {
                moduleEffects[i].ApplyEffect(weapon);
            }

            Attached = true;
        }

        public virtual void DetachWeapon(Weapon weapon)
        {
            if (!Attached)
            {
                return;
            }

            for (int i = 0; i < moduleEffects.Length; i++)
            {
                moduleEffects[i].RemoveEffect(weapon);
            }

            Attached = false;
        }
        public void Pick(PlayerController player)
        {

        }

        public string Name() { return weaponModuleName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public PickupType Type() { return _pickupType; }
        public Pools Pool() { return modulePool; }
        public Rarity Rarity() { return moduleRarity; }
    }
}