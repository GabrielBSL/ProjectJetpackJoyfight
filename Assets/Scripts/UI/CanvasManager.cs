using System.Collections.Generic;
using UnityEngine;

namespace Main.UI
{
    public class CanvasManager : MonoBehaviour
    {
        public static CanvasManager instance;

        [SerializeField] private HUDUICanvas HUDUICanvas;
        [SerializeField] private CinematicUICanvas cinematicUICanvas;

        private List<UICanvas> _canvases = new List<UICanvas>();

        private void Awake()
        {
            instance = this;

            _canvases.Add(HUDUICanvas);
            _canvases.Add(cinematicUICanvas);
        }

        public void ActivateCinematicUI(bool toActivateScreenButton = true)
        {
            cinematicUICanvas.SetScreenButtonActivation(toActivateScreenButton);
            ActivateCanvas(cinematicUICanvas);
        }
        public void SetCinematicUIScreenButtonActivation(bool toActivateScreenButton)
        {
            cinematicUICanvas.SetScreenButtonActivation(toActivateScreenButton);
        }

        public void EndCinematicUI()
        {
            cinematicUICanvas?.StartCinematicEnd();
        }

        public void ActivateHUD()
        {
            ActivateCanvas(HUDUICanvas);
        }

        private void ActivateCanvas(UICanvas canvasToActivate)
        {
            foreach (UICanvas canvas in _canvases)
            {
                canvas?.gameObject.SetActive(canvas == canvasToActivate);
            }
        }

        #region HUD

        public void SetWeaponChangeIconSprite(Sprite weaponSprite)
        {
            HUDUICanvas?.SetWeaponChangeIconSprite(weaponSprite);
        }

        public void ReceivePlayerHealth(float maxHealth, float currentHealth)
        {
            HUDUICanvas?.ReceivePlayerHealth(maxHealth, currentHealth);
        }

        public void ReceivePlayerConsumable(Sprite consumableSprite)
        {
            HUDUICanvas?.ReceivePlayerConsumable(consumableSprite);
        }

        public void ReceivePlayerAbility(Sprite abilitySprite)
        {
            HUDUICanvas?.ReceivePlayerAbility(abilitySprite);
        }

        public void ReceiveAbilityCooldown(float cooldown)
        {
            HUDUICanvas?.ReceiveAbilityCooldown(cooldown);
        }

        public void ReceiveCoinsUpdate(int total)
        {
            HUDUICanvas?.ReceiveCoinsUpdate(total);
        }

        public void ReceiveInteractionUpdate(bool detected)
        {
            HUDUICanvas?.ReceiveInteractionUpdate(detected);
        }

        #endregion
    }
}
