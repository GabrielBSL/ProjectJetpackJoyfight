using Main.Scenario;
using Main.Events;
using Main.Modules;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Utils.Tween;
using UnityEditor.Playables;

//||
namespace Main.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Modules")]
        [SerializeField] private List<PlayerModule> modules;

        [Header("Ability")]
        [SerializeField] private Ability ability;

        [Header("Consumable")]
        [SerializeField] private Consumable consumable;

        [Header("Debug")]
        [SerializeField] private bool reapplyModules;
        [SerializeField] private bool detectAbility;
        [SerializeField] private bool detectConsumable;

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

        private bool _onAbilityCooldown;

        private void Awake()
        {
            if(consumable != null)
            {
                GameEvents.onPlayerConsumableUpdate?.Invoke(consumable?.Icon);
            }
            if(ability != null)
            {
                GameEvents.onPlayerAbilityUpdate?.Invoke(ability?.Icon);
            }
        }

        private void OnEnable()
        {
            GameEvents.onUseConsumableCommand += UseConsumable;
            GameEvents.onUseAbilityCommand += UseAbility;
        }
        private void OnDisable()
        {
            GameEvents.onUseConsumableCommand -= UseConsumable;
            GameEvents.onUseAbilityCommand -= UseAbility;
        }

        private void Update()
        {
            if (reapplyModules)
            {
                reapplyModules = false;
                ReapplyModules();
            }

            if(detectConsumable)
            {
                detectConsumable = false;
                GameEvents.onPlayerConsumableUpdate?.Invoke(consumable?.Icon);
            }

            if (detectAbility)
            {
                detectAbility = false;
                GameEvents.onPlayerAbilityUpdate?.Invoke(ability?.Icon);
            }
        }

        private void ReapplyModules()
        {
            foreach (PlayerModule module in modules)
            {
                if (module.AttachedPlayer != null)
                {
                    module.DetachPlayer();
                }
                module.AttachPlayer(this);
            }
        }

        private void UseConsumable()
        {
            consumable?.Consume(this);
            consumable = null;
            GameEvents.onPlayerConsumableUpdate?.Invoke(null);
        }

        private void UseAbility()
        {
            if (_onAbilityCooldown || ability == null)
            {
                return;
            }

            ability.Use(this);
            _onAbilityCooldown = true;

            TweenHandler.TweenFloat(0, 1, ability.Cooldown, (float value) =>
            {
                GameEvents.onAbilityCooldown?.Invoke(value);
            }, () =>
            {
                _onAbilityCooldown = false;
            });
        }
    }
}
