using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarLife : MonoBehaviour
{
    public Image bar;
    public float actLife;
    public float maxLife;

    private void Update()
    {
        bar.fillAmount = actLife / maxLife;
    }
}
