using System.Collections;
using UnityEngine;

public class MeleeSlap : MonoBehaviour
{
    public float damage;
    public float moveSpeed = 10f;
    private GeneralGameManager gm;
    public float cooldownTimer = 0.8f;
    private bool cooldownStart = false;

    void Start()
    {
        gm = GameObject.FindWithTag("GameController").GetComponent<GeneralGameManager>();
    }

    void Update()
    {
        // Set the sword position directly based on the mouse position
        //Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //transform.position = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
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
