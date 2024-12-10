using Main.Player;
using UnityEngine;

namespace Main.Effects
{
    [CreateAssetMenu(fileName = "scrObj_Effect_PlayerHorizontalSpeed", menuName = "Custom/Effect/HorizontalSpeed")]
    public class HorizontalSpeedPlayerEffect : Effect
    {
        [SerializeField] private float speedMultiplierAdd = 1;

        private PlayerMovement _playerMovement;

        public override void ApplyEffect(PlayerController player)
        {
            base.ApplyEffect(player);

            player.TryGetComponent(out _playerMovement);

            if (_playerMovement != null)
            {
                _playerMovement.AddHorizontalSpeedBonusMultiplier(speedMultiplierAdd);
            }
        }

        public override void RemoveEffect(PlayerController player)
        {
            base.RemoveEffect(player);

            player.TryGetComponent(out _playerMovement);

            if (_playerMovement != null)
            {
                _playerMovement.AddHorizontalSpeedBonusMultiplier(-speedMultiplierAdd);
            }
        }
    }
}
