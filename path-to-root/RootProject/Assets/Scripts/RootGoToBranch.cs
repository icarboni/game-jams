using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RootGoToBranch : MonoBehaviour
{
    public Transform hole;
    public bool inside;
    public bool insideRoot;
    public GameObject seedPrefab;
    public Transform seedPosition;
    private float starTime;
    private float journeyLength;
    [SerializeField]
    public Renderer playerRenderer;

    private GameObject seed;

    [SerializeField]
    public float speed = 1.0f;

    private void Start()
    {
        starTime = Time.time;

        journeyLength = Vector3.Distance(seedPosition.position, hole.position);
    }

    // Update is called once per frame
    void Update()
    {
        float distCovered = (Time.time - starTime) * speed;

        float fractionOfJournery = distCovered / journeyLength;

        if (seed != null)
        {
            seed.transform.position = Vector3.Lerp(seedPosition.position, hole.position, fractionOfJournery);
        }

        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            createSeed();
            insideRoot = true;
        }

        if(insideRoot == true)
        {
            playerRenderer.enabled = false;
        }
        
        //if (insideRoot == false)
        //{
            //playerRenderer.enabled = true;
        //}
    }
        
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inside = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inside = false;
            insideRoot = false;
        }
    }

    private void createSeed()
    {

        seed = Instantiate(seedPrefab, seedPosition.position, seedPosition.rotation);
        Transform seed_rigid = seedPosition;
    }
}
