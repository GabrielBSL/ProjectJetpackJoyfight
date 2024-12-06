using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Main
{
    public class AnimationCallback : MonoBehaviour
    {
        public UnityEvent<int> eventCallback;
        public Action endAnimation;

        public void InvokeEventCallback(int id)
        {
            eventCallback?.Invoke(id);
        }

        public void EndAnimation()
        {
            endAnimation?.Invoke();
        }
    }
}