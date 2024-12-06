using Main.Enemy;
using Main.Events;
using Main.Player;
using Main.VCamera;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Manager
{
    public class GameplayManager : MonoBehaviour
    {
        private PlayerController _player;
        private List<EnemyController> _activeEnemies;

        private void Awake()
        {
        }
    }
}