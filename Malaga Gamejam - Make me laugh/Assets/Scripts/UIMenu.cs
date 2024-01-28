using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMenu : MonoBehaviour
{
    public AudioSource clip;

    public void Random()
    {
        
    }

    public void StartGame()
    {
       SceneManager.LoadScene("JerrysTestingScene");
    }

    public void Options()
    {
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
