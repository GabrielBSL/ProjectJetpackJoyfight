using Main.Player;
using UnityEngine;

namespace Main.Modules
{
    public class PlayerModule : ScriptableObject
    {
        public PlayerController AttachedPlayer { get; protected set; }

        public virtual void AttachPlayer(PlayerController playerController)
        {
            AttachedPlayer = playerController;
        }
        public virtual void DettachPlayer()
        {
            AttachedPlayer = null;
        }
    }
}