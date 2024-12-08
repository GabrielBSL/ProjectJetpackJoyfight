using Main.Enemy;
using Main.Events;
using Main.Player;
using Main.VCamera;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Manager
{
    public class GameplayManager : MonoBehaviour
    {
        private PlayerController _player;
        private List<EnemyController> _activeEnemies;

        private int _coinAmount = 0;

        private void OnEnable()
        {
            GameEvents.onAddCoins += ReceiveCoins;
        }
        private void OnDisable()
        {
            GameEvents.onAddCoins -= ReceiveCoins;
        }

        private void ReceiveCoins(int amountToAdd)
        {
            _coinAmount += amountToAdd;
            GameEvents.onCoinsUpdate?.Invoke(_coinAmount);
        }
    }
}