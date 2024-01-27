using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wand : MonoBehaviour
{
    private GameObject player;
    private CharacterController characterController;
    private PlayerMovementStates movementStates;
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

    public void OnFire()
    {
        Debug.Log("Fire!");
    }
}
