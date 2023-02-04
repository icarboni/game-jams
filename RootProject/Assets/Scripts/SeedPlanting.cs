using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedPlanting : MonoBehaviour
{
    public GameObject hole;
    public bool inside;
    public GameObject seed;
    public GameObject seedPosition;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            Debug.Log("E");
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
        float x = seedPosition.transform.position.x;
        float y = seedPosition.transform.position.y;
        float z = seedPosition.transform.position.z;
        GameObject seed_rigid = Instantiate(seed, new Vector3(x, y, z), seedPosition.transform.rotation);
        seed.transform.position = hole.transform.position;

    }
}
