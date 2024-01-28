using System.Collections;
using UnityEngine;

public class MeleeSlap : MonoBehaviour
{
    public float damage;
    public float moveSpeed = 10f;
    private GeneralGameManager gm;
    public float cooldownTimer = 0.8f;
    private bool cooldownStart = false;
    private CharacterController characterController;
    private PlayerMovementStates movementStates;
    private GameObject player;


    void Start()
    {
        gm = GameObject.FindWithTag("GameController").GetComponent<GeneralGameManager>();
    }

    private void Awake()
    {
        player = transform.root.gameObject;
        characterController = player.GetComponent<CharacterController>();
        movementStates = PlayerMovementStates.Idle;
    }

    void Update()
    {
        if (characterController.movementStates != movementStates)
        {
            movementStates = characterController.movementStates;
            switch (characterController.movementStates)
            {
                case PlayerMovementStates.Idle:
                    break;
                case PlayerMovementStates.WalkRight:
                    Transform newPosRight = characterController.weaponArmRight.transform.GetChild(0);
                    transform.parent = newPosRight;
                    transform.position = newPosRight.position;
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                    transform.localScale = new Vector3(1, 1, 1);
                    break;
                case PlayerMovementStates.WalkLeft:
                    Transform newPosLeft = characterController.weaponArmLeft.transform.GetChild(0);
                    transform.parent = newPosLeft;
                    transform.position = newPosLeft.position;
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                    transform.localScale = new Vector3(1, 1, 1);

                    break;
                default:
                    break;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("OUUUUUUCH");
        takeDamage damageable = collision.gameObject.GetComponent<takeDamage>();
        if (damageable != null && !cooldownStart)
        {
            damageable.TakeDamage(2);
            StartCoroutine(DamageCooldown());
            gm.UpdateHealthUI();
        }
    }

    IEnumerator DamageCooldown()
    {
        cooldownStart = true;
        yield return new WaitForSeconds(cooldownTimer);
        cooldownStart = false;
    }
}
