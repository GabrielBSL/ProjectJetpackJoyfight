using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Utils.Objects.Internals;

namespace Utils.Objects
{
    //Util class to handle all object pooling in scene. Can be stack or queue and require the caller and the pooling object reference as key
    public static class PoolingHandler
    {
        private static Dictionary<(Component, GameObject), Stack<GameObject>> _privateStack = new Dictionary<(Component, GameObject), Stack<GameObject>>();
        private static Dictionary<(Component, GameObject), Queue<GameObject>> _privateQueue = new Dictionary<(Component, GameObject), Queue<GameObject>>();

        private static Dictionary<(GameObject, PoolKey), Stack<GameObject>> _publicStack = new Dictionary<(GameObject, PoolKey), Stack<GameObject>>();
        private static Dictionary<(GameObject, PoolKey), Queue<GameObject>> _publicQueue = new Dictionary<(GameObject, PoolKey), Queue<GameObject>>();

        //Variable to hold the reference of the requested components of the pooling objects
        //Can handle multiple callers with multiple prefab references, and mulitple components of the same instantiated object
        private static Dictionary<(Component, GameObject), Dictionary<Type, List<(GameObject, dynamic)>>> _privateComponentBuffer = 
                   new Dictionary<(Component, GameObject), Dictionary<Type, List<(GameObject, dynamic)>>>();

        //The same as above, but the objects are shared to anyone who wants to get
        private static Dictionary<(GameObject, PoolKey), Dictionary<Type, List<(GameObject, dynamic)>>> _publicComponentBuffer =
                   new Dictionary<(GameObject, PoolKey), Dictionary<Type, List<(GameObject, dynamic)>>>();

        private static GameObject _poolParent;

        //Create the queue, instantate the passed object, save the instantiated object and returns the requested component T (Private)
        public static T Queue<T>(Component caller, GameObject prefabToPool, Vector3 position) where T : Component
        {
            (Component, GameObject) key = (caller, prefabToPool);

            if (!_privateQueue.ContainsKey(key))
            {
                _privateQueue[key] = new Queue<GameObject>();
            }

            GameObject queueObject;

            if (_privateQueue[key].Count == 0 || _privateQueue[key].Peek().activeInHierarchy)
            {
                queueObject = Object.Instantiate(key.Item2);
                SetParent(queueObject);
            }
            else
            {
                queueObject = _privateQueue[key].Dequeue();
            }

            queueObject.transform.position = position;
            _privateQueue[key].Enqueue(queueObject);
            queueObject.SetActive(true);

            T componentBehavior = GetPrivateComponentReference<T>(key, queueObject);

            return componentBehavior;
        }

        //Create the queue, instantate the passed object, save the instantiated object and returns the requested component T (Public)
        public static T Queue<T>(GameObject prefabToPool, PoolKey key, Vector3 position) where T : Component
        {
            if (!_publicQueue.ContainsKey((prefabToPool, key)))
            {
                _publicQueue[(prefabToPool, key)] = new Queue<GameObject>();
            }

            GameObject queueObject;

            if (_publicQueue[(prefabToPool, key)].Count == 0 || _publicQueue[(prefabToPool, key)].Peek().activeInHierarchy)
            {
                queueObject = Object.Instantiate(prefabToPool);
                SetParent(queueObject);
            }
            else
            {
                queueObject = _publicQueue[(prefabToPool, key)].Dequeue();
            }

            queueObject.transform.position = position;
            _publicQueue[(prefabToPool, key)].Enqueue(queueObject);
            queueObject.SetActive(true);

            T componentBehavior = GetPublicComponentReference<T>(prefabToPool, key, queueObject);

            return componentBehavior;
        }

        //Create the stack, instantate the passed object, save the instantiated object and returns the requested component T (Private)
        public static T Stack<T>(Component caller, GameObject prefabToPool, Vector3 position) where T : Component
        {
            (Component, GameObject) key = (caller, prefabToPool);

            if (!_privateStack.ContainsKey(key))
            {
                _privateStack[key] = new Stack<GameObject>();
            }

            GameObject stackObject;

            if (_privateStack[key].Count == 0 || _privateStack[key].Peek().activeInHierarchy)
            {
                stackObject = Object.Instantiate(key.Item2);
                SetParent(stackObject);
            }
            else
            {
                stackObject = _privateStack[key].Pop();
            }

            stackObject.transform.position = position;
            _privateStack[key].Push(stackObject);
            stackObject.SetActive(true);

            T componentBehavior = GetPrivateComponentReference<T>(key, stackObject);

            return componentBehavior;
        }

        //Create the stack, instantate the passed object, save the instantiated object and returns the requested component T (Public)
        public static T Stack<T>( GameObject prefabToPool, PoolKey key, Vector3 position) where T : Component
        {
            if (!_publicStack.ContainsKey((prefabToPool, key)))
            {
                _publicStack[(prefabToPool, key)] = new Stack<GameObject>();
            }

            GameObject stackObject;

            if (_publicStack[(prefabToPool, key)].Count == 0 || _publicStack[(prefabToPool, key)].Peek().activeInHierarchy)
            {
                stackObject = Object.Instantiate(prefabToPool);
                SetParent(stackObject);
            }
            else
            {
                stackObject = _publicStack[(prefabToPool, key)].Pop();
            }

            stackObject.transform.position = position;
            _publicStack[(prefabToPool, key)].Push(stackObject);
            stackObject.SetActive(true);

            T componentBehavior = GetPublicComponentReference<T>(prefabToPool, key, stackObject);

            return componentBehavior;
        }

        //Saves the requested component of the instanteated object, or get the already saved if it's reference exists in the dictionary (Public)
        private static T GetPrivateComponentReference<T>((Component, GameObject) key, GameObject poolingObject) where T : Component
        {
            Type type = typeof(T);

            if (_privateComponentBuffer.ContainsKey(key))
            {
                if (_privateComponentBuffer[key].ContainsKey(type))
                {
                    if (!_privateComponentBuffer[key][type].Any(ps => ps.Item1 == poolingObject))
                    {
                        poolingObject.TryGetComponent(out T tComponent);
                        _privateComponentBuffer[key][type].Add((poolingObject, tComponent));
                    }

                    return _privateComponentBuffer[key][type].Find(ps => ps.Item1 == poolingObject).Item2 as T;
                }
                else
                {
                    poolingObject.TryGetComponent(out T tComponent);

                    _privateComponentBuffer[key][type] = new List<(GameObject, dynamic)>();
                    _privateComponentBuffer[key][type].Add((poolingObject, tComponent));

                    return _privateComponentBuffer[key][type][_privateComponentBuffer[key][type].Count - 1].Item2 as T;
                }
            }
            else
            {
                poolingObject.TryGetComponent(out T tComponent);

                _privateComponentBuffer[key] = new Dictionary<Type, List<(GameObject, dynamic)>>();
                _privateComponentBuffer[key][type] = new List<(GameObject, dynamic)>();
                _privateComponentBuffer[key][type].Add((poolingObject, tComponent));

                return _privateComponentBuffer[key][type][_privateComponentBuffer[key][type].Count - 1].Item2 as T;
            }
        }

        //Saves the requested component of the instanteated object, or get the already saved if it's reference exists in the dictionary (Private)
        private static T GetPublicComponentReference<T>(GameObject objectPrefab, PoolKey key, GameObject poolingObject) where T : Component
        {
            Type type = typeof(T);

            if (_publicComponentBuffer.ContainsKey((objectPrefab, key)))
            {
                if (_publicComponentBuffer[(objectPrefab, key)].ContainsKey(type))
                {
                    if (!_publicComponentBuffer[(objectPrefab, key)][type].Any(ps => ps.Item1 == poolingObject))
                    {
                        poolingObject.TryGetComponent(out T tComponent);
                        _publicComponentBuffer[(objectPrefab, key)][type].Add((poolingObject, tComponent));
                    }

                    return _publicComponentBuffer[(objectPrefab, key)][type].Find(ps => ps.Item1 == poolingObject).Item2 as T;
                }
                else
                {
                    poolingObject.TryGetComponent(out T tComponent);

                    _publicComponentBuffer[(objectPrefab, key)][type] = new List<(GameObject, dynamic)>();
                    _publicComponentBuffer[(objectPrefab, key)][type].Add((poolingObject, tComponent));

                    return _publicComponentBuffer[(objectPrefab, key)][type][_publicComponentBuffer[(objectPrefab, key)][type].Count - 1].Item2 as T;
                }
            }
            else
            {
                poolingObject.TryGetComponent(out T tComponent);

                _publicComponentBuffer[(objectPrefab, key)] = new Dictionary<Type, List<(GameObject, dynamic)>>();
                _publicComponentBuffer[(objectPrefab, key)][type] = new List<(GameObject, dynamic)>();
                _publicComponentBuffer[(objectPrefab, key)][type].Add((poolingObject, tComponent));

                return _publicComponentBuffer[(objectPrefab, key)][type][_publicComponentBuffer[(objectPrefab, key)][type].Count - 1].Item2 as T;
            }
        }

        //Set the parent of instantiated objects to _PoolParent, for organization purposes
        private static void SetParent(GameObject poolingObject)
        {
            if(_poolParent == null)
            {
                _poolParent = new GameObject();
                _poolParent.AddComponent<ScenePoolParent>();
                _poolParent.name = "~PoolingHandler~ PoolParent";
            }

            poolingObject.transform.parent = _poolParent.transform;
        }

        //Clear all lists in case of missing parent reference
        public static void ClearReferences()
        {
            _privateStack.Clear();
            _publicStack.Clear();

            _privateQueue.Clear();
            _publicQueue.Clear();

            _privateComponentBuffer.Clear();
            _publicComponentBuffer.Clear();
        }
    }
}
