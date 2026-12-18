using UnityEngine;
using Unity.Cinemachine;

public class PlayerRotator : MonoBehaviour
{
    public Vector2 input;

    [SerializeField] private CinemachineCamera cinemachineCamera;

    private void Update()
    {
        transform.forward = new Vector3(cinemachineCamera.transform.forward.x, 0, cinemachineCamera.transform.forward.z);
    }
}
