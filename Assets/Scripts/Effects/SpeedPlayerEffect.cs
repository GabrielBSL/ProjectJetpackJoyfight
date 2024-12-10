using Main.Player;
using UnityEngine;
using Utils.Tween;

namespace Main.Effects
{
    [CreateAssetMenu(menuName = "Custom/Effect/PlayerSpeed", fileName = "scrObj_Effect_PlayerSpeed")]
    public class SpeedPlayerEffect : Effect
    {
        [SerializeField] private float horizontalMultiAdd = .2f;
        [SerializeField] private float verticalMultiAdd = .2f;

        public override void ApplyEffect(PlayerController player)
        {
            base.ApplyEffect(player);

            player.TryGetComponent(out PlayerMovement playerMovement);

            if(playerMovement == null)
            {
                return;
            }

            playerMovement.AddHorizontalSpeedBonusMultiplier(horizontalMultiAdd);
            playerMovement.AddVerticalSpeedBonusMultiplier(verticalMultiAdd);
        }

        public override void RemoveEffect(PlayerController player)
        {
            base.RemoveEffect(player);

            player.TryGetComponent(out PlayerMovement playerMovement);

            if (playerMovement == null)
            {
                return;
            }

            playerMovement.AddHorizontalSpeedBonusMultiplier(-horizontalMultiAdd);
            playerMovement.AddVerticalSpeedBonusMultiplier(-verticalMultiAdd);
        }
    }
}
