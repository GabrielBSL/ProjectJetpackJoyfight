using Main.Effects;
using Main.Enums;
using Main.Player;
using Main.Scenario;
using UnityEngine;

namespace Main.Modules
{
    [CreateAssetMenu(menuName = "Custom/Module/Player", fileName = "scrObj_Module_Player")]
    public class PlayerModule : ScriptableObject, PickupItem
    {
        [SerializeField] protected string playerModuleName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected Effect[] moduleEffects;
        [SerializeField] protected Rarity moduleRarity;
        [SerializeField] protected Pools modulePool;

        public PickupType _pickupType { get; private set; } = PickupType.playerModule;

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

        }

        public string Name() { return playerModuleName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public PickupType Type() { return _pickupType; }
        public Pools Pool() { return modulePool; }
        public Rarity Rarity() { return moduleRarity; }
    }
}