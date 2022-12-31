using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [HideInInspector] public PlayerController controller;

    [SerializeField] private float speed;

    private float currentSpeed;

    private Rigidbody2D rigidbody2D;

    private void Awake()
    {
        TryGetComponent(out rigidbody2D);
    }

    private void FixedUpdate()
    {
        rigidbody2D.velocity = new Vector2(currentSpeed, rigidbody2D.velocity.y);
    }

    public void TranslateHorizontalInput(float value)
    {
        currentSpeed = speed * value;
    }

    public float CurrentSpeed() 
    { 
        return currentSpeed; 
    }
}
