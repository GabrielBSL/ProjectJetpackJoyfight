using Main.Weapons;
using UnityEngine;

namespace Main.Modules
{
    public class WeaponModule : ScriptableObject
    {
        public Weapon AttachedWeapon { get; protected set; }

        public virtual void AttachWeapon(Weapon weapon)
        {
            AttachedWeapon = weapon;
        } 

        public virtual void DetachWeapon()
        {
            AttachedWeapon = null;
        }
    }
}