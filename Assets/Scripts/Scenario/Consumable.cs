using Main.Effects;
using Main.Common;
using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    [CreateAssetMenu(menuName = "Custom/Consumable", fileName = "scrObj_Consumable")]
    public class Consumable : ScriptableObject, Item
    {
        [Header("Description")]
        [SerializeField] private string consumableName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] protected int basePrice;
        [SerializeField] protected Rarity consumableRarity;
        [SerializeField] protected Pool consumablePool;
        [SerializeField] private Effect[] effects;

        public ItemType _pickupType { get; private set; } = ItemType.consumable;
        public bool _repeatableItem = true;

        public void Consume(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }
        }

        public void Pick(PlayerController player)
        {
            player.AddConsumable(this);
        }

        public string Name() { return consumableName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public ItemType Type() { return _pickupType; }
        public int Price() { return basePrice; }
        public bool Repeatable() { return _repeatableItem; }
        public Pool Pool() { return consumablePool; }
        public Rarity Rarity() { return consumableRarity; }
    }
}