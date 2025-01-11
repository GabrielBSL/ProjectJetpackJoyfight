using Main.Events;
using Main.Events.UI;
using Main.Manager;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils.Tween;

namespace Main.UI
{
    public class HUDUICanvas : UICanvas
    {
        [Header("Action Buttons")]
        [SerializeField] private UIButton actionButton;
        [SerializeField] private UIButton weaponButton;
        [SerializeField] private UIButton abilityButton;
        [SerializeField] private UIButton consumableButton;

        [Header("Pause")]
        [SerializeField] private UIButton pauseButton;

        [Header("Ability")]
        [SerializeField] private Image rechargeBarImage;
        [SerializeField] private Gradient rechargeGradient;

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

        private CanvasGroup _hudCanvasGroup;

        private void Start()
        {
            TryGetComponent(out _hudCanvasGroup);
            coinsText.text = "0";
            rechargeBarImage.gameObject.SetActive(false);

            SetButtonAction();
        }

        private void SetButtonAction()
        {
            pauseButton.OnPressed(() =>
            {
                _hudCanvasGroup.interactable = false;
                GameplayManager.instance?.ReceivePauseRequest();
            });
            actionButton.OnPressed(() =>
            {
                ActionButtonCommandEvent actionButtonEvent = new ActionButtonCommandEvent(true);
                EventBus.Raise(actionButtonEvent);
            });
            actionButton.OnReleased(() =>
            {
                ActionButtonCommandEvent actionButtonEvent = new ActionButtonCommandEvent(false);
                EventBus.Raise(actionButtonEvent);
            });
            weaponButton.OnReleased(() =>
            {
                WeaponSwitchCommandEvent weaponSwitchEvent = new WeaponSwitchCommandEvent();
                EventBus.Raise(weaponSwitchEvent);
            });
            abilityButton.OnPressed(() =>
            {
                AbilityCommandEvent abilityCommandEvent = new AbilityCommandEvent();
                EventBus.Raise(abilityCommandEvent);
            });
            consumableButton.OnPressed(() =>
            {
                ConsumableCommandEvent consumableCommandEvent = new ConsumableCommandEvent();
                EventBus.Raise(consumableCommandEvent);
            });
        }

        public void SetWeaponChangeIconSprite(Sprite weaponSprite)
        {
            weaponButton.SetIcon(weaponSprite);
        }

        public void ReceivePlayerHealth(float maxHealth, float currentHealth)
        {
            float healthPercent = currentHealth / maxHealth;

            healthBar.fillAmount = healthPercent;
            healthBar.color = healthBarGradient.Evaluate(healthPercent);
            healthBarText.text = currentHealth + " / " + maxHealth;
        }

        public void ReceivePlayerConsumable(Sprite consumableSprite)
        {
            Color iconColor = consumableSprite == null ? new Color(1, 1, 1, 0) : new Color(1, 1, 1, 1);

            consumableButton.SetColor(iconColor);
            consumableButton.SetIcon(consumableSprite);
        }

        public void ReceivePlayerAbility(Sprite abilitySprite)
        {
            Color iconColor = abilitySprite == null ? new Color(1, 1, 1, 0) : new Color(1, 1, 1, 1);

            abilityButton.SetColor(iconColor);
            abilityButton.SetIcon(abilitySprite);
        }

        public void ReceiveAbilityCooldown(float cooldown)
        {
            rechargeBarImage.gameObject.SetActive(true);

            TweenHandler.TweenFloat(0, 1, cooldown, (float value) =>
            {
                rechargeBarImage.fillAmount = (1 - value);
                rechargeBarImage.color = rechargeGradient.Evaluate(value);
            }, 
            () =>
            {
                rechargeBarImage.gameObject.SetActive(false);
            });
        }

        public void ReceiveCoinsUpdate(int total)
        {
            coinsText.text = total.ToString();
        }

        public void ReceiveInteractionUpdate(bool detected)
        {
            actionButton.SetIcon(detected ? interactionSprite : impulseSprite);
        }
    }
}