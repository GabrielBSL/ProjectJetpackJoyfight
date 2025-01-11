using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Common
{
    public struct RarityPriceScale
    {
        private static float Common = 1f;
        private static float Uncommon = 1.1f;
        private static float Rare = 1.3f;
        private static float Epic = 1.6f;
        private static float Legendary = 2f;

        public static float GetScale(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.common:
                    return Common;

                case Rarity.uncommon:
                    return Uncommon;

                case Rarity.rare:
                    return Rare;

                case Rarity.epic:
                    return Epic;

                case Rarity.legendary:
                    return Legendary;

                default:
                    return Common;
            }
        }
    }
}
