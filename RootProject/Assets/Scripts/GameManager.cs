using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance = null;
    public static GameManager Instance => _instance;

    [SerializeField]
    private GameObject _player = null;
    [SerializeField]
    public float playerHealth = 0.0f;

    private Transform _currentSpawnpoint = null;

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

    public void EventDie()
    {
        RespawnPlayer();
    }
}
