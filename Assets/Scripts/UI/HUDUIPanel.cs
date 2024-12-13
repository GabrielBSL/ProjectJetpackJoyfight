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
        [SerializeField] private Image crosshairFrame;
        [SerializeField] private Image crosshairInternImage;
        [SerializeField] private bool autoCrosshair;

        [Header("Action Buttons")]
        [SerializeField] private UIButton impulseButton;
        [SerializeField] private UIButton weaponButton;
        [SerializeField] private UIButton abilityButton;
        [SerializeField] private UIButton consumableButton;

        [Header("Ability")]
        [SerializeField] private Image rechargeBarImage;
        [SerializeField] private Gradient rechargeGradient;

        [Header("Energy Bar")]
        [SerializeField] private Image weaponEnergyImageBar;
        [SerializeField] private Gradient weaponGradientColor;
        [SerializeField] private Color reloadingColor;

        [Header("Health")]
        [SerializeField] private Image healthBar;
        [SerializeField] private Gradient healthBarGradient;
        [SerializeField] private TextMeshProUGUI healthBarText;

        [Header("Currency")]
        [SerializeField] private TextMeshProUGUI coinsText;

        [Header("Bar")]
        [SerializeField] private Image jetpackBar;
        [SerializeField] private Gradient jetpackBarGradient;

        [Header("Sprites")]
        [SerializeField] private Sprite interactionSprite;
        [SerializeField] private Sprite impulseSprite;

        private CanvasGroup _crosshairCanvasGroup;
        private Camera _mainCamera;

        private void Start()
        {
            crosshairFrame.TryGetComponent(out _crosshairCanvasGroup);
            coinsText.text = "0";
            rechargeBarImage.gameObject.SetActive(false);

            if (autoCrosshair)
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
            GameEvents.onPlayerConsumableUpdate += ReceivePlayerConsumable;
            GameEvents.onPlayerAbilityUpdate += ReceivePlayerAbility;
            GameEvents.onAbilityCooldown += ReceiveAbilityCooldown;
            GameEvents.onCoinsUpdate += ReceiveCoinsUpdate;
            GameEvents.onInteractableDetected += ReceiveInteractionUpdate;

            impulseButton.OnPressed(() => { GameEvents.onImpulseButtonStatus?.Invoke(true); });
            impulseButton.OnReleased(() => { GameEvents.onImpulseButtonStatus?.Invoke(false); });

            weaponButton.OnReleased(() => { GameEvents.onWeaponSwitchCommand?.Invoke(); });
            abilityButton.OnPressed(() => { GameEvents.onUseAbilityCommand?.Invoke(); });
            consumableButton.OnPressed(() => { GameEvents.onUseConsumableCommand?.Invoke(); });
        }

        private void OnDisable()
        {
            GameEvents.onWeaponEnergyUpdate -= SetWeaponEnergyImageFill;
            GameEvents.onWeaponSwitchUpdate -= SetWeaponChangeIconSprite;
            GameEvents.onClosestEnemyPosition -= RedirectCrosshair;
            GameEvents.onMainCameraUpdate -= ReceiveMainCamera;
            GameEvents.onPlayerHealthUpdate -= ReceivePlayerDamageFeedback;
            GameEvents.onPlayerConsumableUpdate -= ReceivePlayerConsumable;
            GameEvents.onPlayerAbilityUpdate -= ReceivePlayerAbility;
            GameEvents.onAbilityCooldown -= ReceiveAbilityCooldown;
            GameEvents.onCoinsUpdate -= ReceiveCoinsUpdate;
            GameEvents.onInteractableDetected += ReceiveInteractionUpdate;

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

        private void SetWeaponChangeIconSprite(Sprite weaponSprite, Sprite newCrosshairFrame, Sprite newCrosshairIntern)
        {
            weaponButton.SetIcon(weaponSprite);
            crosshairFrame.sprite = newCrosshairFrame;
            crosshairInternImage.sprite = newCrosshairIntern;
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

        private void ReceivePlayerConsumable(Sprite consumableIcon)
        {
            Color iconColor = consumableIcon == null ? new Color(1, 1, 1, 0) : new Color(1, 1, 1, 1);

            consumableButton.SetColor(iconColor);
            consumableButton.SetIcon(consumableIcon);
        }

        private void ReceivePlayerAbility(Sprite abilityIcon)
        {
            Color iconColor = abilityIcon == null ? new Color(1, 1, 1, 0) : new Color(1, 1, 1, 1);

            abilityButton.SetColor(iconColor);
            abilityButton.SetIcon(abilityIcon);
        }

        private void ReceiveAbilityCooldown(float value)
        {
            if(value == 1)
            {
                rechargeBarImage.gameObject.SetActive(false);
                return;
            }

            rechargeBarImage.gameObject.SetActive(true);
            rechargeBarImage.fillAmount = (1 - value);
            rechargeBarImage.color = rechargeGradient.Evaluate(value);
        }

        private void ReceiveCoinsUpdate(int coins)
        {
            coinsText.text = coins.ToString();
        }

        private void ReceiveInteractionUpdate(bool inInteractableArea)
        {
            impulseButton.SetIcon(inInteractableArea ? interactionSprite : impulseSprite);
            impulseButton.RemoveActions();

            if (inInteractableArea)
            {
                impulseButton.OnPressed(() => { GameEvents.onInteractionCommand?.Invoke(); });
            }
            else
            {
                impulseButton.OnPressed(() => { GameEvents.onImpulseButtonStatus?.Invoke(true); });
                impulseButton.OnReleased(() => { GameEvents.onImpulseButtonStatus?.Invoke(false); });
            }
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
            crosshairFrame.rectTransform.position = _mainCamera.WorldToScreenPoint(enemyPosition);

        }

        private void SetCrosshairPosition()
        {
            if (autoCrosshair)
            {
                return;
            }

            crosshairFrame.rectTransform.position = Mouse.current.position.ReadValue();
        }

        private void SetCrosshairInternImage(Sprite newCrosshair)
        {
            crosshairInternImage.sprite = newCrosshair;
        }
    }
}