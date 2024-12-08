using Main.Scenario;
using UnityEngine;
using Utils.Objects;

namespace Main.Enemy
{
    public class EnemyDrop : MonoBehaviour
    {
        [System.Serializable]
        private struct DropInfo
        {
            public Drop drop;
            public float dropChance;
            public int amountMin;
            public int amountMax;
        }

        [System.Serializable]
        private enum Burst
        {
            cone,
            circle
        }

        private EnemyController _controller;

        [Header("Drops")]
        [SerializeField, Range(0, 1)] private float dropChance;
        [SerializeField] private DropInfo[] drops;

        [Header("Spawn")]
        [SerializeField] private Burst burstMode;
        [SerializeField] private float pushForceMin;
        [SerializeField] private float pushForceMax;

        [Header("Debug")]
        [SerializeField] private bool showGizmos = true;
        [SerializeField] private Color minForceColor;
        [SerializeField] private Color maxForceColor;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void OnEnable()
        {
            _controller.onDeath += TryDrop;
        }
        private void OnDisable()
        {
            _controller.onDeath -= TryDrop;
        }

        public void TryDrop()
        {
            float chance = Random.Range(0, 1);

            if (chance > dropChance)
            {
                Debug.Log("no chance");
                return;
            }

            float dropsTotalChance = 0;
            for (int i = 0; i < drops.Length; i++)
            {
                dropsTotalChance += drops[i].dropChance;
            }

            float selectedDropChance = Random.Range(0, dropsTotalChance);
            float currentDropChance = 0;

            for (int i = 0; i < drops.Length; i++)
            {
                currentDropChance += drops[i].dropChance;
                if (currentDropChance < selectedDropChance)
                {
                    continue;
                }

                float amount = Random.Range(drops[i].amountMin, drops[i].amountMax + 1);

                for (int j = 0; j < amount; j++)
                {
                    float force = Random.Range(pushForceMin, pushForceMax);
                    float horizontalDirection = Random.Range(-force, force);
                    float verticalDirection = 0;

                    if (burstMode == Burst.cone)
                    {
                        verticalDirection = force;
                    }
                    else if (burstMode == Burst.circle)
                    {
                        verticalDirection = Random.Range(-force, force);
                    }

                    Vector2 direction = new Vector2(horizontalDirection, verticalDirection).normalized;

                    Drop newDrop = PoolingHandler.Queue<Drop>(drops[i].drop.gameObject, transform.position, PoolKey.coin);
                    newDrop.RB2D().AddForce(direction * force, ForceMode2D.Impulse);
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
            {
                return;
            }

            float halfMin = pushForceMin / 2;
            float halfMax = pushForceMax / 2;

            Gizmos.color = minForceColor;

            if (burstMode == Burst.cone)
            {
                Gizmos.DrawLine(transform.position, transform.position + new Vector3(-halfMin, halfMin));
                Gizmos.DrawLine(transform.position, transform.position + new Vector3(halfMin, halfMin));
                Gizmos.DrawLine(transform.position + new Vector3(-halfMin, halfMin), transform.position + new Vector3(halfMin, halfMin));

                Gizmos.color = maxForceColor;
                Gizmos.DrawLine(transform.position + new Vector3(-halfMin, halfMin), transform.position + new Vector3(-halfMax, halfMax));
                Gizmos.DrawLine(transform.position + new Vector3(halfMin, halfMin), transform.position + new Vector3(halfMax, halfMax));
                Gizmos.DrawLine(transform.position + new Vector3(-halfMax, halfMax), transform.position + new Vector3(halfMax, halfMax));
            }
            else
            {
                Gizmos.DrawWireSphere(transform.position, halfMin);

                Gizmos.color = maxForceColor;
                Gizmos.DrawWireSphere(transform.position, halfMax);
            }
        }
    }
}