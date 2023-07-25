using System;
using UnityEngine;

namespace Utils.Tween
{
    public static class TweenHandler
    {
        private static SceneTween _sceneTween;

        //Receive the float and start the tween between initial value and final value given the time
        public static int TweenFloat(float initialValue, float finalValue, float duration, Action<float> onUpdate = null, Action onEnd = null)
        {
            CheckSceneTween();
            return _sceneTween.TweenFloat(initialValue, finalValue, duration, onUpdate, onEnd);
        }

        //Receive a timer and trigger a callback when timer is over
        public static int CallbackReceiver(float duration, Action onEnd = null)
        {
            CheckSceneTween();
            return _sceneTween.CallbackReceiver(duration, onEnd);
        }

        //Stop a specific tween
        public static void StopTween(int tweenId)
        {
            CheckSceneTween();
            _sceneTween.StopTween(tweenId);
        }

        private static void CheckSceneTween()
        {
            if (_sceneTween == null)
            {
                GameObject tweenGameObject = new GameObject();
                tweenGameObject.name = "~TweenHandler~ SceneTween";
                _sceneTween = tweenGameObject.AddComponent<SceneTween>();
            }
        }
    }
}