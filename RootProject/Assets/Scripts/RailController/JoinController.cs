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

    private void OnTriggerStay(Collider other)
    {
        Invoke("inside", 5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canIn = true;
            text.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) 
        { 
            canIn = true;
            text.SetActive(false);
        }
    }

    private void inside() 
    {
        if (canIn && Input.GetKeyDown(KeyCode.E))
        {
            rails.GetComponentInChildren<RailController>().enabled = true;
            text.SetActive(false);
            jController.enabled = false;
        }
    }
}
