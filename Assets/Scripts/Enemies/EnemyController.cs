using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemyAttack _enemyAttack;
    private EnemyMovement _enemyMovement;
    private EnemyHealth _enemyHealth;
    private EnemyAnimation _enemyAnimation;

    // Start is called before the first frame update
    void Awake()
    {
        TryGetComponent(out _enemyAttack);
        TryGetComponent(out _enemyMovement);
        TryGetComponent(out _enemyHealth);
        TryGetComponent(out _enemyAnimation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
