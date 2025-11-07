using Main.Common;
using Main.Data;
using Main.Scenario;
using System.Collections.Generic;
using UnityEngine;
using Utils.Objects;
using Utils.Tween;

namespace Main.Weapons 
{
    public class ProjectileWeapon : Weapon
    {
        [Header("Bullet")]
        [SerializeField] private Bullet bullet;
        [SerializeField] private float bulletLifetime;
        [SerializeField] private float bulletSpeed;

        [Header("Special Properties")]
        [SerializeField] private float bulletAcceleration;
        [SerializeField] private float bulletTopSpeed;
        [SerializeField] private BulletSeekInfo bulletSeekInfo;

        protected override bool Shoot()
        {
            if (!base.Shoot())
            {
                return false;
            }

            Bullet bulletToShot = PoolingHandler.Queue<Bullet>(bullet.gameObject, shootSpawnPoint.position, this);

            float halfSpread = shootSpreadDegree / 2;

            var spread = Random.Range(-halfSpread * spreadBonus, halfSpread * spreadBonus);
            bulletToShot.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, 90 + spread);

            bulletToShot.Lifetime = bulletLifetime;
            bulletToShot.Damage = shootDamage;
            bulletToShot.Pierce = shootPierce;
            bulletToShot.Bounce = shootBounce;
            bulletToShot.Acceleration = bulletAcceleration;
            bulletToShot.TopSpeed = bulletTopSpeed;
            bulletToShot.SeekInfo = bulletSeekInfo;
            bulletToShot.StatusToApply = _statusesToApply.ToArray();
            bulletToShot.gameObject.SetActive(true);

            bulletToShot.TryGetComponent(out Rigidbody2D bulletRigidbody);
            bulletRigidbody.velocity = bulletToShot.transform.up * bulletSpeed;

            TweenHandler.StopTween(recoilTween);
            weaponGraphics.transform.localPosition = Vector3.zero;

            recoilTween = TweenHandler.TweenFloat(recoilAmount, 0, recoilDuration,
            onUpdate: (float value) =>
            {
                weaponGraphics.transform.localPosition = Vector2.right * -1 * transform.localScale.y * value;
            });

            return true;
        }
    }
}
