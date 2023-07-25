using AG.Player;
using AG.Scenario;
using UnityEngine;
using Utils.Objects;
using Utils.Tween;

namespace AG.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Graphics")]
        [SerializeField] private Transform weaponGraphics;

        [Header("Bullet")]
        [SerializeField] private Bullet bullet;
        [SerializeField] private float bulletLifetime;
        [SerializeField] private float bulletSpeed;
        [SerializeField] private float bulletDamage;
        [SerializeField] private float bulletEnergy;
        [SerializeField] [Range(0, 180)] private float bulletSpread;

        [Header("Points")]
        [SerializeField] private Transform leftGrip;
        [SerializeField] private Transform rightGrip;
        [SerializeField] private Transform bulletSpawnPoint;

        [Header("Recoil")]
        [SerializeField] private float recoilAmount = 3;
        [SerializeField] private float recoilDuration = .2f;

        private bool _isActivated;
        private int _RecoilTween;
        private PlayerAttack _playerAttack;

        public virtual void SetWeaponActivation(bool newState)
        {
            _isActivated = newState;
        }
        public void SetPlayerAttack(PlayerAttack playerAttack)
        {
            _playerAttack = playerAttack;
        }

        protected virtual void Shoot()
        {
            if(!_playerAttack.AddEnergy(bulletEnergy * -1))
            {
                return;
            }
            Bullet bulletToShot = PoolingHandler.Queue<Bullet>(this, bullet.gameObject, bulletSpawnPoint.position);

            var spead = Random.Range(-bulletSpread, bulletSpread);
            bulletToShot.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, 90 + spead);

            bulletToShot.Lifetime = bulletLifetime;
            bulletToShot.Damage = bulletDamage;
            bulletToShot.gameObject.SetActive(true);

            bulletToShot.TryGetComponent(out Rigidbody2D bulletRigidbody);
            bulletRigidbody.velocity = bulletToShot.transform.up * bulletSpeed;

            TweenHandler.StopTween(_RecoilTween);

            _RecoilTween = TweenHandler.TweenFloat(recoilAmount, 0, recoilDuration,
            onUpdate: (float value) =>
            {
                weaponGraphics.localPosition = transform.right * -1 * transform.localScale.y * value;
            });
        }

        protected bool Activated() 
        {
            return _isActivated;
        }

        public Vector3 LeftGrip() { return leftGrip.position; }
        public Vector3 RightGrip() { return rightGrip.position; }
    }
}
