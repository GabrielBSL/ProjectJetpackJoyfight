using System;
using UnityEngine;

namespace Main.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        //General Actions
        [HideInInspector] public Action<bool> LockMovement;

        //Health Actions
        [HideInInspector] public Action<float> onDamageTaken;
        [HideInInspector] public Action onDeath;

        //Animation Actions
        [HideInInspector] public Action<string> PlayAnimation;
        [HideInInspector] public Action<int> attackAnimationCallback;
        [HideInInspector] public Action<int> commonAnimationCallback;

        private void OnEnable()
        {
            onDeath += StartDeathSequence;
        }

        private void OnDisable()
        {
            onDeath -= StartDeathSequence;
        }

        private void StartDeathSequence()
        {
            gameObject.SetActive(false);
        }
    }
}
