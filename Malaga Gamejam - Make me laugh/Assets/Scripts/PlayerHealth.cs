using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, ITakeDamage
{
    public int playerNumber;
    public static PlayerHealth Instance;
    public float maxHealth = 10;
    public float currentHealth = 10;
    public bool player1win = false;
    public bool player2win = false;
    private bool canTakeDamage = true;
    public float damageCooldown = 1f;

    // Start is called before the first frame update

    private void Awake()
    {
        Instance = this;

        GeneralGameManager gameManager = GeneralGameManager.instance;
        if (gameManager != null)
        {
            gameManager.PlayerJoined(playerNumber, this);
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
        if (canTakeDamage)
        {
            currentHealth -= damageAmount;
            Debug.Log($"Player {playerNumber} took {damageAmount} damage. Current health: {currentHealth}");

            if (currentHealth <= 0)
            {
                // Player death logic
                // GeneralGameManager.instance.PlayerDefeated();
                gameObject.SetActive(false);
            }

            StartCoroutine(DamageCooldown());
        }
    }

    IEnumerator DamageCooldown()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canTakeDamage = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("COLLISION WERKT YIPPEE");
    }
}

