using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoinController : MonoBehaviour
{
    public bool canIn;
    public GameObject text;
    public GameObject rails;
    public JoinController jController;
    private void Awake()
    {
        jController = GetComponent<JoinController>();
    }

    // Key presses are only reliable in Update: OnTriggerStay runs on physics steps and misses some of them.
    private void Update()
    {
        inside();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Trigger messages still arrive when the script is disabled, and each root can only be used once.
        if (enabled && other.CompareTag("Player"))
        {
            canIn = true;
            text.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) 
        { 
            canIn = false;
            text.SetActive(false);
        }
    }

    private bool PlayerCanMove()
    {
        Transform player = rails.GetComponentInChildren<RailController>().pTransform;
        return player.GetComponent<PlayerMovement>().enabled;
    }

    private void inside() 
    {
        if (canIn && Input.GetKeyDown(KeyCode.E) && PlayerCanMove())
        {
            canIn = false;
            rails.GetComponentInChildren<RailController>().enabled = true;
            text.SetActive(false);
            jController.enabled = false;
        }
    }
}
