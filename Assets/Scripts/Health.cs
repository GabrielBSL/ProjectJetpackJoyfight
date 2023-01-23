using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth;

    private float _currentHealth;

    protected virtual void Start()
    {
        _currentHealth = maxHealth;
    }

    public virtual void ReceiveDamage(float damage)
    {
        _currentHealth -= damage;
        
        if(_currentHealth <= 0)
        {
            StartDeathSequence();
        }
    }

    protected virtual void StartDeathSequence()
    {
        
    }
}
