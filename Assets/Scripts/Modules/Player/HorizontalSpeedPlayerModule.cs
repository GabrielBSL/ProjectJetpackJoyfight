using Main.Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Modules.Player
{
    [CreateAssetMenu(fileName = "scrObj_Module_Player_HorizontalSpeed", menuName = "Custom/Modules/Player/HorizontalSpeed")]
    public class HorizontalSpeedPlayerModule : PlayerModule
    {
        [SerializeField] private float speedMultiplierAdd = 1;

        private PlayerMovement _playerMovement;

        public override void AttachPlayer(PlayerController playerController)
        {
            base.AttachPlayer(playerController);
            
            playerController.TryGetComponent(out _playerMovement);

            if(_playerMovement != null)
            {
                _playerMovement.AddHorizontalSpeedBonusMultiplier(speedMultiplierAdd);
            }
        }
        public override void DetachPlayer()
        {
            if (_playerMovement != null)
            {
                _playerMovement.AddHorizontalSpeedBonusMultiplier(-speedMultiplierAdd);
            }

            base.DetachPlayer();
        }
    }
}
