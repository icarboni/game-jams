using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cow : Projectile
{
    private Sprite cow;
    public float cowDuration;
    private void Awake()
    {
        cow = GetComponent<SpriteRenderer>().sprite;
    }
    public override void OnCollisionHit(Collision2D collision)
    {
        base.OnCollisionHit(collision);
        AudioClip randomSound = AudioManager.Instance.GetAudioFromObjectArray(Sounds.Propsounds,"moo");

        AudioManager.Instance.PlaySoundRandomPitch(randomSound, 1, 0.7f, 1.2f, "PropSounds", Vector3.zero);

        Transform playerModel = collision.transform.root.transform.Find("Player Model/Torso");
        Transform spriteRenderer = collision.transform.root.transform.Find("Player Model/Torso/SpriteHolder");
        StartCoroutine(ChangeAppearance(spriteRenderer, playerModel.gameObject));
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
    }
    public IEnumerator ChangeAppearance(Transform spriteRenderer, GameObject PlayerModel)
    {
        PlayerModel.GetComponent<SpriteRenderer>().enabled = false;
        foreach (Transform child in PlayerModel.transform)
        {
            if (spriteRenderer.transform == child) continue;

            if (child.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer1))
            {
                spriteRenderer1.enabled = false;
            }
        }
        spriteRenderer.GetComponent<SpriteRenderer>().sprite = cow;
        spriteRenderer.GetComponent<CircleCollider2D>().enabled = true;
        yield return new WaitForSeconds(cowDuration);

        spriteRenderer.GetComponent<SpriteRenderer>().sprite = null;
        spriteRenderer.GetComponent<CircleCollider2D>().enabled = false;

        PlayerModel.GetComponent<SpriteRenderer>().enabled = true;
        foreach (Transform child in PlayerModel.transform)
        {
            if (spriteRenderer.transform == child) continue;

            if (child.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer1))
            {
                spriteRenderer1.enabled = true;
            }
        }
        Destroy(gameObject);
    }
    
}
