using AG.Events;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HUDUIPanel : MonoBehaviour
{
    [SerializeField] private RectTransform crosshairBorder;
    [SerializeField] private Image crosshairInternImage;

    [Header("Bars")]
    [SerializeField] private Image weaponEnergyImageBar;
    [SerializeField] private Image jetpackBar;
    [SerializeField] private Image healthBar;

    private void OnEnable()
    {
        GameEvents.onWeaponEnergyUpdate += SetWeaponEnergyImageFill;
    }
    private void OnDisable()
    {
        GameEvents.onWeaponEnergyUpdate -= SetWeaponEnergyImageFill;
    }

    private void Update()
    {
        SetCrosshairPosition();
    }

    private void SetCrosshairPosition()
    {
        crosshairBorder.anchoredPosition = Mouse.current.position.ReadValue();
    }

    private void SetCrosshairInternImage(Sprite newCrosshair)
    {
        crosshairInternImage.sprite = newCrosshair;
    }

    private void SetWeaponEnergyImageFill(float maxEnergy, float currentEnergy)
    {
        weaponEnergyImageBar.fillAmount = currentEnergy / maxEnergy;
    }
}
