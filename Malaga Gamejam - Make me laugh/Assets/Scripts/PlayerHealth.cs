using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour, ITakeDamage
{
    public int playerNumber;
    public static PlayerHealth Instance;
    public float maxHealth = 10;
    public float currentHealth = 10;
    private bool canTakeDamage = true;
    public float damageCooldown = 1f;

    private GeneralGameManager gameManager; // Reference to the GameManager

    private void Awake()
    {
        Instance = this;

        gameManager = GeneralGameManager.instance;
        if (gameManager != null)
        {
            gameManager.PlayerJoined(this);
        }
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
                // Instead of handling PlayerDefeated here, notify GameManager
                gameObject.SetActive(false);
                SceneManager.LoadScene("EndScene");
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
