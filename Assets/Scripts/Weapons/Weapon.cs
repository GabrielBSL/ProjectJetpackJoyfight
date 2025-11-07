using Main.Common;
using Main.Modules;
using Main.Player;
using Main.Scenario;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Main.Weapons
{
    public class Weapon : MonoBehaviour, Item
    {
        [Header("Description")]
        [SerializeField] protected string weaponName;
        [SerializeField] protected string weaponDescription;
        [SerializeField] protected int basePrice;
        [SerializeField] protected Rarity weaponRarity;
        [SerializeField] protected Pool weaponPool;

        [Header("Graphics")]
        [SerializeField] protected SpriteRenderer weaponGraphics;
        [SerializeField] protected Transform weaponShouderPoint;
        [SerializeField] protected Sprite crosshairFrame;
        [SerializeField] protected Sprite crosshairIntern;

        [Header("Shoot")]
        [SerializeField] protected float shootDamage;
        [SerializeField] protected int shootPierce;
        [SerializeField] protected int shootBounce;
        [SerializeField] protected float shootEnergy;
        [SerializeField] protected float shootDelay;
        [SerializeField] [Range(0, 180)] protected float shootSpreadDegree = 3;


        [System.Serializable]
        protected struct StatusChance
        {
            public Status status;
            [Range(0, 1)] public float chance;
        }

        [Header("Status")]
        [SerializeField] protected StatusChance[] statusChance;

        [Header("Points")]
        [SerializeField] protected Transform leftGrip;
        [SerializeField] protected Transform rightGrip;
        [SerializeField] protected Transform shootSpawnPoint;

        [Header("Energy")]
        [SerializeField] protected float maxEnergy;
        [SerializeField] protected float energyRefil;

        [Header("Recoil")]
        [SerializeField] protected float recoilAmount = .15f;
        [SerializeField] protected float recoilDuration = .2f;

        [Header("Modules")]
        [SerializeField] protected List<WeaponModule> modules;
        [SerializeField] protected int moduleCapacity = 1;

        [Header("Debug")]
        [SerializeField] private bool reapplyModules;

        public bool IsReloading { get; protected set; }

        protected float currentEnergy;
        protected float weaponCadenceTimer;

        protected float spreadBonus = 1;

        protected bool isActivated;
        protected int recoilTween;
        protected PlayerAttack _playerAttack;
        protected SpriteRenderer _weaponSpriteRenderer;
        protected List<Status> _statusesToApply;

        private ItemType _pickupType = ItemType.weapon;
        private bool _repeatableItem;

        private void Reset()
        {
            transform.GetChild(0).TryGetComponent(out weaponGraphics);
            weaponShouderPoint = transform.GetChild(1);
            leftGrip = weaponGraphics.transform.GetChild(1);
            rightGrip = weaponGraphics.transform.GetChild(2);
            shootSpawnPoint = weaponGraphics.transform.GetChild(0);
        }

        protected virtual void Awake()
        {
            weaponGraphics.TryGetComponent(out _weaponSpriteRenderer);
            currentEnergy = maxEnergy;
            weaponCadenceTimer = shootDelay;
        }

        protected virtual void Start()
        {
            foreach (var module in modules)
            {
                if(module == null)
                {
                    continue;
                }

                module.AttachWeapon(this);
            }
        }

        protected virtual void Update()
        {
            if(reapplyModules)
            {
                reapplyModules = false;
                ReapplyModules();
            }

            if(IsReloading)
            {
                currentEnergy += Time.deltaTime * energyRefil;

                if(currentEnergy >= maxEnergy)
                {
                    weaponCadenceTimer = shootDelay;
                    IsReloading = false;
                }

                _playerAttack?.SetWeaponEnergyBar(IsReloading, maxEnergy, currentEnergy);
            }

            if (!isActivated)
            {
                return;
            }

            weaponCadenceTimer += Time.deltaTime;

            if (weaponCadenceTimer >= shootDelay)
            {
                Shoot();
                weaponCadenceTimer -= shootDelay;
            }

        }

        private void ReapplyModules()
        {
            foreach (WeaponModule module in modules)
            {
                if(module.Attached)
                {
                    module.DetachWeapon(this);
                }
                module.AttachWeapon(this);
            }
        }

        public virtual void SetWeaponActivation(bool newState)
        {
            isActivated = newState;
        }
        public void SetPlayerAttack(PlayerAttack playerAttack)
        {
            _playerAttack = playerAttack;
        }
        public void SetWeaponEnergy(float newEnergyValue)
        {
            currentEnergy = newEnergyValue;
        }

        protected virtual bool Shoot()
        {
            if (currentEnergy - shootEnergy < 0 || IsReloading)
            {
                IsReloading = true;
                return false;
            }

            currentEnergy -= shootEnergy;
            _playerAttack?.SetWeaponEnergyBar(IsReloading, maxEnergy, currentEnergy);

            _statusesToApply = new List<Status>();
            var playerStatusChance = _playerAttack.GetStatusChance();

            foreach (Status playerStatus in playerStatusChance.Keys)
            {
                float chance = playerStatusChance[playerStatus];
                for (int i = 0; i < statusChance.Length; i++)
                {
                    if (statusChance[i].status == playerStatus)
                    {
                        chance += statusChance[i].chance;
                        break;
                    }
                }

                if(chance == 0)
                {
                    continue;
                }

                float randomChance = Random.Range(0, 1);
                if(chance > randomChance)
                {
                    _statusesToApply.Add(playerStatus);
                }
            }

            return true;
        }

        public void AddSpreadBonus(float _spread)
        {
            spreadBonus = Mathf.Max(0, spreadBonus + _spread);
        }

        public void Pick(PlayerController player)
        {
            player.TryGetComponent(out _playerAttack);
            _playerAttack.ReceiveNewWeapon(this);
        }

        public Transform ShouderPoint() {  return weaponShouderPoint; }
        public Vector3 LeftGrip() { return leftGrip.position; }
        public Vector3 RightGrip() { return rightGrip.position; }
        public Sprite CrosshairFrame() { return crosshairFrame; }
        public Sprite CrosshairIntern() { return crosshairIntern; }
        public string Name() { return weaponName; }
        public string Description() { return weaponDescription; }
        public Sprite Icon() { return weaponGraphics.sprite; }
        public ItemType Type() { return _pickupType; }
        public int Price() { return basePrice; }
        public bool Repeatable() { return _repeatableItem; }
        public Pool Pool() { return weaponPool; }
        public Rarity Rarity() { return weaponRarity; }
        public SpriteRenderer Renderer() { return weaponGraphics; }
    }
}
