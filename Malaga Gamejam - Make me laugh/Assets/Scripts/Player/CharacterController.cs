using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public Animator anim;
    public GameObject torso;
    public float speed;
    public float jumpForce;
    private Rigidbody2D torsoRB;

    private void Start()
    {
        torsoRB = torso.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float hor = Input.GetAxis("Horizontal");

        if(hor == 0)
        {
            anim.Play("Idle");
        }else
        if(hor > 0)
        {
            anim.Play("WalkRight");
            torsoRB.AddForce(Vector2.right * speed * Time.deltaTime);
        }else
        if (hor < 0)
        {
            anim.Play("WalkLeft");
            torsoRB.AddForce(Vector2.left * speed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            torsoRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}
