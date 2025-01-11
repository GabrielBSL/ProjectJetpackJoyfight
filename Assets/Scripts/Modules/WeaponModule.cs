using Main.Effects.WeaponEffects;
using Main.Common;
using Main.Player;
using Main.Scenario;
using Main.Weapons;
using UnityEngine;

namespace Main.Modules
{
    [CreateAssetMenu(menuName = "Custom/Module/Weapon", fileName = "scrObj_Module_Weapon")]
    public class WeaponModule : ScriptableObject, Item
    {
        [Header("Description")]
        [SerializeField] protected string weaponModuleName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected int basePrice;
        [SerializeField] protected Rarity moduleRarity;
        [SerializeField] protected Pool modulePool;

        [Header("Effects")]
        [SerializeField] protected WeaponEffect[] moduleEffects;

        public ItemType _pickupType { get; private set; } = ItemType.weaponModule;
        private bool _repeatableItem = false;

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
            player.AddWeaponModlue(this);
        }

        public string Name() { return weaponModuleName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public ItemType Type() { return _pickupType; }
        public int Price() { return basePrice; }
        public bool Repeatable() {  return _repeatableItem; }
        public Pool Pool() { return modulePool; }
        public Rarity Rarity() { return moduleRarity; }
    }
}