using AG.Events;
using AG.Weapons;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AG.Player
{
    public class PlayerAttack : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Inputs")]
        [SerializeField] private InputAction shootInput;

        [Header("Energy")]
        [SerializeField] private float maxEnergy;
        [SerializeField] private float energyRefil;

        [Header("Transform Targets")]
        [SerializeField] private Transform shouderPoint;
        [SerializeField] private Transform leftHandTarget;
        [SerializeField] private Transform rightHandTarget;

        [Header("Weapon")]
        [SerializeField] private Weapon weapon;

        private float _currentEnergy;
        private float _lastFrameEnergy;

        public bool CanShoot { get; private set; }

        private void Awake()
        {
            shootInput.performed += _ => InterpretWeaponShoot(true);
            shootInput.canceled += _ => InterpretWeaponShoot(false);

            _currentEnergy = maxEnergy;

            TryGetComponent(out _controller);
            weapon.transform.position = shouderPoint.position;
            weapon.SetPlayerAttack(this);
        }

        private void OnEnable()
        {
            shootInput.Enable();
            _controller.onCharacterFlip.AddListener(FlipWeapon);
            _controller.onMousePositionUpdate.AddListener(SetWeaponRotation);
        }

        private void OnDisable()
        {
            shootInput.Disable();
            _controller.onCharacterFlip.RemoveListener(FlipWeapon);
            _controller.onMousePositionUpdate.RemoveListener(SetWeaponRotation);
        }

        private void Start()
        {
            weapon.transform.position = shouderPoint.position;
        }

        private void Update()
        {
            CorrectArmsTargets();
            _currentEnergy = Mathf.Min(maxEnergy, _currentEnergy + (Time.deltaTime * energyRefil));

            if(_currentEnergy != _lastFrameEnergy)
            {
                Debug.Log("test");
                GameEvents.onWeaponEnergyUpdate?.Invoke(maxEnergy, _currentEnergy);
            }
        }

        private void LateUpdate()
        {
            _lastFrameEnergy = _currentEnergy;
        }

        private void InterpretWeaponShoot(bool context)
        {
            weapon.SetWeaponActivation(context);
        }

        private void SetWeaponRotation(Vector2 mousePosition)
        {
            Vector2 direction = (mousePosition - (Vector2)shouderPoint.position).normalized;
            weapon.transform.eulerAngles = new Vector3(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }

        private void FlipWeapon(bool toRight)
        {
            weapon.transform.localScale = new Vector3(1, toRight ? 1 : -1, 1);
        }

        private void CorrectArmsTargets()
        {
            leftHandTarget.position = weapon.LeftGrip();
            rightHandTarget.position = weapon.RightGrip();
        }

        public bool AddEnergy(float energyToApply)
        {
            if(_currentEnergy + energyToApply < 0)
            {
                return false;
            }

            _currentEnergy = Mathf.Min(maxEnergy, _currentEnergy + energyToApply);
            return true;
        }
    }
}