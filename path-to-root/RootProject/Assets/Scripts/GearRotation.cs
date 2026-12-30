using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GearRotation : MonoBehaviour
{
    public float rotationsPerMinute = 4.0f;
    // Start is called before the first frame update
    void Start()
    {
      
    }
    
    // Update is called once per frame
    void Update()
    {
        transform.localRotation *= Quaternion.Euler(0, 0 , Time.deltaTime * rotationsPerMinute);
    }
}