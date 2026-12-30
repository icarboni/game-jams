using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinSpot : MonoBehaviour
{
    public bool canWin;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            canWin = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            canWin = false;
    }
    private void OnTriggerStay(Collider other)
    {
        if(canWin == true && Input.GetKeyDown(KeyCode.E))
        {
            other.gameObject.GetComponent<Animator>().SetTrigger("Sit");
            other.gameObject.GetComponentInParent<PlayerMovement>().enabled = false;  
        }
    }
}
