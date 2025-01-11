using Main.Effects;
using Main.Common;
using Main.Player;
using Main.Scenario;
using UnityEngine;

namespace Main.Modules
{
    [CreateAssetMenu(menuName = "Custom/Module/Player", fileName = "scrObj_Module_Player")]
    public class PlayerModule : ScriptableObject, Item
    {
        [Header("Description")]
        [SerializeField] protected string playerModuleName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected int basePrice;
        [SerializeField] protected Rarity moduleRarity;
        [SerializeField] protected Pool modulePool;

        [Header("Effects")]
        [SerializeField] protected Effect[] moduleEffects;

        public ItemType _pickupType { get; private set; } = ItemType.playerModule;
        private bool _repeatableItem = false;

        public bool Attached { get; private set; }

        public virtual void AttachPlayer(PlayerController player)
        {
            if(Attached)
            {
                return;
            }

            for (int i = 0; i < moduleEffects.Length; i++)
            {
                moduleEffects[i].ApplyEffect(player);
            }

            Attached = true;
        }

        public virtual void DetachPlayer(PlayerController player)
        {
            if(!Attached)
            {
                return;
            }

            for (int i = 0; i < moduleEffects.Length; i++)
            {
                moduleEffects[i].RemoveEffect(player);
            }

            Attached = false;
        }

        public void Pick(PlayerController player)
        {
            player.AddPlayerModule(this);
        }

        public string Name() { return playerModuleName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public ItemType Type() { return _pickupType; }
        public int Price() { return basePrice; }
        public bool Repeatable() { return _repeatableItem; }
        public Pool Pool() { return modulePool; }
        public Rarity Rarity() { return moduleRarity; }
    }
}