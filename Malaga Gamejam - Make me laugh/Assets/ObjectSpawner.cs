using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public Collider2D _collider2D;
    public GameObject prefab;
    public Vector2 minAndMaxSpawnDuration;
    private void Start()
    {
        StartCoroutine(SpawnObject());
        
    }

    public IEnumerator SpawnObject()
    {
        Instantiate(prefab, RandomPointInBounds(_collider2D.bounds), Quaternion.identity);
        yield return new WaitForSeconds(GetRandomValueBetweenVector2());
        StartCoroutine(SpawnObject());
    }
    public float GetRandomValueBetweenVector2()
    {
        return Random.Range(minAndMaxSpawnDuration.x, minAndMaxSpawnDuration.y);
    }
    public static Vector3 RandomPointInBounds(Bounds bounds)
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}
