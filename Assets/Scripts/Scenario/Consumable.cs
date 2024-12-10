using Main.Effects;
using Main.Enums;
using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    [CreateAssetMenu(menuName = "Custom/Consumable", fileName = "scrObj_Consumable")]
    public class Consumable : ScriptableObject, PickupItem
    {
        [SerializeField] private string consumableName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private Effect[] effects;
        [SerializeField] protected Rarity consumableRarity;
        [SerializeField] protected Pools consumablePool;

        public PickupType _pickupType { get; private set; } = PickupType.consumable;

        public void Consume(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }
        }

        public void Pick(PlayerController player)
        {

        }

        public string Name() { return consumableName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public PickupType Type() { return _pickupType; }
        public Pools Pool() { return consumablePool; }
        public Rarity Rarity() { return consumableRarity; }
    }
}