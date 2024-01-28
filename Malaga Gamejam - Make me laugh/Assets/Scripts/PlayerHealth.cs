using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int playerNumber;
    public static PlayerHealth Instance;
    public float maxHealth = 10;
    public float currentHealth = 10;
    public bool player1win = false;
    public bool player2win = false;

    // Start is called before the first frame update

    private void Awake()
    {
        Instance = this;

        GeneralGameManager gameManager = GeneralGameManager.instance;
        if (gameManager != null)
        {
            gameManager.PlayerJoined(playerNumber, GetComponent<PlayerHealth>());
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
                //playerdeath
                //GeneralGameManager.instance.PlayerDefeated();
                gameObject.SetActive(false);
               
        }
    }
}

