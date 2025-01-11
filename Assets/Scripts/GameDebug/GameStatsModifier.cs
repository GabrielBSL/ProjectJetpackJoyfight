using Main.Manager;
using UnityEngine;

namespace Main.GameDebug
{
    public class GameStatsModifier : MonoBehaviour
    {
        [SerializeField] private int coinsToAdd;
        [SerializeField] private bool addCoins;

        private void Update()
        {
            if (addCoins)
            {
                addCoins = false;
                GameplayManager.instance?.AddCoins(coinsToAdd);
            }
        }
    }
}
