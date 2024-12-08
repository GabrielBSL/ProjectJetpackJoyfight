using Main.Player;
using UnityEngine;
using Utils.Tween;

namespace Main.Effects
{
    [CreateAssetMenu(menuName = "Custom/Effect/TemporaryFaster", fileName = "scrObj_Effect_TemporaryFaster")]
    public class TemporallyFasterEffect : Effect
    {
        [SerializeField] private float duration = 10;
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

            TweenHandler.Callback(duration, () =>
            {
                playerMovement.AddHorizontalSpeedBonusMultiplier(-horizontalMultiAdd);
                playerMovement.AddVerticalSpeedBonusMultiplier(-verticalMultiAdd);
            });
        }
    }
}
