using UnityEditor.Overlays;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float acceleration = 25f;
    [SerializeField] float deceleration = 30f;

    private Rigidbody rb;
    private Vector3 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ReadInput();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }
    private void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(horizontal, 0f, vertical);
        moveInput = Vector3.ClampMagnitude(moveInput, 1f);
    }

    private void HandleMovement()
    {

        Vector3 targetVelocity = moveInput * moveSpeed;

        Vector3 horizontalVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

        float changeRate;

        if (moveInput.sqrMagnitude > 0)
            changeRate = acceleration;
        else
            changeRate = deceleration;

        Vector3 newVelocity = Vector3.MoveTowards(
                horizontalVelocity, 
                targetVelocity, 
                Time.fixedDeltaTime * changeRate
            );

        rb.linearVelocity = new Vector3(
                newVelocity.x, 
                rb.linearVelocity.y,
                newVelocity.z
            );
    }
}
