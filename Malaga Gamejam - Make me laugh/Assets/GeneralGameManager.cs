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






    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        playerHealthSlider1 = GameObject.FindWithTag("HealthSlider1").GetComponent<Slider>();
        playerHealthSlider2 = GameObject.FindWithTag("HealthSlider2").GetComponent<Slider>();

        playerHP1 = GameObject.FindWithTag("p1").GetComponent<PlayerHealth>();
        playerHP2 = GameObject.FindWithTag("p2").GetComponent<PlayerHealth>();
        UpdateHealthUI();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayerDefeated()
    {

    }

    public void UpdateHealthUI()
    {
        float currentplayer1 = playerHP1.currentHealth;
        float currentplayer2 = playerHP2.currentHealth;

        currentplayer1 = Mathf.Max(0, currentplayer1);
        currentplayer2 = Mathf.Max(0, currentplayer2);

        playerHealthSlider1.maxValue = playerHP1.maxHealth / 10;
        playerHealthSlider2.maxValue = playerHP2.maxHealth / 10;

        playerHealthSlider1.value = currentplayer1 / 10;
        playerHealthSlider2.value = currentplayer2 / 10;

    }
}
