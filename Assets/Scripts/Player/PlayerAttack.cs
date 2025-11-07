using Main.Common;
using Main.Events;
using Main.Events.UI;
using Main.UI;
using Main.VCamera;
using Main.Weapons;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Utils.Graphics;

namespace Main.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAttack : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Transform Targets")]
        [SerializeField] private Transform shouderPoint;
        [SerializeField] private Transform leftHandTarget;
        [SerializeField] private Transform rightHandTarget;
        [SerializeField] private Transform weaponSlotsTransform;

        [Header("Detection")]
        [SerializeField] private float detectionRadius;
        [SerializeField] private float detectionHorizontal;
        [SerializeField] private float detectionVertical;
        [SerializeField] private LayerMask enemyLayerMask;
        [SerializeField] private LayerMask obstacleLayerMask;

        [Header("Focus")]
        [SerializeField] private Transform cameraFocusPoint;
        [SerializeField] private float focusMaxDistance;
        [SerializeField] private float playerFocusRotationVelocity;

        [Header("Weapon")]
        [SerializeField] private List<Weapon> weapons;
        [SerializeField] private int weaponCapacity = 3;
        [SerializeField] private float enemyDetectionWeaponDelay;

        [Header("Crosshair")]
        [SerializeField] private Image crosshairFrame;
        [SerializeField] private Image crosshairIntern;
        [SerializeField] private Image weaponEnergyBar;
        [SerializeField] private Color reloadingColor;
        [SerializeField] private Gradient weaponGradientColor;

        [Header("Visual")]
        [SerializeField] private bool keepArmsConsistency = false;

        private Dictionary<Status, float> _statusChance;

        private Vector2 _cameraFocusPointDestination;
        private Transform _closestEnemy;
        private float _lastFocusAngle;
        private float _focusPointAngle;
        private float _walkingDirection = 1;
        private float _weaponActivationTimer;
        private int _currentWeaponIndex = 0;
        private bool _enemyDetected;
        private bool _facingRight = true;
        private bool _fliped = false;

        public bool CanShoot { get; private set; }

        private void Awake()
        {
            TryGetComponent(out _controller);

            foreach (var weapon in weapons)
            {
                weapon.transform.position = shouderPoint.position - weapon.ShouderPoint().localPosition;
                weapon.SetPlayerAttack(this);
                weapon.gameObject.SetActive(false);
            }

            crosshairFrame.gameObject.SetActive(false);
            weapons[0].gameObject.SetActive(true);

            _statusChance = new Dictionary<Status, float>();

            foreach (Status status in Enum.GetValues(typeof(Status)))
            {
                _statusChance[status] = .5f;
            }
        }

        private void OnEnable()
        {
            _controller.onPlayerRenderUpdate.AddListener(ReceivePlayerRenderUpdate);
            _controller.onPlayerFlip.AddListener(FlipWeaponAndCrosshair);
            _controller.onHorizontalMovement.AddListener(ReceivePlayerWalkingDirection);

            EventBus.Subscribe<WeaponSwitchCommandEvent>(ChangeWeapon);
            EventBus.Subscribe<CinematicUIEvent>(SendCameraFocusPoint);
        }

        private void OnDisable()
        {
            _controller.onPlayerRenderUpdate.RemoveListener(ReceivePlayerRenderUpdate);
            _controller.onPlayerFlip.RemoveListener(FlipWeaponAndCrosshair);
            _controller.onHorizontalMovement.RemoveListener(ReceivePlayerWalkingDirection);

            EventBus.Unsubscribe<WeaponSwitchCommandEvent>(ChangeWeapon);
            EventBus.Unsubscribe<CinematicUIEvent>(SendCameraFocusPoint);
            crosshairFrame.gameObject.SetActive(false);
        }

        private void Start()
        {
            CameraController.instance?.Follow(cameraFocusPoint);
            CanvasManager.instance?.SetWeaponChangeIconSprite(weapons[0].Icon());
        }

        private void Update()
        {
            CorrectArmsTargets();
            SetCrosshairPosition();
        }

        private void FixedUpdate()
        {
            _closestEnemy = FindClosestEnemy();
            _enemyDetected = _closestEnemy != null;

            float smoothAngle;
            SetCameraFocusPointDestination(_enemyDetected ? _closestEnemy.position : shouderPoint.position);
            MoveCameraFocusPoint();

            if (!_enemyDetected) 
            {
                smoothAngle = GetSmoothAngle((Vector2)shouderPoint.position + Vector2.right * (_facingRight ? 1 : -1));
                _weaponActivationTimer = 0;
                weapons[_currentWeaponIndex].SetWeaponActivation(false);

                crosshairFrame.gameObject.SetActive(false);
            }
            else
            {
                smoothAngle = GetSmoothAngle(_closestEnemy.position);
                crosshairFrame.gameObject.SetActive(true);

                if(_walkingDirection == 0) 
                {
                    _facingRight = Mathf.Abs(smoothAngle) < 90;
                }

                _weaponActivationTimer += Time.fixedDeltaTime;
                if(_weaponActivationTimer > enemyDetectionWeaponDelay) 
                {
                    weapons[_currentWeaponIndex].SetWeaponActivation(true);
                }
            }

            SetWeaponRotation(smoothAngle);
            InvokeFocusAngleToController(smoothAngle);
        }

        private void MoveCameraFocusPoint()
        {
            cameraFocusPoint.position = Vector2.Lerp(cameraFocusPoint.position, _cameraFocusPointDestination, .1f);
        }

        private Transform FindClosestEnemy() 
        {
            Vector2 detectionBoxCorner = new Vector2(detectionHorizontal, detectionVertical);
            Collider2D[] enemies = Physics2D.OverlapAreaAll(detectionBoxCorner * -1 + (Vector2)shouderPoint.position, detectionBoxCorner + (Vector2)shouderPoint.position, enemyLayerMask);

            Transform closestEnemy = null;
            float closestDistance = float.MaxValue;

            foreach (var enemy in enemies)
            {
                Vector2 direction = (enemy.transform.position - shouderPoint.position).normalized;
                float distance = Vector2.Distance(shouderPoint.position, enemy.transform.position);

                bool hit = Physics2DDrawer.Raycast(shouderPoint.position, direction, distance, obstacleLayerMask, Color.red, Color.green);
                if (hit) 
                {
                    continue;
                }

                float distanceFromEnemy = (enemy.transform.position - shouderPoint.position).sqrMagnitude;
                if(distanceFromEnemy > closestDistance) 
                {
                    continue;
                }

                closestDistance = distanceFromEnemy;
                closestEnemy = enemy.transform;
            }

            return closestEnemy;
        }

        private float GetSmoothAngle(Vector2 focusPoint) 
        {
            Vector2 direction = (focusPoint - (Vector2)shouderPoint.position).normalized;
            _focusPointAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            if (Mathf.Abs(_focusPointAngle - _lastFocusAngle) > 180)
            {
                _lastFocusAngle *= -1;
            }

            _lastFocusAngle = Mathf.Lerp(_lastFocusAngle, _focusPointAngle, .25f);
            return _lastFocusAngle;
        }

        private void SetWeaponRotation(float angle)
        {
            weaponSlotsTransform.eulerAngles = new Vector3(0, 0, angle);
        }

        public void SetWeaponEnergyBar(bool isReloading, float maxEnergy, float currentEnergy)
        {
            float weaponEnergyRatio = currentEnergy / maxEnergy;

            weaponEnergyBar.color = isReloading ? reloadingColor : weaponGradientColor.Evaluate(weaponEnergyRatio);
            weaponEnergyBar.fillAmount = currentEnergy / maxEnergy;
        }

        public void ReceiveNewWeapon(Weapon newWeapon)
        {
            if(weapons.Count >= weaponCapacity)
            {
                return;
            }

            Weapon instanciatedWeapon = Instantiate(newWeapon, weaponSlotsTransform);
            instanciatedWeapon.transform.position = shouderPoint.position - instanciatedWeapon.ShouderPoint().localPosition;

            weapons.Add(instanciatedWeapon);
            ChangeWeapon();
        }

        public void ChangeWeapon(WeaponSwitchCommandEvent eventData = null)
        {
            if (weapons[_currentWeaponIndex].IsReloading)
            {
                weapons[_currentWeaponIndex].SetWeaponEnergy(0);
            }

            weapons[_currentWeaponIndex].gameObject.SetActive(false);
            _currentWeaponIndex++;

            if(_currentWeaponIndex >= weapons.Count || _currentWeaponIndex >= weaponCapacity)
            {
                _currentWeaponIndex = 0;
            }

            Weapon currentWeapon = weapons[_currentWeaponIndex];
            currentWeapon.gameObject.SetActive(true);

            crosshairFrame.sprite = currentWeapon.CrosshairFrame();
            crosshairIntern.sprite = currentWeapon.CrosshairIntern();

            CanvasManager.instance?.SetWeaponChangeIconSprite(currentWeapon.Icon());
        }

        public Dictionary<Status, float> GetStatusChance()
        {
            return _statusChance;
        }

        private void SendCameraFocusPoint(CinematicUIEvent eventData)
        {
            if (eventData.activating)
            {
                return;
            }

            CameraController.instance?.Follow(cameraFocusPoint);
        }

        private void InvokeFocusAngleToController(float angle) 
        {
            _controller.onFocusPointUpdate?.Invoke(angle);
        }

        private void SetCameraFocusPointDestination(Vector2 focusPoint)
        {
            Vector2 shouder2dPos = (Vector2)shouderPoint.position;
            if(focusPoint == shouder2dPos) 
            {
                _cameraFocusPointDestination = shouder2dPos;
                return;
            }

            float enemyDistanceFromShouder = (focusPoint - shouder2dPos).sqrMagnitude;
            float focusDistance = Mathf.Lerp(0, focusMaxDistance, enemyDistanceFromShouder / (detectionRadius * detectionRadius));

            Vector2 focusPointNewPosition = (focusPoint - shouder2dPos).normalized * focusDistance;
            _cameraFocusPointDestination = shouder2dPos + focusPointNewPosition;
        }

        private void ReceivePlayerWalkingDirection(float walkingDirection) 
        {
            _walkingDirection = walkingDirection;

            if (_facingRight && walkingDirection < 0) 
            {
                _facingRight = false;
            }
            else if(!_facingRight && walkingDirection > 0) 
            {
                _facingRight = true;
            }
        }

        private void FlipWeaponAndCrosshair(bool toRight)
        {
            foreach (Weapon weapon in weapons)
            {
                weapon.transform.localScale = new Vector3(1, toRight ? 1 : -1, 1);
            }

            Vector3 currentScale = crosshairFrame.transform.localScale;
            Vector3 newScale = new Vector3(Mathf.Abs(currentScale.x) * (toRight ? 1 : -1), currentScale.y, currentScale.z);

            crosshairFrame.transform.localScale = newScale;

            _fliped = !toRight;
        }

        private void CorrectArmsTargets()
        {
            Vector2 leftGrip = weapons[_currentWeaponIndex].LeftGrip();
            Vector2 rightGrip = weapons[_currentWeaponIndex].RightGrip();

            leftHandTarget.position = _fliped || !keepArmsConsistency ? leftGrip : rightGrip;
            rightHandTarget.position = _fliped || !keepArmsConsistency ? rightGrip : leftGrip;
        }
        private void SetCrosshairPosition()
        {
            if(!_enemyDetected)
            {
                return;
            }

            crosshairFrame.transform.position = _closestEnemy.position;
        }

        private void ReceivePlayerRenderUpdate(bool renderStatus)
        {
            weapons[_currentWeaponIndex].Renderer().enabled = renderStatus;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _enemyDetected ? Color.red : Color.green;

            Vector3 upperRight = new Vector3(detectionHorizontal, detectionVertical);
            Vector3 lowerLeft = upperRight * -1;
            Vector3 upperLeft = upperRight * new Vector2(-1, 1);
            Vector3 lowerRight = lowerLeft * new Vector2(-1, 1);

            Gizmos.DrawLine(lowerLeft + shouderPoint.position, lowerRight + shouderPoint.position);
            Gizmos.DrawLine(upperLeft + shouderPoint.position, upperRight + shouderPoint.position);
            Gizmos.DrawLine(lowerLeft + shouderPoint.position, upperLeft + shouderPoint.position);
            Gizmos.DrawLine(lowerRight + shouderPoint.position, upperRight + shouderPoint.position);
        }
    }
}