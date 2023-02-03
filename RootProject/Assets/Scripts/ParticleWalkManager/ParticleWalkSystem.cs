using UnityEngine;

public class ParticleWalkSystem : MonoBehaviour
{
    #region VARIABLES --------------------------------------------
    public FootstepSwapper footstepSwapperScript;
    public PlayerMechanics playerMechanicReference;
    public ParticlesGroup[] particlesGroup;
    #endregion
    #region EVENTS --------------------------------------------
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //EmitParticle();
    }
    #endregion
    #region METHODS --------------------------------------------
    public void EmitParticle()
    {
        if (playerMechanicReference.isRunning == false)
        {
            foreach (ParticlesGroup particleName in particlesGroup)
            {
                if (particleName.layerParticle == footstepSwapperScript.currentLayer)
                {
                    particleName.particles.startLifetime = 0.5f;
                    particleName.particles.Emit(2);

                }
            }
        }else if(playerMechanicReference.isRunning == true)
        {
            foreach (ParticlesGroup particleName in particlesGroup)
            {
                if (particleName.layerParticle == footstepSwapperScript.currentLayer)
                {
                    particleName.particles.startLifetime = 0.8f;
                    particleName.particles.Emit(2);

                }
            }
        }
    }
    #endregion
}
