using Main.Player;
using TMPro;
using UnityEngine;

namespace Main.Scenario.Shop
{
    public class ShopPickup : Pickup
    {
        [Header("Shop Info")]
        [SerializeField] private TextMeshPro priceText;

        private ShopManager _shopManager;
        private int _price;

        public override bool InjectItem(Item newItem)
        {
            if (!base.InjectItem(newItem))
            {
                priceText.gameObject.SetActive(false);
                return false;
            }

            priceText.text = newItem.Price().ToString();
            return true;
        }

        public void SetPrice(int value)
        {
            priceText.text = value.ToString();
            _price = value;
        }

        public int GetPrice()
        {
            return _price;
        }

        public void SetShopManager(ShopManager newShopManager)
        {
            _shopManager = newShopManager;
        }

        public override void Interact(PlayerController player)
        {
            _shopManager?.ReceiveIntentionToBuy(this, player);
        }

        public void AddToPlayer(PlayerController player)
        {
            InsertItemToPlayer(player);
        }
    }
}
