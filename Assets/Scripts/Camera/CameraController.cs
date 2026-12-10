using UnityEngine;

public class CameraController : MonoBehaviour
{

    [Header("Follow Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -6f);
    [SerializeField] private float followSmoothness = 8f;


    [Header("Rotation Settings")]
    [SerializeField] private float mouseSensitivity = 3f;
    private float yaw = 0f;
    private float pitch = 0f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 40f;
    void Update()
    {
        ReadInput();
    }

    private void ReadInput()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * mouseSensitivity;
        pitch -= mouseY * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void LateUpdate()
    {
        HandleFollow();
        HandleRotation();
    }

    void HandleFollow()
    {

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 rotatedOffset = rotation * offset;

        Vector3 targetPosition = rotatedOffset + player.position;

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSmoothness);

    }

    private void HandleRotation()
    {
        Vector3 direction = player.position - transform.position;

        transform.rotation = Quaternion.LookRotation(direction);
    }
}
