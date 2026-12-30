
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coffee : Projectile
{
    public float speedDuration = 6;
    public override void OnCollisionHit(Collision2D collision)
    {
        base.OnCollisionHit(collision);
        CharacterController characterController = collision.transform.root.GetComponent<CharacterController>();
        characterController.speed *= 2;
        StartCoroutine(changeSpeedBack(characterController));
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
    }
    public IEnumerator changeSpeedBack(CharacterController characterController)
    {
        yield return new WaitForSeconds(speedDuration);
        characterController.speed = 5;
        Destroy(gameObject);
    }
}
