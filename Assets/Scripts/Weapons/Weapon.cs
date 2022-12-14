using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform leftGrip;
    [SerializeField] private Transform rightGrip;

    public Vector3 LeftGrip() { return leftGrip.position; }
    public Vector3 RightGrip() { return rightGrip.position; }
}
