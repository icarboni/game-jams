using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIEnd : MonoBehaviour
{
    public AudioSource clip;
    public GameObject panelUi;
    public TMP_Text textWinner;

    public void Finish(string name)
    {
        panelUi.SetActive(true);
        textWinner.text = name;
    }
    public void StartGame()
    {
        // SceneManager.LoadScene("GameScene");
        if(SceneManager.GetActiveScene().buildIndex == 3)
        {
            SceneManager.LoadScene(2);
        }
        else
        {
            SceneManager.LoadScene(2);
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MenuScene");
        //sonido, gráficos...
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlaySoundButton()
    {
        clip.Play();
    }
}
