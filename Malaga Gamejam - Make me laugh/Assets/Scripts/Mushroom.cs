using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mushroom : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject go = collision.transform.root.gameObject;
            go.GetComponent<CharacterController>().torso.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            Destroy(gameObject);
        }
    }
}
