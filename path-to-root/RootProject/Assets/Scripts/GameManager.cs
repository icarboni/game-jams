using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance = null;
    public static GameManager Instance => _instance;
    //public GameObject fadeEffect;
    //public GameObject deathScreen;
    //public PlayerHealth healthScript;
    public bool dead;
    public int deathScene;
    public int gameScene;

    [SerializeField]
    private GameObject _player = null;

    private Transform _currentSpawnpoint = null;

    private void Start()
    {
        //healthScript = _player.GetComponent<PlayerHealth>();
        dead = false;
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void RespawnPlayer()
    {
        dead = false;
        CharacterController charController = _player.GetComponent<CharacterController>();

        if(charController != null)
        {
            charController.enabled = false;
        }
        _player.transform.position = _currentSpawnpoint.position;

        if(charController != null)
        {
            charController.enabled = true;
        }
    }

    public void SetCurrentSpawnpoint(Transform newSpawnpoint)
    {
        _currentSpawnpoint = newSpawnpoint;
    }

    /*
    private IEnumerator EventDie()
    {
        deathScreen.SetActive(true);
        //fadeEffect.SetActive(true);
        yield return new WaitForSeconds(2.1f);
        //SceneManager.LoadScene(deathScene);
    }

    public void Update()
    {
        if (healthScript.currentHealth <= 0 && !dead)
        {
            dead = true;
            StartCoroutine(EventDie());

        }
    }

    public void Restart()
    {
        Debug.Log("restart");
        RespawnPlayer();
        //fadeEffect.SetActive(false);
        SceneManager.LoadScene(gameScene);
    }
    */

    public void ChangeScene(int _id) => SceneManager.LoadScene(_id);

    // Used by the buttons in DeathScene.
    public void Restart() => ChangeScene(gameScene);
    public void MainMenu() => ChangeScene(0);

}
