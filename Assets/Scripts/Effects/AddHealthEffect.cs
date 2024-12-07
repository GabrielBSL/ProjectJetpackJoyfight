using Main.Player;
using UnityEngine;

namespace Main.Effects
{
    [CreateAssetMenu(menuName = "Custom/Effect/AddHealth", fileName = "scrObj_Effect_AddHealth")]
    public class AddHealthEffect : Effect
    {
        [SerializeField] private float healthToAdd;
        private Health _healthComponent;

        public override void ApplyEffect(PlayerController player)
        {
            base.ApplyEffect(player);

            player.TryGetComponent(out _healthComponent);

            if(_healthComponent != null)
            {
                _healthComponent.AddToHealth(healthToAdd);
            }
        }
    }
}