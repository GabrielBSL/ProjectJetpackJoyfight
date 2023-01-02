using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Bullet")]
    [SerializeField] private Bullet bullet;
    [SerializeField] private float bulletLifetime;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float bulletDamage;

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
        newBullet.gameObject.SetActive(false);

        bulletPoll.Enqueue(newBullet);
    }

    public virtual void SetWeaponActivation(bool newState)
    {
        isActivated = newState;
    }

    protected virtual void Shoot()
    {
        if(bulletPoll.Peek().isActiveAndEnabled)
        {
            var newBullet = Instantiate(bullet);
            newBullet.Lifetime = bulletLifetime;
            newBullet.StartLifetimeTimer();
            bulletPoll.Enqueue(newBullet);

            newBullet.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, 90);
            newBullet.transform.position = bulletSpawnPoint.position;

            newBullet.TryGetComponent(out Rigidbody2D bulletRigidbody);
            bulletRigidbody.velocity = transform.right * bulletSpeed;
        }

        else
        {
            var bulletToShot = bulletPoll.Dequeue();
            bulletToShot.gameObject.SetActive(true);
            bulletToShot.StartLifetimeTimer();

            bulletToShot.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, 90);
            bulletToShot.transform.position = bulletSpawnPoint.position;

            bulletToShot.TryGetComponent(out Rigidbody2D bulletRigidbody);
            bulletRigidbody.velocity = transform.right * bulletSpeed;

            bulletPoll.Enqueue(bulletToShot);
        }
    }

    public Vector3 LeftGrip() { return leftGrip.position; }
    public Vector3 RightGrip() { return rightGrip.position; }
}
