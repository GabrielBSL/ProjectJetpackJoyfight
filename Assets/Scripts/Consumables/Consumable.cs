using Main.Effects;
using Main.Player;
using UnityEngine;

namespace Main.Consumables
{
    [CreateAssetMenu(menuName = "Custom/Consumable", fileName = "scrObj_Consumable")]
    public class Consumable : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private string _description;
        [SerializeField] private Sprite _icon;
        [SerializeField] private Effect[] effects;

        public void Consume(PlayerController player)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i].ApplyEffect(player);
            }
        }

        public string Name() { return _name; }
        public string Description() { return _description; }
        public Sprite Icon { get { return _icon; } }
    }
}