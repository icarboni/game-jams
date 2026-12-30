using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedPlanting : MonoBehaviour
{
    public Transform hole;
    public bool inside;
    public GameObject seedPrefab;
    public Transform seedPosition;
    private float starTime;
    private float journeyLength;

    private GameObject seed;

    [SerializeField]
    public float speed = 1.0f;
    [SerializeField]
    private GameObject plant;

    private Vector3 scale;

    private void Start()
    {
        starTime = Time.time;

        journeyLength = Vector3.Distance(seedPosition.position, hole.position);

        scale = new Vector3(1, 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        float distCovered = (Time.time - starTime) * speed;

        float fractionOfJournery = distCovered / journeyLength;

        if(seed != null)
        {
            seed.transform.position = Vector3.Lerp(seedPosition.position, hole.position, fractionOfJournery);
            plant.transform.localScale = scale;
        }

        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            createSeed();
        }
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
        }
    }

    private void createSeed()
    {

        seed = Instantiate(seedPrefab, seedPosition.position, seedPosition.rotation);
        Transform seed_rigid = seedPosition;
    }
}
