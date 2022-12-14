using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform leftHandTarget;
    [SerializeField] private Transform rightHandTarget;

    [SerializeField] private Weapon weapon;

    [HideInInspector] public PlayerController controller;

    void Start()
    {
        weapon.transform.position = controller.Middle();
    }

    // Update is called once per frame
    void Update()
    {
        CorrectArmsTargets();
    }

    public void SetWeaponRotation(float angle)
    {
        weapon.transform.eulerAngles = new Vector3(0, 0, angle);
    }

    private void CorrectArmsTargets()
    {
        leftHandTarget.position = weapon.LeftGrip();
        rightHandTarget.position = weapon.RightGrip();
    }
}
