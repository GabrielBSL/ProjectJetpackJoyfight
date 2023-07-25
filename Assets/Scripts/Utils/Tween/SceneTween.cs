using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.Tween
{
    //Util class for tweens and callbacks
    public class SceneTween: MonoBehaviour
    {
        private int _tweenCount = int.MinValue;
        private Dictionary<int, Coroutine> _tweens = new Dictionary<int, Coroutine>();

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        //Receive the float and start the tween between initial value and final value given the time
        internal int TweenFloat(float initialValue, float finalValue, float duration, Action<float> onUpdate = null, Action onEnd = null)
        {
            Coroutine newTween = StartCoroutine(TweenFloatIEnumerator(initialValue, finalValue, duration, _tweenCount, onUpdate, onEnd));
            AddNewTween(newTween);

            return _tweenCount - 1;
        }

        //Receive a timer and trigger a callback when timer is over
        internal int CallbackReceiver(float duration, Action onEnd = null)
        {
            Coroutine newTween = StartCoroutine(CallbackReceiverIEnumerator(duration, _tweenCount, onEnd));
            AddNewTween(newTween);

            return _tweenCount - 1;
        }

        //Stop a specific tween
        internal void StopTween(int tweenId)
        {
            if (_tweens.ContainsKey(tweenId))
            {
                StopCoroutine(_tweens[tweenId]);
                _tweens.Remove(tweenId);
            }
        }

        private void AddNewTween(Coroutine newTween)
        {
            _tweens.Add(_tweenCount, newTween);
            _tweenCount = _tweenCount == int.MaxValue ? int.MinValue : _tweenCount + 1;
        }

        //--------------------------------
        //----------- Tweens -------------
        //--------------------------------

        //Run from initial value to final, invoking the passed actions on defined time
        private IEnumerator TweenFloatIEnumerator(float initialValue, float finalValue, float duration, int tweenId, Action<float> onUpdate = null, Action onEnd = null)
        {
            float diference = finalValue - initialValue;
            float currentValue = initialValue;

            if(duration > 0)
            {
                while ((finalValue - currentValue) * Math.Sign(diference) > 0)
                {
                    yield return null;

                    currentValue += (diference * Time.deltaTime) / duration;
                    onUpdate?.Invoke(currentValue);
                }
            }
         
            onUpdate?.Invoke(finalValue);

            onEnd?.Invoke();
            StopTween(tweenId);
        }

        //Wait for the passed time and call a callback
        private IEnumerator CallbackReceiverIEnumerator(float duration, int tweenId, Action onEnd = null)
        {
            yield return new WaitForSeconds(duration);

            onEnd?.Invoke();
            StopTween(tweenId);
        }
    }
}