using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private CharacterController characterController;

    private void OnEnable()
    {
        playerMovement = GetComponent<PlayerMovement>();
        characterController = GetComponent<CharacterController>();
        playerMovement.onMove += Move;
    }

    private void OnDisable()
    {
        playerMovement.onMove -= Move;
    }

    private void Move(Vector3 move)
    {
        characterController.Move(move);
        playerMovement.isGrounded = characterController.isGrounded;
    }
}
