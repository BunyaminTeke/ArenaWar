using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float acceleration = 25f;
    [SerializeField] float deceleration = 30f;
    private Rigidbody rb;
    private Vector3 moveInput;



    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 5f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private bool isGrounded;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        ReadInput();
    }

    void FixedUpdate()
    {
        CheckGround();
        HandleMovement();
        HandleJump();
    }

    private void HandleJump()
    {
        if (jumpRequested && isGrounded && rb.linearVelocity.y <= 0f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        jumpRequested = false;
    }

    private void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(horizontal, 0f, vertical);
        moveInput = Vector3.ClampMagnitude(moveInput, 1f);

        if (Input.GetKeyDown(KeyCode.Space))
            jumpRequested = true;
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

    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }
}
