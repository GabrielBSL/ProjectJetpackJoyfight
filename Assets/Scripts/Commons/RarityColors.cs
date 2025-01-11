using Main.Common;
using UnityEngine;

namespace Main.Common
{
    public struct RarityColors
    {
        private static Color Common = Color.black;
        private static Color Uncommon = Color.green;
        private static Color Rare = Color.blue;
        private static Color Epic = Color.yellow;
        private static Color Legendary = Color.red;

        public static Color GetColor(Rarity rarity, float alpha)
        {
            switch (rarity)
            {
                case Rarity.common:
                    return new Color(Common.r, Common.g, Common.b, alpha);

                case Rarity.uncommon:
                    return new Color(Uncommon.r, Uncommon.g, Uncommon.b, alpha);

                case Rarity.rare: 
                    return new Color(Rare.r, Rare.g, Rare.b, alpha);

                case Rarity.epic:
                    return new Color(Epic.r, Epic.g, Epic.b, alpha);

                case Rarity.legendary:
                    return new Color(Legendary.r, Legendary.g, Legendary.b, alpha);

                default:
                    return new Color(Common.r, Common.g, Common.b, alpha);
            }
        }
    }
}
