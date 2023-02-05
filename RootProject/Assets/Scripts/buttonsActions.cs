using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonsActions : MonoBehaviour
{
    public GameObject fadeEffect;
    public GameObject deathScreen;
    public GameObject buttons;

    public void ChangeScene(int _id) => SceneManager.LoadScene(_id);
}
