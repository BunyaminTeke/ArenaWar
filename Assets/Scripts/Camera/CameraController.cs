using System.Transactions;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    [Header("Follow Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float followSmoothness = 8f;
    [SerializeField] private float pivotHeight = 0.7f;
    [SerializeField] private PlayerMovements playerMovements;


    [Header("Aim Settings")]
    [SerializeField] private Vector3 normalOffset = new Vector3(1.2f, 0.5f, -4f);
    [SerializeField] private Vector3 aimOffset = new Vector3(0.8f, 0.5f, -2f);
    [SerializeField] private float aimSmoothness = 8f;
    private Vector3 currentOffset;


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
        currentOffset = normalOffset;
    }
    void Update()
    {

        HandleCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            ReadInput();
        }

    }

    private void HandleAim()
    {
        Vector3 targetOffset;

        if (playerMovements.IsAiming)
        {
            targetOffset = aimOffset;
        }
        else
        {
            targetOffset = normalOffset;
        }

        currentOffset = Vector3.Lerp(currentOffset, targetOffset, aimSmoothness * Time.deltaTime);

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
        HandleAim();
        HandleFollow();
        HandleRotation();
    }

    private void HandleFollow()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 rotatedOffset = rotation * currentOffset;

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
