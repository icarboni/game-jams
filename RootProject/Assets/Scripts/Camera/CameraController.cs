using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Transform pTransform;
    public Vector3 offSet;
    public float smooth;
    private void Awake()
    {
        pTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        CameraFollowPlayer();
    }

    private void CameraFollowPlayer() 
    {
        transform.position = Vector3.Lerp(transform.position, pTransform.position + offSet, Time.fixedDeltaTime * smooth);
    }
}
