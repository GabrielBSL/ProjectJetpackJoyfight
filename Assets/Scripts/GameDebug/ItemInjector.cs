using Main.Modules;
using Main.Player;
using Main.Scenario;
using Main.Weapons;
using UnityEngine;

namespace Main.GameDebug
{
    public class ItemInjector : MonoBehaviour
    {
        [Header("To inject")]
        [SerializeField] private Weapon weapon;
        [SerializeField] private PlayerModule playerModule;
        [SerializeField] private WeaponModule weaponModule;
        [SerializeField] private Consumable consumable;
        [SerializeField] private Ability ability;

        [Header("Pickup")]
        [SerializeField] private Pickup pickup;

        // Start is called before the first frame update
        void Start()
        {
            if(weapon != null)
            {
                pickup.InjectItem(weapon);
                return;
            }
            if (playerModule != null)
            {
                pickup.InjectItem(playerModule);
                return;
            }
            if (weaponModule != null)
            {
                pickup.InjectItem(weaponModule);
                return;
            }
            if (consumable != null)
            {
                pickup.InjectItem(consumable);
                return;
            }
            if (ability != null)
            {
                pickup.InjectItem(ability);
                return;
            }
        }
    }
}