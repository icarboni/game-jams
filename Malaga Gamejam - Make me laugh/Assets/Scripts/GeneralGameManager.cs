using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GeneralGameManager : MonoBehaviour
{
    public static GeneralGameManager instance;
    public PlayerInput player1;
    public PlayerInput player2;

    private PlayerHealth playerHP1;
    private PlayerHealth playerHP2;

    public Slider healthSlider1;
    public Slider healthSlider2;

    private void Start()
    {
        instance = this;

        player1 = PlayerManager.Instance.p1;
        player2 = PlayerManager.Instance.p2;

        // Assuming your players are initially active
        playerHP1 = player1.GetComponent<PlayerHealth>();
        playerHP2 = player2.GetComponent<PlayerHealth>();

        // Find sliders by tag
        healthSlider1 = GameObject.FindGameObjectWithTag("HealthSlider1").GetComponent<Slider>();
        healthSlider2 = GameObject.FindGameObjectWithTag("HealthSlider2").GetComponent<Slider>();

        // Update sliders at the start
        UpdateHealthUI();

        AudioClip music = AudioManager.Instance.GetAudioFromObjectArray(Sounds.music, "Hardcore song");

        AudioManager.Instance.PlaySound(music, .3f, "Music", Vector3.zero);
    }

    public void PlayerJoined(PlayerHealth playerHealth)
    {
        if (player1.gameObject == playerHealth.gameObject)
        {
            playerHP1 = playerHealth;
        }
        else if (player2.gameObject == playerHealth.gameObject)
        {
            playerHP2 = playerHealth;
        }
    }

    public void PlayerLeft(PlayerHealth playerHealth)
    {
        if (player1.gameObject == playerHealth.gameObject)
        {
            playerHP1 = null;
        }
        else if (player2.gameObject == playerHealth.gameObject)
        {
            playerHP2 = null;
        }
    }

    

    private void CheckForVictory()
    {
        if (playerHP1 != null && playerHP1.currentHealth <= 0)
        {
            PlayerDefeated(2); // Player 2 wins
        }
        else if (playerHP2 != null && playerHP2.currentHealth <= 0)
        {
            PlayerDefeated(1); // Player 1 wins
        }
    }

    private void PlayerDefeated(int winningPlayer)
    {
        Debug.Log($"Player {winningPlayer} wins!");
        // Add your logic for what happens when a player wins
    }

    public void UpdateHealthUI()
    {
        CheckForVictory();
        if (healthSlider1 != null && playerHP1 != null)
        {
            healthSlider1.value = playerHP1.currentHealth / playerHP1.maxHealth;
        }

        if (healthSlider2 != null && playerHP2 != null)
        {
            healthSlider2.value = playerHP2.currentHealth / playerHP2.maxHealth;
        }
    }
}
