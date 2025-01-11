using Main.Enemy;
using Main.Events;
using Main.Player;
using Main.Scenario;
using Main.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Manager
{
    public class GameplayManager : MonoBehaviour
    {
        public static GameplayManager instance;

        private PlayerController _player;
        private List<EnemyController> _activeEnemies;

        private int _stage = 1;
        private int _coinAmount = 0;
        private bool _gamePaused;

        private void Awake()
        {
            if(instance != null)
            {
                Destroy(gameObject);
                return;    
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool AddCoins(int amount)
        {
            if(_coinAmount + amount < 0)
            {
                Debug.LogWarning("Trying to spend more money than what the player have");
                return false;
            }

            _coinAmount += amount;
            CanvasManager.instance?.ReceiveCoinsUpdate(_coinAmount);

            return true;
        }

        public int GetCoins()
        {
            return _coinAmount;
        }

        public int GetStage()
        {
            return _stage;
        }

        public void ReceivePauseRequest()
        {
            if(_gamePaused)
            {
                return;
            }

            _gamePaused = true;
            Time.timeScale = 0;
        }

        private void ReceiveResumeRequest()
        {
            if(!_gamePaused)
            {
                return;
            }

            _gamePaused = true;
            Time.timeScale = 1;
        }

        public void ReceiveDialogueRequest(Dialogue dialogue)
        {

        }
    }
}