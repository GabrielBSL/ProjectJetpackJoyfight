using Main.Events;
using Main.Player;
using Main.Scenario;
using UnityEngine;
using Utils.Objects;
using Utils.Tween;

namespace Main.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Graphics")]
        [SerializeField] protected Transform weaponGraphics;

        [Header("Shoot")]
        [SerializeField] protected float shootDamage;
        [SerializeField] protected int shootPierce;
        [SerializeField] protected float shootEnergy;
        [SerializeField] protected float shootDelay;
        [SerializeField] [Range(0, 180)] protected float shotSpread = 3;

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

        public bool IsReloading { get; protected set; }

        protected float _currentEnergy;
        protected float weaponCadenceTimer;

        protected bool _isActivated;
        protected int _RecoilTween;
        protected PlayerAttack _playerAttack;
        protected SpriteRenderer _weaponSpriteRenderer;

        private void Reset()
        {
            weaponGraphics = transform.GetChild(0);
            leftGrip = weaponGraphics.GetChild(1);
            rightGrip = weaponGraphics.GetChild(2);
            shootSpawnPoint = weaponGraphics.GetChild(0);
        }

        protected virtual void Awake()
        {
            weaponGraphics.TryGetComponent(out _weaponSpriteRenderer);
            _currentEnergy = maxEnergy;
            weaponCadenceTimer = shootDelay;
        }

        protected virtual void Update()
        {
            if(IsReloading)
            {
                _currentEnergy += Time.deltaTime * energyRefil;

                if(_currentEnergy >= maxEnergy)
                {
                    weaponCadenceTimer = shootDelay;
                    IsReloading = false;
                }
            }

            if (!_isActivated)
            {
                return;
            }

            weaponCadenceTimer += Time.deltaTime;

            if (weaponCadenceTimer >= shootDelay)
            {
                Shoot();
                weaponCadenceTimer -= shootDelay;
            }

            GameEvents.onWeaponEnergyUpdate?.Invoke(IsReloading, maxEnergy, _currentEnergy);
        }

        public virtual void SetWeaponActivation(bool newState)
        {
            _isActivated = newState;
        }
        public void SetPlayerAttack(PlayerAttack playerAttack)
        {
            _playerAttack = playerAttack;
        }
        public void SetWeaponEnergy(float newEnergyValue)
        {
            _currentEnergy = newEnergyValue;
        }

        protected virtual bool Shoot()
        {
            if (_currentEnergy - shootEnergy < 0 || IsReloading)
            {
                IsReloading = true;
                return false;
            }

            _currentEnergy -= shootEnergy;
            return true;
        }

        public Vector3 LeftGrip() { return leftGrip.position; }
        public Vector3 RightGrip() { return rightGrip.position; }
        public SpriteRenderer Sprite() { return _weaponSpriteRenderer; }
    }
}
