using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float launchingForce;
    public float lifeTime = 5f;
    public virtual void Shoot(Vector2 dir, Vector2 pos)
    {
        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();

        rb.AddForce(dir * launchingForce, ForceMode2D.Impulse);
        Destroy(gameObject, lifeTime);
    }
    public virtual void OnCollisionHit(Collision2D collision)
    {
        Debug.Log("Hit on " + collision.transform.root.name);
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            OnCollisionHit(collision);
        }
    }

}
