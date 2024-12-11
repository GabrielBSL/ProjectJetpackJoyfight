using Main.Enums;
using Main.Scenario;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Manager
{
    public static class ItemLoader 
    {
        private static List<Item> _items;
        private static bool _initialized;

        private static void Initialize()
        {
            _items = new List<Item>();

            //Check for all objects in Resources/Items
            Object[] loadedObjects = Resources.LoadAll("Items");

            foreach (Object obj in loadedObjects)
            {
                //Check if object is a prefab
                if (obj is GameObject prefab)
                {
                    Item item = prefab.GetComponent<Item>();
                    if (item != null)
                    {
                        _items.Add(item);
                    }
                }
                //Check if object is a ScriptableObject
                else if (obj is ScriptableObject scriptableObject && scriptableObject is Item itemScriptable)
                {
                    _items.Add(itemScriptable);
                }
            }

            _initialized = true;
        }

        public static void RequestPickup(ItemType pickupType, Pool pool, Rarity rarity)
        {
            if (!_initialized)
            {
                Initialize();
            }
        }
    }
}