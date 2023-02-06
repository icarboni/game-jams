using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    RaycastHit hit;
    public Transform playerTransform;
    public float acceleration;
    public float airAcceleration;
    public float maxSpeed;
    public float maxSpeedOnAir;
    public float jumpForce;
    public bool isGrounded;
    public bool onAir;
    public LayerMask jumpLayer;
    private float moveHorizontal;
    public float raycastlenght;
    public float timeToStop = 0.5f;
    public float clock = 0;
    public float clockAir = 0;
    public float maxFallSpeed = 7;
    public Rigidbody playerRB;
    public Animator anim;

    private const float moveAirTime = 1.5f;
    // Start is called before the first frame update
    private void Awake()
    {
        playerRB = gameObject.GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ground"))
            isGrounded = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
            isGrounded = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
            isGrounded = false;
    }


    // Update is called once per frame
    void Update()
    {
        move();
        OnAir();
        Anims();
    }
    private void FixedUpdate()
    {
        Debug.DrawRay(transform.localPosition, Vector3.down * raycastlenght, Color.blue);
        jump();
    }
    private void move()
    {
        
        moveHorizontal = Input.GetAxisRaw("Horizontal");
        if(onAir == false) 
        { 
            playerRB.velocity += Vector3.right * acceleration * moveHorizontal * Time.deltaTime;
            playerRB.velocity = new Vector3(Mathf.Clamp(playerRB.velocity.x, -maxSpeed, maxSpeed), playerRB.velocity.y, playerRB.velocity.z);
        }
        else if (onAir == true)
        {
            playerRB.velocity += Vector3.right * airAcceleration * moveHorizontal * Time.deltaTime;
            playerRB.velocity = new Vector3(playerRB.velocity.x, Mathf.Clamp(playerRB.velocity.y, -maxFallSpeed, maxFallSpeed), playerRB.velocity.z);
            if (clockAir >= moveAirTime)
            playerRB.velocity = new Vector3(Mathf.Clamp(playerRB.velocity.x, -maxSpeedOnAir, maxSpeedOnAir), playerRB.velocity.y, playerRB.velocity.z);
        }

        playerRB.velocity = new Vector3(Mathf.Clamp(playerRB.velocity.x,-maxSpeed ,maxSpeed), playerRB.velocity.y, playerRB.velocity.z);
        if (moveHorizontal == 0)
        {
            clock += Time.deltaTime * timeToStop;
            clock = Mathf.Clamp01(clock);
            playerRB.velocity = new Vector3(Mathf.Lerp(playerRB.velocity.x, 0, clock), playerRB.velocity.y, playerRB.velocity.z);
        }
        else
            clock = 0;
        if (moveHorizontal > 0)
            playerRB.rotation = Quaternion.Euler(0,0,0);
        if (moveHorizontal < 0)
            playerRB.rotation = Quaternion.Euler(0, 180, 0);
    }
    private void jump()
    {
        Debug.DrawRay(transform.position, Vector3.down * raycastlenght);

        if (isGrounded == true && Input.GetAxisRaw("Jump") == 1)
        {
            playerRB.velocity = new Vector3(playerRB.velocity.x, 0, playerRB.velocity.z);
            playerRB.AddForce(Vector3.up * jumpForce * Time.fixedDeltaTime, ForceMode.Impulse);
            isGrounded = false;
        }
    }
    private void OnAir() 
    {
        if (Physics.Raycast(transform.localPosition, Vector3.down, raycastlenght, jumpLayer))
        {
            onAir = false;
            clockAir = 0;
        }
        else
        { 
            onAir = true;
            clockAir += Time.deltaTime;
        }
    }
    private void Anims()
    {
        anim.SetFloat("Speed", playerRB.velocity.magnitude);
        anim.SetBool("TouchFloor", onAir);
        anim.SetBool("Grounded", isGrounded);
    }
}   
