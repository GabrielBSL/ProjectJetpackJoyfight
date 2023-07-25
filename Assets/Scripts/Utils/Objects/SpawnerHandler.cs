using UnityEngine;
using Utils.Objects.Internals;

namespace Utils.Objects
{
    public static class SpawnerHandler
    {
        private static SceneSpawner _sceneSpawner;

        public static void SpawnOverTime(GameObject objectPrefab, Vector2 positionCenter, float positionRadius, int amount, float duration, float delayToStart = 0)
        {
            if(_sceneSpawner == null)
            {
                CreateSceneSpawner();
            }

            _sceneSpawner.SpawnOverTime(objectPrefab, positionCenter, positionRadius, amount, duration, delayToStart);
        }

        private static void CreateSceneSpawner()
        {
            GameObject sceneSpawnerObject = new GameObject();
            _sceneSpawner = sceneSpawnerObject.AddComponent<SceneSpawner>();

            sceneSpawnerObject.name = "~SpawnerHandler~ SceneSpawner";
        }
    }
}