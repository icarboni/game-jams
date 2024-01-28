using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class GeneralGameManager : MonoBehaviour
{
    public static GeneralGameManager instance;
    public Slider playerHealthSlider1;
    public Slider playerHealthSlider2;
    private PlayerHealth playerHP1;
    private PlayerHealth playerHP2;

    public PlayerInput player1;
    public PlayerInput player2;


    void Start()
    {
        instance = this;

        // Assuming your sliders are initially inactive
        playerHealthSlider1.gameObject.SetActive(false);
        playerHealthSlider2.gameObject.SetActive(false);

        player1 = PlayerManager.Instance.p1;

        player2 = PlayerManager.Instance.p2;
    }

    public void PlayerJoined(int playerNumber, PlayerHealth playerHealth)
    {
        if (playerNumber == 1)
        {
            playerHealthSlider1.gameObject.SetActive(true);
            playerHP1 = playerHealth;
            playerHealthSlider1.maxValue = playerHP1.maxHealth / 10;
            UpdateHealthSlider(playerHealthSlider1, playerHP1);
        }
        else if (playerNumber == 2)
        {
            playerHealthSlider2.gameObject.SetActive(true);
            playerHP2 = playerHealth;
            playerHealthSlider2.maxValue = playerHP2.maxHealth / 10;
            UpdateHealthSlider(playerHealthSlider2, playerHP2);
        }
    }

    public void PlayerLeft(int playerNumber)
    {
        if (playerNumber == 1)
        {
            playerHealthSlider1.gameObject.SetActive(false);
        }
        else if (playerNumber == 2)
        {
            playerHealthSlider2.gameObject.SetActive(false);
        }
    }

    public void UpdateHealthUI()
    {
        if (playerHP1 != null)
            UpdateHealthSlider(playerHealthSlider1, playerHP1);

        if (playerHP2 != null)
            UpdateHealthSlider(playerHealthSlider2, playerHP2);
    }

    private void UpdateHealthSlider(Slider slider, PlayerHealth playerHealth)
    {
        float currentHealth = Mathf.Max(0, playerHealth.currentHealth);
        slider.value = currentHealth / 10;
    }
}
