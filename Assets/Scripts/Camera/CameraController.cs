using Main.Events;
using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.VCamera
{
    public class CameraController : MonoBehaviour
    {
        public static CameraController instance;

        [SerializeField] private CinemachineVirtualCamera _virtualCamera;
        [SerializeField] private Camera _mainCamera;

        private void Awake()
        {
            instance = this;
        }

        public void Follow(Transform toFollow) 
        {
            _virtualCamera.Follow = toFollow;
        }
    }
}
