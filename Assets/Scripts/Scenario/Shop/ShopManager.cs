using Main.Manager;
using Main.Common;
using System.Collections.Generic;
using UnityEngine;
using Main.Data;
using Main.Events;

namespace Main.Scenario.Shop
{
    public class ShopManager : MonoBehaviour
    {
        [Header("Main")]
        [SerializeField] private ShopPickup shopPickupPrefab;
        [SerializeField] private Shopkeeper shopkeeper;
        [SerializeField] private Transform shopStartPoint;
        [SerializeField] private Transform shopPickupsParent;
        [SerializeField] private float shopLenght;

        [Header("Shop Options")]
        [SerializeField, Range(1, 10)] private int shopItemsCount = 4;
        [SerializeField, Range(1, 10)] private int stagePriceRatio = 5;
        [SerializeField, Range(0, 1)] private float priceRandomness = .2f;

        [Header("Debug")]
        [SerializeField] private bool showGizmos = true;
        [SerializeField] private Color randomSpawnColor = Color.white;

        private List<ShopPickup> _spawnedPickups = new List<ShopPickup>();

        private void Start()
        {
            FillShop();
        }

        private void FillShop()
        {
            if(_spawnedPickups.Count == 0)
            {
                Vector2 shopCurPosition = shopStartPoint.position;
                float distanceBetweenItems = shopItemsCount > 1 ? shopLenght / (shopItemsCount - 1) : 0;

                int itemCount = 0;
                do
                {
                    ShopPickup newPickup = Instantiate(shopPickupPrefab, shopPickupsParent);
                    newPickup.transform.position = shopCurPosition;
                    _spawnedPickups.Add(newPickup);

                    shopCurPosition += new Vector2(distanceBetweenItems, 0);
                    itemCount++;
                }
                while(itemCount < shopItemsCount);
            }

            for (int i = 0; i < _spawnedPickups.Count; i++)
            {
                Item newitem = ItemLoader.RequestPickup(Pool.shop);
                float itemReferencePrice = newitem.Price() * RarityPriceScale.GetScale(newitem.Rarity());
                int currentStage = GameplayManager.instance?.GetStage() ?? 1;

                itemReferencePrice += itemReferencePrice * (currentStage / stagePriceRatio) * Random.Range(-priceRandomness, priceRandomness);

                int finalPrice = Mathf.FloorToInt(itemReferencePrice);

                _spawnedPickups[i].InjectItem(newitem);
                _spawnedPickups[i].SetPrice(finalPrice);
                _spawnedPickups[i].SetShopManager(this);
            }
        }

        public void ReceiveIntentionToBuy(ShopPickup shopPickup)
        {
            int coinsAmount = GameplayManager.instance?.GetCoins() ?? 0;
            int pickupPrice = shopPickup.GetPrice();

            if(coinsAmount >= pickupPrice)
            {
                shopkeeper.AskConfirmationDialog(shopPickup.GetPickupName(), pickupPrice);
            }
            else
            {
                shopkeeper.NoMoneyDialog();
            }
        }

        private void OnDrawGizmos()
        {
            if (shopItemsCount <= 0 || !showGizmos || shopStartPoint == null)
            {
                return;
            }

            Gizmos.color = randomSpawnColor;

            Vector2 shopCurPosition = shopStartPoint.position;
            float distanceBetweenItems = shopItemsCount > 1 ? shopLenght / (shopItemsCount - 1) : 0;

            int itemCount = 0;
            do
            {
                Gizmos.DrawSphere(shopCurPosition, .3f);

                shopCurPosition += new Vector2(distanceBetweenItems, 0);
                itemCount++;
            }
            while (itemCount < shopItemsCount);
        }
    }
}
