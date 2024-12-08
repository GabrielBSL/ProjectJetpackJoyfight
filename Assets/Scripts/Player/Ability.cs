using Main.Effects;
using UnityEngine;

namespace Main.Player
{
    [CreateAssetMenu(menuName = "Custom/Ability", fileName = "scrObj_Ability")]
    public class Ability : ScriptableObject
    {
        [SerializeField] private string abilityName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private Effect[] effects;
        [SerializeField] private float cooldown;

        public virtual void Use(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }
        }

        public string Name { get { return abilityName; } }
        public string Description { get { return description; } }
        public Sprite Icon { get { return icon; } }
        public float Cooldown { get { return cooldown; } }
    }
}
