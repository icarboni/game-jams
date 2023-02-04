using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonsActions : MonoBehaviour
{
    public GameObject fadeEffect;
    public GameObject deathScreen;
    public GameObject buttons;

    // Start is called before the first frame update
    public void Restart()
    {
        Debug.Log("restart");
        buttons.SetActive(false);
        //fadeEffect.SetActive(false);
    }

    public void MainMenu()
    {
        Debug.Log("menu");
    }
}
