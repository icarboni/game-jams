using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/MagicProjectile")]
public class MagicProjectile : ScriptableObject
{
    public GameObject prefab;
    public float launchingForce;

    public void Shoot(Vector2 dir,Vector2 pos)
    {
        GameObject go = Instantiate(prefab, pos, Quaternion.identity);
        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();

        rb.AddForce(dir * launchingForce, ForceMode2D.Impulse);
        Destroy(go, 5f);
    }
}
