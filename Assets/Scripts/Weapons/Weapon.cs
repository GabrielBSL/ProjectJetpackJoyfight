using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Bullet")]
    [SerializeField] private Bullet bullet;
    [SerializeField] private float bulletLifetime;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float bulletDamage;
    [SerializeField] [Range(0, 180)] private float bulletSpread;

    [Header("Points")]
    [SerializeField] private Transform leftGrip;
    [SerializeField] private Transform rightGrip;
    [SerializeField] private Transform bulletSpawnPoint;

    protected bool isActivated;

    private Queue<Bullet> bulletPoll = new Queue<Bullet>();

    private void Awake()
    {
        var newBullet = Instantiate(bullet);
        newBullet.Lifetime = bulletLifetime;
        newBullet.Damage = bulletDamage;
        newBullet.gameObject.SetActive(false);

        bulletPoll.Enqueue(newBullet);
    }

    public virtual void SetWeaponActivation(bool newState)
    {
        isActivated = newState;
    }

    protected virtual void Shoot()
    {
        Bullet bulletToShot;

        if(bulletPoll.Peek().isActiveAndEnabled)
        {
            bulletToShot = Instantiate(bullet);
            bulletToShot.Lifetime = bulletLifetime;
            bulletToShot.Damage = bulletDamage;
        }

        else
        {
            bulletToShot = bulletPoll.Dequeue();
            bulletToShot.gameObject.SetActive(true);
        }

        bulletToShot.StartLifetimeTimer();
        var spead = Random.Range(-bulletSpread, bulletSpread);

        bulletToShot.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, 90 + spead);
        bulletToShot.transform.position = bulletSpawnPoint.position;

        bulletToShot.TryGetComponent(out Rigidbody2D bulletRigidbody);
        bulletRigidbody.velocity = bulletToShot.transform.up * bulletSpeed;

        bulletPoll.Enqueue(bulletToShot);
    }

    public Vector3 LeftGrip() { return leftGrip.position; }
    public Vector3 RightGrip() { return rightGrip.position; }
}
