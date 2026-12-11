using UnityEngine;

public class CameraController : MonoBehaviour
{

    [Header("Follow Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(1.2f, 0.5f, -4f);
    [SerializeField] private float followSmoothness = 8f;
    [SerializeField] private float pivotHeight = 0.7f;


    [Header("Rotation Settings")]
    [SerializeField] private float mouseSensitivity = 3f;
    private float yaw = 0f;
    private float pitch = 0f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 40f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {

        HandleCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            ReadInput();
        }

    }

    private void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) &&
                 Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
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

    private void HandleFollow()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 rotatedOffset = rotation * offset;

        Vector3 pivotPosition = player.position + Vector3.up * pivotHeight;

        Vector3 targetPosition = pivotPosition + rotatedOffset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * followSmoothness
        );
    }

    private void HandleRotation()
    {
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
