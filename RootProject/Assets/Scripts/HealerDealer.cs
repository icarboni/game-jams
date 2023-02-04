using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealerDealer : MonoBehaviour
{
    #region VARIABLES ###############
    [Header("BaseConfig")]
    // Daño a aplicar
    public float heal;
    public PlayerHealth pHeal;
    //public AudioClip damageSound;
    [Header("Damage Behaviour")]
    // Marca si queremos que el personaje muera instantaneamente.
    public bool instaKill = false;
    // Marca que se haga daño cuando entra en el trigger
    public bool onEnterHeal = true;
    // Si true causara daño cada "X" segundos
    public bool continuousHeal = false;
    // Define cada cuanto tiempo se aplica daño sobre el personaje
    public float healDelay;

    private float damageChrono;
    #endregion

    #region METHODS ###############
    private void OnTriggerEnter(Collider other)
    {
        // Asignar el chrono al delay para que inicie
        damageChrono = healDelay;
        // Comprobar si el objeto que ha entrado en el trigger tiene el tag "Player" y aplicar daño
        if (other.CompareTag("Player") && onEnterHeal)
        {
            pHeal.GetHeal(heal);

            //SoundManager.instance.PlayEffectSounds(damageSound);
        }
    }


    private void OnTriggerStay(Collider other)
    {
        // Si el daño es continuo lo aplicaremos mientras el jugador se encuentre dentro del collider
        if (other.CompareTag("Player") && continuousHeal)
        {
            //
            if (damageChrono >= 0)
            {
                damageChrono -= Time.deltaTime;
            }
            else
            {
                pHeal.GetHeal(heal);
                //Reiniciamos el cronometro
                damageChrono = healDelay;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            damageChrono = healDelay;
        }
    }

    #endregion
}
