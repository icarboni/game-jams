using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GeneralGameManager : MonoBehaviour
{

    public static GeneralGameManager instance;
    public Slider playerHealthSlider1;
    public Slider playerHealthSlider2;
    public PlayerHealth playerHP1;
    public PlayerHealth playerHP2;






    void Start()
    {
        instance = this;
        playerHealthSlider1 = GameObject.FindWithTag("HealthSlider1").GetComponent<Slider>();
        playerHealthSlider2 = GameObject.FindWithTag("HealthSlider2").GetComponent<Slider>();

        playerHP1 = GameObject.FindWithTag("player1").GetComponent<PlayerHealth>();
        playerHP2 = GameObject.FindWithTag("player2").GetComponent<PlayerHealth>();
        UpdateHealthUI();

    }

    void Update()
    {
        
    }
    public void PlayerDefeated()
    {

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
}
