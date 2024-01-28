using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeSlap : MonoBehaviour
{
    public float damage;
    public Vector3 pos;
    public float velocity;
    private Vector3 mousePosition;
    public float moveSpeed = 0.1f;
    private GeneralGameManager gm;
    public float cooldownTimer;
    public bool cooldownStart = false;

    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindWithTag("GameController").GetComponent<GeneralGameManager>();
        cooldownTimer = 5;

    }

    void Awake()
    {
        pos = transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        //velocity of the sword
        velocity = (transform.position - pos).magnitude / Time.deltaTime;
        pos = transform.position;

        //
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = Vector2.Lerp(transform.position, mousePosition, moveSpeed);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        takeDamage damageable = collision.gameObject.GetComponent<takeDamage>();
        if (damageable != null && !cooldownStart)
        {
            damageable.TakeDamage(2);
            StartCoroutine(damageCooldown());
            gm.UpdateHealthUI();
        }

    }


    IEnumerator damageCooldown()
    {
        cooldownStart = true;
        yield return new WaitForSeconds(cooldownTimer);
        cooldownStart = false;
        yield return null;
    }
}
