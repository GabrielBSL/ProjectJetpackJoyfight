using System.Collections;
using UnityEngine;

namespace Utils.Objects.Internals
{
    public class SceneSpawner : MonoBehaviour
    {
        public void SpawnOverTime(GameObject objectPrefab, Vector2 positionCenter, float positionRadius, int amount, float duration, float delayToStart = 0)
        {
            StartCoroutine(SpawnOverTimeCoroutine(objectPrefab, positionCenter, positionRadius, amount, duration, delayToStart));
        }

        private IEnumerator SpawnOverTimeCoroutine(GameObject objectPrefab, Vector2 positionCenter, float positionRadius, int amount, float duration, float delayToStart = 0)
        {
            int spawnedAmount = 0;
            float timeForEachSpawn = duration / amount;

            yield return new WaitForSeconds(delayToStart);

            while(spawnedAmount < amount)
            {
                yield return new WaitForSeconds(timeForEachSpawn);

                Vector2 positionToSpawn = positionCenter + new Vector2(Random.Range(-positionRadius, positionRadius), Random.Range(-positionRadius, positionRadius));

                GameObject spawnedObject = Instantiate(objectPrefab, positionToSpawn, Quaternion.identity);
                spawnedObject.transform.parent = transform;
                spawnedAmount++;
            }
        }
    }
}
