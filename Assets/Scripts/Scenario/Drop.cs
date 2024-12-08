using Main.Common;
using Main.Effects;
using Main.Player;
using Unity.VisualScripting;
using UnityEngine;

namespace Main.Scenario
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Drop : MonoBehaviour
    {
        [SerializeField] private Effect pickupEffect;

        [Header("Behavior")]
        [SerializeField] private float horizontalDeaceleration;

        private Rigidbody2D _rb2d;
        private bool _picked;

        private void Awake()
        {
            TryGetComponent(out _rb2d);
        }

        private void FixedUpdate()
        {
            if(Mathf.Abs(_rb2d.velocity.x) > 0)
            {
                float newXVelocity = _rb2d.velocity.x + (horizontalDeaceleration * Time.fixedDeltaTime * Mathf.Sign(_rb2d.velocity.x) * -1);
                if(Mathf.Sign(_rb2d.velocity.x) != Mathf.Sign(newXVelocity))
                {
                    newXVelocity = 0;
                }

                _rb2d.velocity = new Vector2(newXVelocity, _rb2d.velocity.y);
            }
        }

        public void Pickup(PlayerController player)
        {
            if (_picked)
            {
                return;
            }

            pickupEffect.ApplyEffect(player);
            _picked = true;

            gameObject.SetActive(false);
        }

        public Rigidbody2D RB2D()
        {
            return _rb2d;
        }
    }
}
