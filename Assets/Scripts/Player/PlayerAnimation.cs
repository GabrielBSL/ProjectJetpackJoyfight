using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("Bones")]
    [SerializeField] private Transform spine1;
    [SerializeField] private Transform spine2;
    [SerializeField] private Transform head;

    [Header("Angles")]
    [SerializeField] private Vector2 spine1AngleOpening;
    [SerializeField] private Vector2 spine2AngleOpening;
    [SerializeField] private Vector2 headAngleOpening;

    [SerializeField] private Vector2 angleActivation;

    [HideInInspector] public PlayerController controller;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float referenceAngle = 0;

        if (controller.FacingRight)
        {
            referenceAngle = Mathf.Clamp(controller.mousePointerAngle, angleActivation.x, angleActivation.y);
        }

        spine1.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(90 + spine1AngleOpening.x, 90 + spine1AngleOpening.y, (referenceAngle - angleActivation.x) / (angleActivation.y - angleActivation.x)));
        spine2.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(spine2AngleOpening.x, spine2AngleOpening.y, (referenceAngle - angleActivation.x) / (angleActivation.y - angleActivation.x)));
        head.localEulerAngles = new Vector3(0, 0, Mathf.Lerp(headAngleOpening.x, headAngleOpening.y, (referenceAngle - angleActivation.x) / (angleActivation.y - angleActivation.x)));
    }
}
