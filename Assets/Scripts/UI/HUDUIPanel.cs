using Cinemachine;
using Main.Events;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Main.UI 
{
    public class HUDUIPanel : MonoBehaviour
    {
        [Header("Crosshair")]
        [SerializeField] private RectTransform crosshairBorder;
        [SerializeField] private Image crosshairInternImage;
        [SerializeField] private bool autoCrosshair;

        [Header("Action Buttons")]
        [SerializeField] private UIButton impulseButton;
        [SerializeField] private UIButton weaponButton;
        [SerializeField] private UIButton specialButton;
        [SerializeField] private UIButton itemButton;

        [Header("Energy Bar")]
        [SerializeField] private Image weaponEnergyImageBar;
        [SerializeField] private Gradient weaponGradientColor;
        [SerializeField] private Color reloadingColor;

        [Header("Health")]
        [SerializeField] private Image healthBar;
        [SerializeField] private Gradient healthBarGradient;
        [SerializeField] private TextMeshProUGUI healthBarText;

        [Header("Bar")]
        [SerializeField] private Image jetpackBar;
        [SerializeField] private Gradient jetpackBarGradient;

        private CanvasGroup _crosshairCanvasGroup;
        private Camera _mainCamera;

        private void Start()
        {
            crosshairBorder.TryGetComponent(out _crosshairCanvasGroup);

            if(autoCrosshair)
            {
                _crosshairCanvasGroup.alpha = 0;
            }
        }

        private void OnEnable()
        {
            GameEvents.onWeaponEnergyUpdate += SetWeaponEnergyImageFill;
            GameEvents.onWeaponSwitchUpdate += SetWeaponChangeIconSprite;
            GameEvents.onClosestEnemyPosition += RedirectCrosshair;
            GameEvents.onMainCameraUpdate += ReceiveMainCamera;
            GameEvents.onPlayerHealthUpdate += ReceivePlayerDamageFeedback;
            GameEvents.onPlayerConsumableUpdate += OnReceivePlayerConsumable;

            impulseButton.OnPressed(() => { GameEvents.onImpulseButtonStatus?.Invoke(true); });
            impulseButton.OnReleased(() => { GameEvents.onImpulseButtonStatus?.Invoke(false); });

            weaponButton.OnPressed(() => { GameEvents.onWeaponSwitchCommand?.Invoke(); });
            itemButton.OnPressed(() => { GameEvents.onUseConsumableCommand?.Invoke(); });
        }

        private void OnDisable()
        {
            GameEvents.onWeaponEnergyUpdate -= SetWeaponEnergyImageFill;
            GameEvents.onWeaponSwitchUpdate -= SetWeaponChangeIconSprite;
            GameEvents.onClosestEnemyPosition -= RedirectCrosshair;
            GameEvents.onMainCameraUpdate -= ReceiveMainCamera;
            GameEvents.onPlayerHealthUpdate -= ReceivePlayerDamageFeedback;
            GameEvents.onPlayerConsumableUpdate -= OnReceivePlayerConsumable;

            impulseButton.RemoveActions();
            weaponButton.RemoveActions();
        }

        private void Update()
        {
            SetCrosshairPosition();
        }

        private void SetWeaponEnergyImageFill(bool isReloading, float maxEnergy, float currentEnergy)
        {
            float weaponEnergyRatio = currentEnergy / maxEnergy;
            weaponEnergyImageBar.color = isReloading ? reloadingColor : weaponGradientColor.Evaluate(weaponEnergyRatio);

            weaponEnergyImageBar.fillAmount = currentEnergy / maxEnergy;
        }

        private void SetWeaponChangeIconSprite(Sprite weaponSprite)
        {
            weaponButton.SetIcon(weaponSprite);
        }

        private void ReceiveMainCamera(Camera camera)
        {
            _mainCamera = camera;
        }

        private void ReceivePlayerDamageFeedback(float currentHealth, float maxHealth)
        {
            float healthPercent = currentHealth / maxHealth;

            healthBar.fillAmount = healthPercent;
            healthBar.color = healthBarGradient.Evaluate(healthPercent);
            healthBarText.text = currentHealth + " / " + maxHealth;
        }

        private void OnReceivePlayerConsumable(Sprite consumableIcon)
        {
            itemButton.SetIcon(consumableIcon);
        }

        private void RedirectCrosshair(bool detected, Vector2 enemyPosition)
        {
            if (!autoCrosshair)
            {
                return;
            }
            if (!detected)
            {
                _crosshairCanvasGroup.alpha = 0;
                return;
            }

            _crosshairCanvasGroup.alpha = 1;
            crosshairBorder.position = _mainCamera.WorldToScreenPoint(enemyPosition);

        }

        private void SetCrosshairPosition()
        {
            if (autoCrosshair)
            {
                return;
            }

            crosshairBorder.position = Mouse.current.position.ReadValue();
        }

        private void SetCrosshairInternImage(Sprite newCrosshair)
        {
            crosshairInternImage.sprite = newCrosshair;
        }
    }
}