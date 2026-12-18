using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Gun))]
public class PlayerInput : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private GunCooldown gunCooldown;

    private bool isShooting;
    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        gunCooldown = GetComponent<GunCooldown>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        playerMovement.input = context.ReadValue<Vector2>();
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isShooting = true;
        }
        if (context.canceled)
        {
            isShooting = false;
        } 
    }

    private void Update()
    {
        if (isShooting)
        {
            gunCooldown.AttemptShoot();
        }
    }

    public void OnExit(InputAction.CallbackContext context)
    {
        SceneManager.LoadScene("SampleScene");
    }
}
