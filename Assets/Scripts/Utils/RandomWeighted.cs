using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Utils
{
    public static class RandomWeighted
    {
        public static int Range(List<int> weights)
        {
            return Range(weights.ToArray());
        }
        public static int Range(List<float> weights)
        {
            return Range(weights.ToArray());
        }

        public static int Range(int[] weights)
        {
            int totalWeight = weights.Sum();
            int randomWeight = Random.Range(0, totalWeight);
            int currentWeight = 0;
            int selectedIndex = -1;

            for (int i = 0; i < weights.Length; i++)
            {
                currentWeight += weights[i];
                if(currentWeight <= randomWeight)
                {
                    continue;
                }

                selectedIndex = i;
                break;
            }

            return selectedIndex;
        }

        public static int Range(float[] weights)
        {
            float totalWeight = weights.Sum();
            float randomWeight = Random.Range(0, totalWeight);
            float currentWeight = 0;
            int selectedIndex = -1;

            for (int i = 0; i < weights.Length; i++)
            {
                currentWeight += weights[i];
                if (currentWeight <= randomWeight)
                {
                    continue;
                }

                selectedIndex = i;
                break;
            }

            return selectedIndex;
        }
    }
}
