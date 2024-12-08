using Main.Effects;
using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    [CreateAssetMenu(menuName = "Custom/Consumable", fileName = "scrObj_Consumable")]
    public class Consumable : ScriptableObject
    {
        [SerializeField] private string consumableName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private Effect[] effects;

        public void Consume(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }
        }

        public string Name { get { return consumableName; } }
        public string Description { get { return description; } }
        public Sprite Icon { get { return icon; } }
    }
}