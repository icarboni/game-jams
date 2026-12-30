using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public int gameStartScene;
    public GameObject creditsPanel;
    // Start is called before the first frame update
    public void StartGame()
    {
        SceneManager.LoadScene(gameStartScene);
        GameManager.Instance.dead = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Credits()
    {
        creditsPanel.SetActive(true);
    }

    public void Back()
    {
        creditsPanel.SetActive(false);
    }
}
