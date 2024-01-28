using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mushroom : Projectile
{
    public override void OnCollisionHit(Collision2D collision)
    {
        base.OnCollisionHit(collision);
        Transform head = collision.transform.root.transform.Find("Player Model/Torso/Head");
        head.GetComponent<CharacterController>().torso.transform.localScale = new Vector3(head.localScale.x, head.localScale.y, head.localScale.z);
    }
}
