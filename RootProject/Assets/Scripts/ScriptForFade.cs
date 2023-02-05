using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptForFade : MonoBehaviour
{
    public GameObject Panels;
    public void ActivateMenu() => Panels.SetActive(true);
}
