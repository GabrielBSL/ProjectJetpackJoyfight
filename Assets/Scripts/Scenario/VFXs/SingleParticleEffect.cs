using UnityEngine;

namespace AG.Scenario.VFX
{
    public class SingleParticleEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;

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
