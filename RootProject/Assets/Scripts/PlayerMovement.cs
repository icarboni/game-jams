using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public bool isGrounded;
    private float moveHorizontal;
    private float moveVertical;
    public Rigidbody playerRB;
    // Start is called before the first frame update
    private void Awake()
    {
        playerRB = gameObject.GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        move();
    }
    private void move()
    {
        moveHorizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded == true)
        {
            playerRB.AddForce(Vector2.up * jumpForce * Time.fixedDeltaTime);
        }
        playerRB.velocity += Vector2.right * speed * moveHorizontal * Time.deltaTime;
    }
}
