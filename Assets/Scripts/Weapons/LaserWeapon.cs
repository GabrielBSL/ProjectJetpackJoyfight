using Main.Scenario;
using Main.Scenario.VFX;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Utils.Objects;
using Utils.Tween;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.UI.Image;

namespace Main.Weapons
{
    public class LaserWeapon : Weapon
    {
        [Header("Laser")]
        [SerializeField] private LineRenderer lineRendererObject;
        [SerializeField] private Gradient laserGradient;
        [SerializeField] private float laserWidth = .5f;
        [SerializeField] private float laserLifetime = .5f;
        [SerializeField] private SingleParticleEffect laserHitVfx;
        [SerializeField] private Color laserHitColor;
        [SerializeField] private LayerMask laserTargets;

        protected override bool Shoot()
        {
            if (!base.Shoot())
            {
                return false;
            }

            LineRenderer laserToRenderer = PoolingHandler.Queue<LineRenderer>(this, lineRendererObject.gameObject, shootSpawnPoint.position);       
            laserToRenderer.colorGradient = laserGradient;

            laserToRenderer.startWidth = 0;
            laserToRenderer.endWidth = 0;

            var spread = Random.Range(-shotSpread, shotSpread);
            laserToRenderer.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, spread);

            RaycastHit2D[] hit = Physics2D.CircleCastAll(shootSpawnPoint.position, laserWidth, laserToRenderer.transform.right, float.PositiveInfinity, laserTargets);

            if(hit.Length == 0)
            {
                return false;
            }

            int _currentPierce = shootPierce;
            List<Vector2> laserHitPositions = new List<Vector2>();
            
            for (int i = 0; i < hit.Length; i++)
            {
                hit[i].collider.TryGetComponent(out Health detectedHealth);
                laserHitPositions.Add(hit[i].point);

                if (detectedHealth == null)
                {
                    break;
                }

                detectedHealth.ReceiveDamage(shootDamage, hit[i].point);

                _currentPierce--;
                if(_currentPierce <= 0)
                {
                    break;
                }
            }

            laserToRenderer.SetPosition(0, shootSpawnPoint.position);
            laserToRenderer.SetPosition(1, laserHitPositions[laserHitPositions.Count - 1]);

            //First tween goes from 0 to laserwidth in laserLifetime seconds
            TweenHandler.TweenFloat(0, laserWidth, laserLifetime / 2, (float value) =>
            {
                laserToRenderer.startWidth = value;
                laserToRenderer.endWidth = value;
            }, () =>
            {
                //Second tween goes from laserwidth to 0 in laserLifetime seconds, then deactivate it
                TweenHandler.TweenFloat(laserWidth, 0, laserLifetime / 2, (float value) =>
                {
                    laserToRenderer.startWidth = value;
                    laserToRenderer.endWidth = value;
                }, () =>
                {
                    laserToRenderer.gameObject.SetActive(false);
                });
            });

            for (int i = 0; i < laserHitPositions.Count; i++)
            {
                SingleParticleEffect laserHitObject = PoolingHandler.Queue<SingleParticleEffect>(this, laserHitVfx.gameObject, laserHitPositions[i]);
                laserHitObject.transform.rotation = Quaternion.LookRotation(laserToRenderer.transform.right * -1, laserToRenderer.transform.up);
                laserHitObject.ParticleSystem.startColor = laserHitColor;

                laserHitObject.Play();
            }

            return true;
        }
    }
}
