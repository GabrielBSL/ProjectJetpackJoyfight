using Main.Manager;
using Main.Player;
using UnityEngine;


namespace Main.Effects
{
    [CreateAssetMenu(menuName = "Custom/Effect/AddCoins", fileName = "scrObj_Effect_AddCoins")]
    public class AddCoinsEffect : Effect
    {
        [SerializeField] private int amount;

        public override void ApplyEffect(PlayerController player)
        {
            base.ApplyEffect(player);

            GameplayManager.instance?.AddCoins(amount);
        }
    }
}

