using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddRail : MonoBehaviour
{
    void Start()
    {
        GetComponentInParent<RailController>().railsPoints.Add(this.transform);
    }

}
