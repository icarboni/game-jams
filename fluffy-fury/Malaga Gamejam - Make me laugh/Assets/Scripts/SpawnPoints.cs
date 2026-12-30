using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public List<Transform> spawnLocations = new List<Transform>();

    public Transform GetRandomTransform()
    {
        int rnd = Random.Range(0, spawnLocations.Count - 1);
        Transform spawnpoint = spawnLocations[rnd];
        spawnLocations.Remove(spawnLocations[rnd]);
        return spawnpoint;
    }
}
