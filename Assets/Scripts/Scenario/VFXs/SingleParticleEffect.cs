using UnityEngine;

namespace Main.Scenario.VFX
{
    public class SingleParticleEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;
        public ParticleSystem ParticleSystem { get { return _particleSystem; } }

        private void Awake()
        {
            TryGetComponent(out _particleSystem);
        }

        public void Play()
        {
            _particleSystem.Play();
        }

    }
}
