using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cow : Projectile
{
    public Sprite cow;
    public override void OnCollisionHit(Collision2D collision)
    {
        base.OnCollisionHit(collision);
        Transform playerModel = collision.transform.root.transform.Find("Player Model");
        playerModel.gameObject.SetActive(false);
        Transform spriteRenderer = collision.transform.root.transform.Find("Player Model");
    }
}
