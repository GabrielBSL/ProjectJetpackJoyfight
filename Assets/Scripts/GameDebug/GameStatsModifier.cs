using Main.Events;
using System.Collections;
using System.Collections.Generic;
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
                GameEvents.onAddCoins(coinsToAdd);
            }
        }
    }
}
