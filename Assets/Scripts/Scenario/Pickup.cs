using Main.Manager;
using Main.Enums;

namespace Main.Scenario
{
    public class Pickup : Interactable
    {
        public Item pickupItem;

        private void Awake()
        {
            ItemLoader.RequestPickup(ItemType.weapon, Pool.shop, Rarity.common);
        }

        public override void Highlight()
        {
            base.Highlight();
        }

        public override void Interact()
        {
            base.Interact();
        }
    }
}
