using UnityEngine;

public class TopDownCameraController : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float pitch = 45f;

    private float yaw;

    public void RotateCamera(Vector2 input)
    {
        yaw += input.x * sensitivity;

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}