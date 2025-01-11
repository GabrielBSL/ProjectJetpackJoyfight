using Main.Effects;
using Main.Common;
using Main.Scenario;
using UnityEngine;
using Utils.Tween;

namespace Main.Player
{
    [CreateAssetMenu(menuName = "Custom/Ability", fileName = "scrObj_Ability")]
    public class Ability : ScriptableObject, Item
    {
        [Header("Description")]
        [SerializeField] private string abilityName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] protected int basePrice;
        [SerializeField] protected Rarity abilityRarity;
        [SerializeField] protected Pool abilityPool;

        [Header("Effects")]
        [SerializeField] private Effect[] effects;
        [SerializeField] private float cooldown;
        [SerializeField] private float duration;

        public ItemType _pickupType { get; private set; } = ItemType.ability;
        private bool _repeatableItem = false;

        public virtual void Use(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }

            TweenHandler.Callback(duration, () =>
            {
                for (int i = 0; i < effects.Length; i++)
                {
                    effects[i].RemoveEffect(player);
                }
            });
        }

        public void Pick(PlayerController player)
        {
            player.AddAbility(this);
        }

        public string Name() { return abilityName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public ItemType Type() { return _pickupType; }
        public int Price() { return basePrice; }
        public bool Repeatable() { return _repeatableItem; }
        public Pool Pool() { return abilityPool; }
        public Rarity Rarity() { return abilityRarity; }
        public float Duration { get { return duration; } }
        public float Cooldown { get { return cooldown; } }
    }
}
