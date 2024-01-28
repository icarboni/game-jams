using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : Singleton<PlayerManager>
{
    public PlayerInputManager playerInput;
    public PlayerInput p1;
    public PlayerInput p2;
    public InputActionAsset p1Controls;
    public InputActionAsset p2Controls;

    public GameObject Player1TextToJoin;
    public GameObject Player2TextToJoin;

    public GameObject Bunny;
    public GameObject Rabbit;

    public GameObject startButton;
    public void OnPlayerJoined(PlayerInput playerInput) {
        if (p1 == null)
        {
            p1 = playerInput;
            p1Controls = p1.actions;
            Player1TextToJoin.SetActive(false);
            Bunny.SetActive(true);
        }
        else
        {
            p2 = playerInput;
            p2Controls = p2.actions;
            Player2TextToJoin.SetActive(false);
            Rabbit.SetActive(true);
        }
        if (p1 != null && p2 != null) startButton.SetActive(true);
    }
}
