using UnityEngine;
using UnityEngine.Events;

//||
namespace Main.Player
{
    public class PlayerController : MonoBehaviour
    {
        //Normal Events
        [HideInInspector] public UnityEvent<bool> onCharacterFlip;
        [HideInInspector] public UnityEvent<bool> onGround;
        [HideInInspector] public UnityEvent<float> onHorizontalMovement;
        [HideInInspector] public UnityEvent<float> onFocusPointUpdate;
        [HideInInspector] public UnityEvent<float> onMaxSpeedUpdate;

        //Health Events
        /// <summary>
        /// on damage taken event, the invincibility duration is passed when invoked
        /// </summary>
        [HideInInspector] public UnityEvent<float, Vector2> onDamageTaken;

        //Jetpack events
        [HideInInspector] public UnityEvent<float> onJetpackMaxTankUpdate;
        [HideInInspector] public UnityEvent<float> onJetpackCurrentTankUpdate;

        //Animation events
        [HideInInspector] public UnityEvent<bool> onPlayerRenderUpdate;
    }
}
