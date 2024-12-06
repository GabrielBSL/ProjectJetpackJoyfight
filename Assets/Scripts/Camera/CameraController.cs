using Main.Events;
using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.VCamera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private CinemachineVirtualCamera _virtualCamera;
        [SerializeField] private Camera _mainCamera;

        private void OnEnable()
        {
            GameEvents.onCameraFollowUpdate += Follow;
        }
        private void OnDisable()
        {
            GameEvents.onCameraFollowUpdate -= Follow;
        }

        private void Start()
        {
            GameEvents.onMainCameraUpdate?.Invoke(_mainCamera);
        }

        public void Follow(Transform toFollow) 
        {
            _virtualCamera.Follow = toFollow;
        }
    }
}
