using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnUI : MonoBehaviour
{
    private void Awake()
    {
        GameObject.Find("GameManager").GetComponent<GeneralGameManager>();
    }
}
