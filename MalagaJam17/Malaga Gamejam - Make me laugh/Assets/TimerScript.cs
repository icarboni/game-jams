

using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerScript : MonoBehaviour
{
    public float timerDuration = 15f;  // Set the duration of the timer in seconds
    private float timer;

    void Start()
    {
        timer = timerDuration;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SwitchToJerrysTestingScene();
        }
    }

    void SwitchToJerrysTestingScene()
    {
        SceneManager.LoadScene("JerrysTestingScene");
    }
}
