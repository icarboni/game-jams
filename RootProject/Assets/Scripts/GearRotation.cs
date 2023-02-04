using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GearRotation : MonoBehaviour
{
    float rotationsPerMinute = 4.0f;
    // Start is called before the first frame update
    void Start()
    {
      
    }
    
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 6.0f * rotationsPerMinute * Time.deltaTime, 0);
    }
}