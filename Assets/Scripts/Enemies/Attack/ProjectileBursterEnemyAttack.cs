using AG.Scenario;
using UnityEngine;
using Utils.Objects;
using Utils.References;
using Utils.Tween;

namespace AG.Enemy.Attack
{
    public class ProjectileBursterEnemyAttack : EnemyAttack
    {
        [Header("Main")]
        [SerializeField] private float referenceAngle;
        [SerializeField] private string attackAnimationName;

        [Header("Projectile")]
        [SerializeField] private EnemyBullet bullet;
        [SerializeField] private float bulletSpeed;
        [SerializeField] private float bulletDamage = 1;
        [SerializeField] private float spawnDistanceFromCenter;

        [Header("Burst")]
        [SerializeField] private float angleToAddPerBurst;
        [SerializeField] private int amountPerBurst;

        [Header("Timer")]
        [SerializeField] private float delayBetweenAttacks;

        [Header("Debug")]
        [SerializeField] private bool showGizmos;
        [SerializeField] private Color lineColor;

        private float _angleDifferenceBetweenProjectiles;

        private int _attackDelayTween;
        private int _amountPerBurstGizmo;

        protected override void Awake()
        {
            base.Awake();
            _angleDifferenceBetweenProjectiles = 360 / amountPerBurst;

            _attackDelayTween = TweenHandler.CallbackReceiver(delayBetweenAttacks, StartAttackBehavior);
        }

        private void StartAttackBehavior()
        {
            Controller().LockMovement?.Invoke(true);
            Controller().PlayAnimation?.Invoke(attackAnimationName);
        }

        protected override void ReceiveAttackAnimationCallback(int id)
        {
            for (int i = 0; i < amountPerBurst; i++)
            {
                Vector2 pointDirection = GetReferencePosition(transform.position, referenceAngle, i);
                Vector2 spawnPoint = GetSpawnPoint(pointDirection);

                EnemyBullet spawnedBullet = PoolingHandler.Queue<EnemyBullet>(bullet.gameObject, PoolKey.enemyBullet, spawnPoint);
                spawnedBullet.transform.eulerAngles = new Vector3(0, 0, GetCurrentAngle(referenceAngle, i));

                spawnedBullet.Rb2D().velocity = spawnedBullet.transform.right * bulletSpeed;
                spawnedBullet.Damage = bulletDamage;
            }

            TweenHandler.StopTween(_attackDelayTween);
            _attackDelayTween = TweenHandler.CallbackReceiver(delayBetweenAttacks, StartAttackBehavior);
        }

        private Vector2 GetReferencePosition(Vector2 position, float angle, int index)
        {
            return Position.GetFinalLinePointInAngle(position, GetCurrentAngle(angle, index));
        }

        private float GetCurrentAngle(float angle, int index)
        {
            return (_angleDifferenceBetweenProjectiles * index) + angle;
        }

        private Vector2 GetSpawnPoint(Vector2 pointDirection)
        {
            Vector2 positionDiference = pointDirection - (Vector2)transform.position;
            Vector2 spawnPoint = (Vector2)transform.position + (positionDiference * spawnDistanceFromCenter);

            return spawnPoint;
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
            {
                return;
            }

            Gizmos.color = lineColor;
           
            if(_amountPerBurstGizmo != amountPerBurst)
            {
                _angleDifferenceBetweenProjectiles = 360 / amountPerBurst;
                _amountPerBurstGizmo = amountPerBurst;
            }

            for (int i = 0; i < amountPerBurst; i++)
            {
                Vector2 pointDirection = GetReferencePosition(transform.position, referenceAngle, i);
                Debug.DrawLine(transform.position, pointDirection);

                Vector2 spawnPoint = GetSpawnPoint(pointDirection);
                Gizmos.DrawWireSphere(spawnPoint, .1f);
            }
        }
    }
}