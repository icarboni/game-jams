using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleWalk : MonoBehaviour
{
    public ParticleSystem walkParticle; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayParticle() 
    {
        walkParticle.Play();
    }
}
