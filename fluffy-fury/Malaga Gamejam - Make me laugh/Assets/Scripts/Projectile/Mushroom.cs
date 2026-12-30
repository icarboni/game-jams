using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mushroom : Projectile
{
    public override void OnCollisionHit(Collision2D collision)
    {
        base.OnCollisionHit(collision);
        Transform head = collision.transform.root.transform.Find("Player Model/Torso/Head");
        if (head.localScale.y > 1.7) { return; Destroy(gameObject); }
        head.localScale = new Vector3(head.localScale.x * 1.2f, head.localScale.y * 1.2f, head.localScale.z * 1.2f);
        head.GetComponent<Rigidbody2D>().mass *= 2f;
        head.localPosition = new Vector3(head.localPosition.x, head.localPosition.y + (head.localScale.y - 1.2f), head.localPosition.z);
        Destroy(gameObject);
    }
}
