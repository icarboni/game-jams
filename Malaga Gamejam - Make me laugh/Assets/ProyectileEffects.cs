using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectileEffects : MonoBehaviour
{
    private Dictionary<string, int> effectsMap = new Dictionary<string, int>();
    private AudioSource audioSource;
    public AudioClip[] clips;

    void Start()
    {

    }
    void Update()
    {
        transform.Translate(Vector2.left * 3 * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("pasa");
        //if (collision.transform.CompareTag("Player"))
        //{
        //    Debug.Log("player");
        //    SetEffect(gameObject.name, collision);
        //}
    }

    private void initialiceEffectsMap()
    {
        effectsMap.Add("cat", 1);
        effectsMap.Add("cow", 2);
        effectsMap.Add("mushroom", 3);
        effectsMap.Add("duck", 4);
        effectsMap.Add("coffee", 5);
        effectsMap.Add("shoe", 6);
        effectsMap.Add("icecream", 7);
        effectsMap.Add("mirror", 8);
    }

    public void SetEffect(string effectName, Collision2D collision)
    {
        if (effectsMap.ContainsKey(effectName))
        {
           int n = effectsMap[effectName];
           switch (n)
            {
                case 1:
                    CatEffect(collision);
                    break;
                case 2:
                    CowEffect(collision);
                    break;
                case 3:
                    MushroomEffect();
                    break;
                case 4:
                    DuckEffect();
                    break;
                case 5:
                    CoffeeEffect();
                    break;
                case 6:
                    ShoeEffect();
                    break;
                case 7:
                    IcecreamEffect();
                    break;
                case 8:
                    MirrorEffect();
                    break;
                default:
                    break;     
           }
        }
    }
    
    private void CatEffect(Collision2D collision)
    {
        audioSource = collision.gameObject.GetComponent<AudioSource>();
        audioSource.clip = clips[0];
        audioSource.Play();
        PlayerHealth.Instance.TakeDamage(2);
    }
    private void CowEffect(Collision2D collision)
    {
        Debug.Log("COW");
        audioSource = collision.gameObject.GetComponent<AudioSource>();
        audioSource.clip = clips[0];
        audioSource.Play();
        PlayerHealth.Instance.TakeDamage(2);
    }
    private void CoffeeEffect()
    {
        
    }
    private void MushroomEffect()
    {

    }
  
    private void DuckEffect()
    {
        PlayerHealth.Instance.TakeDamage(4);
    }
    private void ShoeEffect()
    {

    }
    private void IcecreamEffect()
    {
        
    }
    private void MirrorEffect()
    {
        
    } 
}

