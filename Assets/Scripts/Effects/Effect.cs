using Main.Player;
using UnityEngine;

namespace Main.Effects
{
    public class Effect : ScriptableObject
    {
        public virtual void ApplyEffect(PlayerController player)
        {

        }

        public virtual void RemoveEffect(PlayerController player) 
        {
            
        }
    }
}
