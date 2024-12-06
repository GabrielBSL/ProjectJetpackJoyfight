using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Main.Player
{
    public class PlayerCanvas : MonoBehaviour
    {
        private PlayerController _controller;

        [SerializeField] private Slider jetpackSlider;

        private void Awake()
        {
            TryGetComponent(out _controller);
            jetpackSlider?.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _controller.onJetpackMaxTankUpdate.AddListener(ReceiveNewJetpackFuelSize);
            _controller.onJetpackCurrentTankUpdate.AddListener(ReceiveCurrentJetpackFuel);
        }
        private void OnDisable()
        {
            _controller.onJetpackMaxTankUpdate.RemoveListener(ReceiveNewJetpackFuelSize);
            _controller.onJetpackCurrentTankUpdate.RemoveListener(ReceiveCurrentJetpackFuel);
        }

        private void ReceiveNewJetpackFuelSize(float size)
        {
            if(jetpackSlider != null)
            {
                jetpackSlider.maxValue = size;
            }
        }

        private void ReceiveCurrentJetpackFuel(float currentFuel)
        {
            if(jetpackSlider != null)
            {
                jetpackSlider.value = currentFuel;
                jetpackSlider.gameObject.SetActive(currentFuel != jetpackSlider.maxValue);
            }
        }
    }
}
