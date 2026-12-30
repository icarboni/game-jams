using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    public Animator anim;
    public GameObject torso;
    public float speed;
    public float jumpForce;
    public PlayerMovementStates movementStates;
    private Rigidbody2D torsoRB;
    public float isGroundedDistance = 1f;

    public LimbBalance weaponArmRight;
    public LimbBalance weaponArmLeft;

    private LimbBalance currentWeaponArm;

    private Vector2 playerMovementInput;
    private Vector2 armMovementInput;

    private float inputThreshold = 0.1f;
    private PlayerInput playerInput;
    private Vector2 mousePos;

    [Header("Flip x on direction")]
    public List<SpriteRenderer> spriteRenderers = new List<SpriteRenderer>();
    private void Awake()
    {
        torsoRB = torso.GetComponent<Rigidbody2D>();
        currentWeaponArm = weaponArmRight;
        playerInput = GetComponent<PlayerInput>();


        SpawnPoints spawnPoints = GameObject.Find("SpawnPoints").GetComponent<SpawnPoints>();
        transform.position = spawnPoints.GetRandomTransform().position;
    }

    private void Update()
    {
        _PlayerInput();

        SetStates();

        if(playerInput.defaultControlScheme == "Keyboard")
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            float angle = Mathf.Atan2(currentWeaponArm.transform.position.y  - mousePos.y, mousePos.x - currentWeaponArm.transform.position.x) * Mathf.Rad2Deg;
            currentWeaponArm.targetRotation = (-angle + 90);

        }
        else
            if (playerInput.defaultControlScheme == "Controller")
        {

                float angle = Mathf.Atan2(armMovementInput.y, armMovementInput.x) * Mathf.Rad2Deg;
            if (angle < inputThreshold && angle > -inputThreshold)
            {
                if(currentWeaponArm == weaponArmRight)
                currentWeaponArm.targetRotation = 15;
                else
                currentWeaponArm.targetRotation = -15;
            }
            else
                currentWeaponArm.targetRotation = (angle + 90);
        }

    }

    private void _PlayerInput()
    {
        if (playerMovementInput.x < inputThreshold && playerMovementInput.x > -inputThreshold) movementStates = PlayerMovementStates.Idle;
        else
        if (playerMovementInput.x > inputThreshold) movementStates = PlayerMovementStates.WalkRight;
        else
        if (playerMovementInput.x < -inputThreshold) movementStates = PlayerMovementStates.WalkLeft;
    }

    private void SetStates()
    {
        switch (movementStates)
        {
            case PlayerMovementStates.Idle:
                anim.Play("Idle");
                break;
            case PlayerMovementStates.WalkRight:
                anim.Play("WalkRight");

                //torsoRB.AddForce(Vector2.right * speed * Time.deltaTime);
                Move(torsoRB, Vector2.right, speed, speed);
                currentWeaponArm = weaponArmRight;
                weaponArmLeft.targetRotation = -15;

                foreach (var spriteRenderer in spriteRenderers)
                {
                    spriteRenderer.flipX = false;
                }
                break;
            case PlayerMovementStates.WalkLeft:
                anim.Play("WalkLeft");
               // torsoRB.AddForce(Vector2.left * speed * Time.deltaTime);
                Move(torsoRB, Vector2.left, speed, speed);
                currentWeaponArm = weaponArmLeft;
                weaponArmRight.targetRotation = 15;
                foreach (var spriteRenderer in spriteRenderers)
                {
                    spriteRenderer.flipX = true;
                }
                break;

            default:
                break;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovementInput = context.ReadValue<Vector2>();
    }
    public void OnArm(InputAction.CallbackContext context)
    {
        armMovementInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        bool grounded = (Physics2D.Raycast((new Vector2(torso.transform.position.x, torso.transform.position.y + isGroundedDistance)), Vector3.down, 2f, 1 << LayerMask.NameToLayer("Ground")));
        Debug.DrawRay((new Vector3(torso.transform.position.x, torso.transform.position.y + isGroundedDistance, torso.transform.position.z)), Vector3.down, Color.green, 1);
        if (grounded)
        torsoRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public void Move(Rigidbody2D pelvis, Vector2 moveDirection, float targetSpeed, float maxVelocity)
    {
        moveDirection.Normalize();
        // Gradually apply force using Mathf.Lerp
        float lerpT = 0.1f; // Adjust this value for the desired responsiveness
        Vector3 targetVelocity = moveDirection * targetSpeed;
        pelvis.velocity = Vector3.Lerp(pelvis.velocity, targetVelocity, lerpT);

        // Limit the velocity to the maximum
        if (pelvis.velocity.magnitude > maxVelocity)
            pelvis.velocity = pelvis.velocity.normalized * maxVelocity;
    }
}

public enum PlayerMovementStates
{
    Idle,
    WalkRight,
    WalkLeft
}
