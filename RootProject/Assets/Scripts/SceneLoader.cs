using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField]
    private string _sceneToLoad = null;
    [SerializeField]
    private string _sceneToUnload = null;
    [SerializeField]
    private Transform _spawnpointToSetUnloand = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(_sceneToLoad))
            {
                Scene sceneToLoad = SceneManager.GetSceneByName(_sceneToLoad);
                if (!sceneToLoad.isLoaded)
                {
                    SceneManager.LoadSceneAsync(_sceneToLoad, LoadSceneMode.Additive);
                }
            }
        }
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(_sceneToUnload))
            {
                Scene sceneToUnload = SceneManager.GetSceneByName(_sceneToUnload);
                if (sceneToUnload.isLoaded)
                {
                    SceneManager.UnloadSceneAsync(_sceneToUnload);
                    GameManager.Instance.SetCurrentSpawnpoint(_spawnpointToSetUnloand);
                    PlayerPrefs.SetString("Level", gameObject.scene.name);
                    PlayerPrefs.Save();
                }
            }
        }
    }


}