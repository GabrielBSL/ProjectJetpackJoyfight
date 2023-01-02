using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutomaticWeapon : Weapon
{
    [SerializeField] private float shootInterval;

    private float weaponCadenceTimer;

    private void Update()
    {
        weaponCadenceTimer = Mathf.Min(shootInterval, weaponCadenceTimer + Time.deltaTime);

        if (!isActivated)
        {
            return;
        }

        if(weaponCadenceTimer >= shootInterval)
        {
            Shoot();
            weaponCadenceTimer -= shootInterval;
        }
    }

    public override void SetWeaponActivation(bool newState)
    {
        base.SetWeaponActivation(newState);
    }

    protected override void Shoot()
    {
        base.Shoot();
    }
}
