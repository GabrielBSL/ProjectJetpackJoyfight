using Main.Common;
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
                selectedRarity = (Rarity)RandomWeighted.Range(weights) + 1;
            }

            if(selectedType == ItemType.any)
            {
                Array values = Enum.GetValues(typeof(ItemType));
                selectedType = (ItemType)UnityEngine.Random.Range(1, values.Length);
            }

            Item selectedItem = GetItem(pool, selectedType, selectedRarity);

            return selectedItem;
        }

        //Get item based on item pool, type and rarity
        private static Item GetItem(Pool pool, ItemType selectedType, Rarity selectedRarity)
        {
            //Gets all the items from passed poll that are not on the _loadedIndexes list
            var candidateItems = _items.Where(item => item.Item1.Pool() == pool && !_loadedIndexes.Contains(item.Item2)).ToList();
            var filteredItems = ItemsFilterLoop(candidateItems, selectedType, selectedRarity);

            if(filteredItems.Count == 0)
            {
                return null;
            }

            (Item, int) selectedItem = filteredItems[UnityEngine.Random.Range(0, filteredItems.Count)];

            if (!selectedItem.Item1.Repeatable())
            {
                _loadedIndexes.Add(selectedItem.Item2);
            }

            return selectedItem.Item1;
        }

        //Futher filter the items based on type and rarity
        private static List<(Item, int)> ItemsFilterLoop(List<(Item, int)> candidates, ItemType selectedType, Rarity selectedRarity)
        {
            if(candidates.Count == 0)
            {
                return null;
            }

            int initialRarity = (int)selectedRarity;
            int initialType = (int)selectedType;
            int typeDirection = -1;
            var filteredCandidates = new List<(Item, int)>();

            /*
             * The way this loop works is the following;
             * 
             * First, it checks if any item with type and rarity exists, if yes, then the loop breaks and the funtion returns all positive results
             * if not, the loop checks for items with a inferior rarity grade, after all inferiors checked, it checks for superior rarity grades
             * If even all that it not finds anything, then start checking for other types until finds something, otherwise it returns null.
             */
            while(Enum.IsDefined(typeof(ItemType), selectedType))
            {
                selectedRarity = (Rarity)initialRarity;
                int rarityDirection = -1;

                while (Enum.IsDefined(typeof(Rarity), selectedRarity))
                {
                    filteredCandidates = candidates.Where(item => item.Item1.Type() == selectedType && item.Item1.Rarity() == selectedRarity).ToList();

                    if (filteredCandidates.Count > 0)
                    {
                        return filteredCandidates;
                    }

                    selectedRarity += rarityDirection;

                    if (selectedRarity <= 0)
                    {
                        selectedRarity = (Rarity)initialRarity + 1;
                        rarityDirection = 1;
                    }
                }

                selectedType += typeDirection;
            
                if(selectedType <= 0)
                {
                    selectedType = (ItemType)initialType + 1;
                    typeDirection = 1;
                }
            }

            return null;
        }
    }
}