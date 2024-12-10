using Main.Enums;
using Main.Player;
using UnityEngine;

namespace Main.Scenario
{
    public interface PickupItem
    {
        public string Name();
        public string Description();
        public Sprite Icon();
        public PickupType Type();
        public Pools Pool();
        public Rarity Rarity();
        public void Pick(PlayerController player);
    }
}