using Main.Modules;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

//||
namespace Main.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Modules")]
        [SerializeField] private List<PlayerModule> modules;

        [Header("Debug")]
        [SerializeField] private bool reapplyModules;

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

        private void Update()
        {
            if (reapplyModules)
            {
                reapplyModules = false;
                ReapplyModules();
            }
        }

        private void ReapplyModules()
        {
            foreach (PlayerModule module in modules)
            {
                if (module.AttachedPlayer != null)
                {
                    module.DettachPlayer();
                }
                module.AttachPlayer(this);
            }
        }
    }
}
