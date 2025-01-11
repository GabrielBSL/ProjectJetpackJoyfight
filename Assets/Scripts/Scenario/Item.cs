using Main.Common;
using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    public interface Item
    {
        public string Name();
        public string Description();
        public Sprite Icon();
        public ItemType Type();
        public int Price();
        public bool Repeatable();
        public Pool Pool();
        public Rarity Rarity();
        public void Pick(PlayerController player);
    }
}