using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AG.Player
{
    public class PlayerHealth : Health
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }
    }
}