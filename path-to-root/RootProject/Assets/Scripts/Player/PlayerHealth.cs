using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour{
    
    #region VARIABLES
    [Header("Health config")]
    public float maxHealth; // Salud Maxima del personaje
    public float currentHealth; // Salud actual del personaje

    [Header("Interface")]
    public float updateTime; // Define cuanto tiempo tiene la barra de vida para actualizarse
    public Image mainHealthBar;
    public Image secondHealthBar;
    public AnimationCurve curve; // Curva que se aplica al lerpeo

    private bool deadPlayer = false;
    public Action OnDeath;
    public GameObject Panels;
    private Animator fadeIn;

    #endregion

    #region EVENTS
    void Start() {
        // Asegurarnos que tiene el tag correcto
        gameObject.tag = "Player";
        // Se establece la salud al inicio del juego
        currentHealth = maxHealth;

        fadeIn = Panels.GetComponent<Animator>();
    }

    #endregion

    #region METHODS
    /// <summary>
    /// Testeo del daño, borrar.
    /// </summary>
    [ContextMenu("TestDamage")]
    public void TestGetDamage() {
        //aplicamos daño sobre la vida actual
        currentHealth -= 25f;
        // Actualizamos el fillamount de la barra de vida frontal
        mainHealthBar.fillAmount = currentHealth / maxHealth;

        StartCoroutine(UpdateHealthUI());
        //StartCoroutine(UpdateHealthUI2());

        if (currentHealth <= 0) {
            Death();
        }
    }

    /// <summary>
    ///  Aplico daño sobre el personaje
    /// </summary>
    /// <param name="damage">Cantidad de daño a aplicar</param>
    public bool TakeDamage(float _damage) {
        if (!deadPlayer) {
            //aplicamos daño sobre la vida actual
            currentHealth -= _damage;
            // Actualizamos el fillamount de la barra de vida frontal
            mainHealthBar.fillAmount = currentHealth / maxHealth;
            StartCoroutine(UpdateHealthUI());

            if (currentHealth <= 0) {
                Death();
                return true;
            }
            return false;
        }
        return false;
    }

    public bool InstaKill() {
        if (!deadPlayer) {
            //aplicamos daño sobre la vida actual
            currentHealth = 0;
            // Actualizamos el fillamount de la barra de vida frontal
            mainHealthBar.fillAmount = 0;
            StartCoroutine(UpdateHealthUI());

            Death();
            return true;
        }
        return false;
    }

    public void GetHeal(float _heal) {
        //aplicamos daño sobre la vida actual
        currentHealth += _heal;
        if (currentHealth > maxHealth) {
            currentHealth = maxHealth;
        }
        // Actualizamos el fillamount de la barra de vida frontal
        secondHealthBar.fillAmount = currentHealth / maxHealth;

        StartCoroutine(UpdateHealthUI2());
    }

    void Death() {
        deadPlayer = true;
        //OnDeath?.Invoke();
        fadeIn.SetTrigger("FadeIn");
        StopPlayer();

    }

    // Stops the controls so the player can't keep walking or jumping behind the death screen.
    void StopPlayer() {
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement == null)
            return;

        movement.enabled = false;
        movement.playerRB.velocity = new Vector3(0, movement.playerRB.velocity.y, 0);
        movement.anim.SetFloat("Speed", 0);
    }

    IEnumerator UpdateHealthUI() {
        // Cronometro
        float time = 0;
        // Almacenamos el valor inicial que tiene el fillamount de la barra secundaria
        float startFill = secondHealthBar.fillAmount;
        // Cuando el cronometro llegue a 1, querra decir que se ha acabado el tiempo de actualizacion y la barra deberia haber completado su actualizacion
        while (time < 1) {
            // Incrementamos el cronometro
            time += Time.deltaTime / updateTime;
            //
            secondHealthBar.fillAmount = Mathf.Lerp(startFill, currentHealth / maxHealth, curve.Evaluate(time));
            //Camera.main.GetComponent<PostProcessVolume>().
            yield return null;
        }
    }

    IEnumerator UpdateHealthUI2() {
        // Cronometro
        float time = 0;
        // Almacenamos el valor inicial que tiene el fillamount de la barra secundaria
        float startFill = mainHealthBar.fillAmount;
        // Cuando el cronometro llegue a 1, querra decir que se ha acabado el tiempo de actualizacion y la barra deberia haber completado su actualizacion
        while (time < 1) {
            // Incrementamos el cronometro
            time += Time.deltaTime / updateTime;
            //
            mainHealthBar.fillAmount = Mathf.Lerp(startFill, currentHealth / maxHealth, curve.Evaluate(time));

            yield return null;
        }
    }

    /// <summary>
    /// Realiza el truco de curar al maximo.
    /// </summary>

    #endregion
}
