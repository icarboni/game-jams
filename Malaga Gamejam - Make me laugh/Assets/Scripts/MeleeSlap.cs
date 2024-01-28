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
    private PlayerHealth enemyplayerhealth;

    public WeapongIgnoreCollision WeapongIgnoreCollision;

    void Start()
    {
        gm = GameObject.FindWithTag("GameController").GetComponent<GeneralGameManager>();

    }

    private void Awake()
    {
        player = transform.root.gameObject;
        characterController = player.GetComponent<CharacterController>();
        movementStates = PlayerMovementStates.Idle;
        var col = transform.root.GetComponentsInChildren<Collider2D>();
        WeapongIgnoreCollision.IgnoreCol(col);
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
                    var col = transform.root.GetComponentsInChildren<Collider2D>();
                    WeapongIgnoreCollision.IgnoreCol(col);
                    break;
                case PlayerMovementStates.WalkLeft:
                    Transform newPosLeft = characterController.weaponArmLeft.transform.GetChild(0);
                    transform.parent = newPosLeft;
                    transform.position = newPosLeft.position;
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                    transform.localScale = new Vector3(1, 1, 1);
                    var cols = transform.root.GetComponentsInChildren<Collider2D>();
                    WeapongIgnoreCollision.IgnoreCol(cols);

                    break;
                default:
                    break;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Gehit");
        //if (collision.transform.root == transform.root) return;
        enemyplayerhealth = collision.transform.root.gameObject.GetComponent<PlayerHealth>();
        if (enemyplayerhealth != null && !cooldownStart)
        {
            Debug.Log("OUUUUUUCH");
            enemyplayerhealth.TakeDamage(2);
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
