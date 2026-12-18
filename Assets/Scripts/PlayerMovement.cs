using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public event Action<Vector3> onMove;
    public bool isGrounded;
    public Vector2 input;

    [SerializeField] private GunStats gunStats;

    private float gravityStrength = 9.81f;
    private float speed = 5f;
    private Vector3 move;
    private void Update()
    {
        Vector3 inputMovement = transform.forward * input.y * speed * Time.deltaTime * gunStats.movementSpeed;
        inputMovement += transform.right * input.x * speed * Time.deltaTime * gunStats.movementSpeed;
        move = new Vector3(inputMovement.x, move.z, inputMovement.z);

        if (!isGrounded)
        {
            move.y += -gravityStrength * Time.deltaTime;
        }
        else
        {
            move.y = 0;
        }

        onMove?.Invoke(move);
    }
}
