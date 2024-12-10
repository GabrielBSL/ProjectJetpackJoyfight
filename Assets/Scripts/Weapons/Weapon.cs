using Main.Events;
using Main.Modules;
using Main.Player;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Graphics")]
        [SerializeField] protected Transform weaponGraphics;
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

        private void Reset()
        {
            weaponGraphics = transform.GetChild(0);
            weaponShouderPoint = transform.GetChild(1);
            leftGrip = weaponGraphics.GetChild(1);
            rightGrip = weaponGraphics.GetChild(2);
            shootSpawnPoint = weaponGraphics.GetChild(0);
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

            GameEvents.onWeaponEnergyUpdate?.Invoke(IsReloading, maxEnergy, currentEnergy);
        }

        private void ReapplyModules()
        {
            foreach (WeaponModule module in modules)
            {
                if(module.AttachedWeapon != null)
                {
                    module.DetachWeapon();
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
            return true;
        }

        public void AddSpreadBonus(float _spread)
        {
            spreadBonus = Mathf.Max(0, spreadBonus + _spread);
        }

        public Transform ShouderPoint() {  return weaponShouderPoint; }
        public Vector3 LeftGrip() { return leftGrip.position; }
        public Vector3 RightGrip() { return rightGrip.position; }
        public SpriteRenderer Sprite() { return _weaponSpriteRenderer; }
        public Sprite CrosshairFrame() { return crosshairFrame; }
        public Sprite CrosshairIntern() { return crosshairIntern; }
    }
}
