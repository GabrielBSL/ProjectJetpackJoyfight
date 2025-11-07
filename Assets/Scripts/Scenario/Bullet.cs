using Main.Common;
using Main.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils.Tween;

namespace Main.Scenario
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        /*
         * Too much variables for a single bullet
         * Minimizing is recommended to avoid using too much memory.
         */
        public float Lifetime { get; set; } = 10;
        public float Damage { get; set; } = 1;
        public float Pierce { get; set; } = 0;
        public float Bounce { get; set; } = 0;
        public float Acceleration { get; set; } = 0;
        public float TopSpeed { get; set; } = 0;
        
        public BulletSeekInfo SeekInfo { get; set; }

        public Status[] StatusToApply { get; set; }

        [SerializeField] private LayerMask enemyLayerMasks;
        [SerializeField] private LayerMask obstacleLayerMasks;

        [Header("Debug")]
        [SerializeField] private bool showGizmos;

        private Rigidbody2D _rigidbody2D;
        private int _lifetimeTween;
        private bool _enemyInRadius;
        private float _seekAcceleration = 0;

        private void Awake()
        {
            TryGetComponent(out _rigidbody2D);
        }

        private void OnEnable()
        {
            _lifetimeTween = TweenHandler.Callback(Lifetime, () => { gameObject.SetActive(false); });
        }

        private void FixedUpdate()
        {
            if(SeekInfo != null)
            {
                TurnTowardsEnemy();
            }

            Accelerate();
        }

        private void Accelerate()
        {
            if(_rigidbody2D.velocity.sqrMagnitude == 0 || Acceleration == 0 || _enemyInRadius)
            {
                return;
            }

            Vector2 currentDirection = _rigidbody2D.velocity;
            _rigidbody2D.velocity += currentDirection * Acceleration * Time.fixedDeltaTime;

            if (_rigidbody2D.velocity.magnitude > TopSpeed)
            {
                _rigidbody2D.velocity = _rigidbody2D.velocity.normalized * TopSpeed;
                return;
            }

            //Check if the new rigidbody direction is opposive to the previous one, if it is (meaning it is going backwards), the velocity is set to 0.
            if(Vector3.Dot(currentDirection.normalized, _rigidbody2D.velocity.normalized) == -1)
            {
                _rigidbody2D.velocity = Vector2.zero;
            }
        }

        private void TurnTowardsEnemy()
        {
            Collider2D[] enemiesInRadius = Physics2D.OverlapCircleAll(transform.position, SeekInfo.SeekRadius, enemyLayerMasks);
            _enemyInRadius = enemiesInRadius.Length > 0;

            if (!_enemyInRadius)
            {
                _seekAcceleration = 0;
                _rigidbody2D.angularVelocity = 0;
                return;
            }

            float minDistance = float.MaxValue;
            Transform target = null;

            foreach (var enemy in enemiesInRadius)
            {
                float sqrDistance = (transform.position - enemy.transform.position).sqrMagnitude;
                if (sqrDistance < minDistance)
                {
                    target = enemy.transform;
                    minDistance = sqrDistance;
                }
            }

            /*
             * Calculations for the seeking property of the bullet, it can be improved.
             */

            //Calculation to get the angularVelocity for the current frame
            Vector2 direction = (transform.position - target.position).normalized;
            float rotateAmount = Mathf.Sign(Vector3.Cross(direction, transform.up).z);
            _rigidbody2D.angularVelocity = rotateAmount * SeekInfo.RotationSpeed;

            //If bullet is going above seek top speed, it keeps that way, if not, it accelerates until reach seek top speed
            float bulletCurrentSpeed = _rigidbody2D.velocity.magnitude;
            float desiredSpeed;

            if(bulletCurrentSpeed > SeekInfo.SeekSpeed)
            {
                desiredSpeed = bulletCurrentSpeed;
            }
            else
            {
                _seekAcceleration += SeekInfo.SeekAcceleration * Time.fixedDeltaTime;
                desiredSpeed = Mathf.Min(bulletCurrentSpeed + _seekAcceleration, SeekInfo.SeekSpeed);
            }

            _rigidbody2D.velocity = transform.up * desiredSpeed;

            //The bigger the angle between the velocity vector and the target vector, it applies a counter force to avoid orbiting the target
            float deviationAngle = Vector2.Angle((target.position - transform.position).normalized, transform.up);
            float correctionForce = Mathf.Lerp(0, SeekInfo.CorrectionForce, deviationAngle / 180);

            _rigidbody2D.AddForce(-transform.up * correctionForce, ForceMode2D.Impulse);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            bool isEnemy = enemyLayerMasks == (enemyLayerMasks | (1 << collision.gameObject.layer)); 

            if (isEnemy)
            {
                collision.TryGetComponent(out Health detectedHealth);
                detectedHealth?.ReceiveDamage(Damage, StatusToApply, transform.position);

                if (Pierce <= 0)
                {
                    Deactivate();
                }

                Pierce--;
                return;
            }

            bool isObstacle = obstacleLayerMasks == (obstacleLayerMasks | (1 << collision.gameObject.layer));

            if (isObstacle)
            {
                if (Bounce <= 0)
                {
                    Deactivate();
                    return;
                }

                //Instead of transform.position for closest point reference, we use this calculation to avoid cases where tranform.position is inside wall, causing the normal to be (0, 0)
                Vector3 bulletReferencePoint = transform.position - transform.up * 3;

                // Gets the aproximate normal
                Vector3 collisionPoint = collision.ClosestPoint(bulletReferencePoint);
                Vector2 normal = (bulletReferencePoint - collisionPoint).normalized;

                // Gets the reflected direction
                Vector2 bounceDirection = Vector2.Reflect(_rigidbody2D.velocity.normalized, normal);

                _rigidbody2D.velocity = bounceDirection * _rigidbody2D.velocity.magnitude;
                transform.up = bounceDirection;

                Bounce--;
                return;
            }
        }

        private void Deactivate()
        {
            TweenHandler.StopTween(_lifetimeTween);
            gameObject.SetActive(false);
        }

        public Rigidbody2D Rb2D()
        {
            return _rigidbody2D;
        }

        private void OnDrawGizmos()
        {
            if (showGizmos && SeekInfo != null)
            {
                Gizmos.color = _enemyInRadius ? Color.red : Color.green;
                Gizmos.DrawWireSphere(transform.position, SeekInfo.SeekRadius);
            }
        }
    }
}
