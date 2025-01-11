using Main.Scenario;
using Main.Events;
using Main.Modules;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Utils.Tween;
using Main.Events.UI;
using Main.UI;

//||
namespace Main.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Modules")]
        [SerializeField] private List<PlayerModule> playerModules;
        [SerializeField] private List<WeaponModule> weaponModules;

        [Header("Ability")]
        [SerializeField] private Ability ability;

        [Header("Consumable")]
        [SerializeField] private Consumable consumable;

        [Header("Pickup")]
        [SerializeField] private Pickup pickupPrefab;

        [Header("Debug")]
        [SerializeField] private bool reapplyModules;
        [SerializeField] private bool detectAbility;
        [SerializeField] private bool detectConsumable;

        //Movement events
        [HideInInspector] public UnityEvent<bool> onPlayerFlip;
        [HideInInspector] public UnityEvent<bool> onGround;
        [HideInInspector] public UnityEvent<float> onHorizontalMovement;
        [HideInInspector] public UnityEvent<float> onFocusPointUpdate;
        [HideInInspector] public UnityEvent<float> onMaxSpeedUpdate;

        //Interactable events
        [HideInInspector] public UnityEvent<bool> onInteractableDetected;

        //Health events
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
                CanvasManager.instance?.ReceivePlayerConsumable(consumable?.Icon());
            }
            if(ability != null)
            {
                CanvasManager.instance?.ReceivePlayerAbility(ability?.Icon());
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ConsumableCommandEvent>(UseConsumable);
            EventBus.Subscribe<AbilityCommandEvent>(UseAbility);
        }
        private void OnDisable()
        {
            EventBus.Unsubscribe<ConsumableCommandEvent>(UseConsumable);
            EventBus.Unsubscribe<AbilityCommandEvent>(UseAbility);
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
                CanvasManager.instance?.ReceivePlayerConsumable(consumable?.Icon());
            }

            if (detectAbility)
            {
                detectAbility = false;
                CanvasManager.instance?.ReceivePlayerAbility(ability?.Icon());
            }
        }

        private void ReapplyModules()
        {
            foreach (PlayerModule module in playerModules)
            {
                if (module.Attached)
                {
                    module.DetachPlayer(this);
                }
                module.AttachPlayer(this);
            }
        }

        public void AddConsumable(Consumable newConsumable)
        {
            if(consumable != null)
            {
                CreatePickup(consumable);
            }

            consumable = newConsumable;
            CanvasManager.instance?.ReceivePlayerConsumable(consumable?.Icon());
        }

        public void AddAbility(Ability newAbility)
        {
            if (ability != null)
            {
                CreatePickup(ability);
            }
            ability = newAbility;
            CanvasManager.instance?.ReceivePlayerAbility(ability?.Icon());
        }

        private void UseConsumable(ConsumableCommandEvent eventData = null)
        {
            consumable?.Consume(this);
            consumable = null;
            CanvasManager.instance?.ReceivePlayerConsumable(null);
        }

        private void UseAbility(AbilityCommandEvent eventData = null)
        {
            if (_onAbilityCooldown || ability == null)
            {
                return;
            }

            ability.Use(this);
            _onAbilityCooldown = true;

            CanvasManager.instance?.ReceiveAbilityCooldown(ability.Cooldown);
            TweenHandler.Callback(ability.Cooldown, () => { _onAbilityCooldown = false; });
        }

        public void AddPlayerModule(PlayerModule module)
        {
            if (module == null)
            {
                return;
            }

            module.AttachPlayer(this);
            playerModules.Add(module);
        }

        public void AddWeaponModlue(WeaponModule module)
        {
            if (module == null)
            {
                return;
            }

            weaponModules.Add(module);

        }

        public void CreatePickup(Item itemToInject)
        {
            Pickup newPickup = Instantiate(pickupPrefab, transform.position, Quaternion.identity);
            newPickup.InjectItem(itemToInject);
        }
    }
}
