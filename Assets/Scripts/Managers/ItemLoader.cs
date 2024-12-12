using Main.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils;
using Object = UnityEngine.Object;
using Item = Main.Scenario.Item;

namespace Main.Manager
{
    public static class ItemLoader 
    {
        private static List<(Item, int)> _items = new List<(Item, int)>();
        private static List<int> _loadedIndexes = new List<int>();

        private static bool _initialized;

        private static Dictionary<Rarity, float> _rarityChances = new Dictionary<Rarity, float>()
        {
            {Rarity.common, 45 },
            {Rarity.uncommon, 30 },
            {Rarity.rare, 15 },
            {Rarity.epic, 7 },
            {Rarity.legendary, 3 },
        };

        private static void Initialize()
        {
            //Check for all objects in Resources/Items
            Object[] loadedObjects = Resources.LoadAll("Items");
            int itemCode = 0;

            foreach (Object obj in loadedObjects)
            {
                //Check if object is a prefab
                if (obj is GameObject prefab)
                {
                    Item item = prefab.GetComponent<Item>();
                    if (item != null)
                    {
                        _items.Add((item, itemCode++));
                    }
                }
                //Check if object is a ScriptableObject
                else if (obj is ScriptableObject scriptableObject && scriptableObject is Item itemScriptable)
                {
                    _items.Add((itemScriptable, itemCode++));
                }
            }

            _initialized = true;
        }

        public static Item RequestPickup(Pool pool, ItemType itemType = ItemType.any, Rarity rarity = Rarity.none)
        {
            if (!_initialized)
            {
                Initialize();
            }

            Rarity selectedRarity = rarity;
            ItemType selectedType = itemType; 

            if(selectedRarity == Rarity.none)
            {
                float[] weights = _rarityChances.Values.ToArray();
                selectedRarity = (Rarity)RandomWeighted.Range(weights);
            }

            if(selectedType == ItemType.any)
            {
                Array values = Enum.GetValues(typeof(ItemType));
                selectedType = (ItemType)UnityEngine.Random.Range(0, values.Length);
            }

            Item selectedItem = GetItem(pool, selectedType, selectedRarity);
            return selectedItem;
        }

        private static Item GetItem(Pool pool, ItemType selectedType, Rarity selectedRarity)
        {
            List<(Item, int)> candidateItems = _items.Where(item => item.Item1.Pool() == pool &&
                                                            item.Item1.Type() == selectedType &&
                                                            item.Item1.Rarity() == selectedRarity &&
                                                            !_loadedIndexes.Contains(item.Item2)).ToList();

            if(candidateItems.Count == 0)
            {
                return null;
            }

            (Item, int) selectedItem = candidateItems[UnityEngine.Random.Range(0, candidateItems.Count)];

            if (!selectedItem.Item1.Repeatable())
            {
                _loadedIndexes.Add(selectedItem.Item2);
            }

            return selectedItem.Item1;
        }
    }
}