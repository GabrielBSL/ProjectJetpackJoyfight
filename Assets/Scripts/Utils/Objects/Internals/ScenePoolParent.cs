using UnityEngine;
using UnityEngine.SceneManagement;

namespace Utils.Objects.Internals
{
    public class ScenePoolParent : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += ErasePool;
        }
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= ErasePool;
        }

        private void ErasePool(Scene arg0, LoadSceneMode arg1)
        {
            foreach (Transform poolItem in transform)
            {
                Destroy(poolItem.gameObject);
            }

            PoolingHandler.ClearReferences();
        }
    }
}