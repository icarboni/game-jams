using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Wand : MonoBehaviour
{
    public List<GameObject> magicProjectiles = new List<GameObject>();
    public Transform BulletInstanationLocation;
    private GameObject player;
    private CharacterController characterController;
    private PlayerMovementStates movementStates;

    private bool canFire = true;

    private void Awake()
    {
        player = transform.root.gameObject;
        characterController = player.GetComponent<CharacterController>();
        movementStates = PlayerMovementStates.Idle;
    }

    private void Update()
    {
        if(characterController.movementStates != movementStates)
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

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.ReadValue<float>() > 0.5F && canFire)
        {
            StartCoroutine(FireCoroutine());
        }
    }

    private IEnumerator FireCoroutine()
    {
        canFire = false; 

        Debug.Log("Fire!");

        AudioClip randomSound = AudioManager.Instance.GetAudioFromObjectArray(Sounds.projectileSounds, "ProjectileStart");

        AudioManager.Instance.PlaySoundRandomPitch(randomSound, .6f, 0.7f, 1.2f, "PropSounds", Vector3.zero);

        GameObject rndProjectile = magicProjectiles[Random.Range(0, magicProjectiles.Count)];
        GameObject go = Instantiate(rndProjectile, BulletInstanationLocation.position,Quaternion.identity);
        go.GetComponent<Projectile>().Shoot(-transform.up, BulletInstanationLocation.position);

        yield return new WaitForSeconds(0.5f); 

        canFire = true; 
    }
}

