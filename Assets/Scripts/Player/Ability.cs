using Main.Effects;
using Main.Enums;
using UnityEngine;
using Utils.Tween;

namespace Main.Player
{
    [CreateAssetMenu(menuName = "Custom/Ability", fileName = "scrObj_Ability")]
    public class Ability : ScriptableObject
    {
        [SerializeField] private string abilityName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private Effect[] effects;
        [SerializeField] private float duration;
        [SerializeField] private float cooldown;
        [SerializeField] protected Rarity abilityRarity;
        [SerializeField] protected Pools abilityPool;

        public PickupType _pickupType { get; private set; } = PickupType.ability;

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

        }

        public string Name() { return abilityName; }
        public string Description() { return description; }
        public Sprite Icon() { return icon; }
        public PickupType Type() { return _pickupType; }
        public Pools Pool() { return abilityPool; }
        public Rarity Rarity() { return abilityRarity; }
        public float Duration { get { return duration; } }
        public float Cooldown { get { return cooldown; } }
    }
}
