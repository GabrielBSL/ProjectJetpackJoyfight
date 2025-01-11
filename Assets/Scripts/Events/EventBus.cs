using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Main.Events
{
    public static class EventBus
    {
        private static Dictionary<Type, Delegate> _delegates = new Dictionary<Type, Delegate>();

        public static void Raise(EventData data)
        {
            Type type = data.GetType();

            if(_delegates.TryGetValue(type, out Delegate _delegate))
            {
                _delegate?.DynamicInvoke(data);
            }
        }

        public static void Subscribe<T>(Action<T> action) where T : EventData
        {
            Type type = typeof(T);

            if(_delegates.ContainsKey(type))
            {
                _delegates[type] = Delegate.Combine(_delegates[type], action);
            }
            else
            {
                _delegates.Add(type, action);
            }
        }

        public static void Unsubscribe<T>(Action<T> action) where T : EventData
        {
            Type type = typeof(T);

            if (_delegates.ContainsKey(type))
            {
                _delegates[type] = Delegate.Remove(_delegates[type], action);
            }
        }
    }
}
