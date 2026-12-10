using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float acceleration = 25f;
    [SerializeField] float deceleration = 30f;
    [SerializeField] private float rotationSpeed = 720f;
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


    [Header("Sprint Settings")]
    [SerializeField] private float sprintSpeed = 8;

    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 25f;
    [SerializeField] private float staminaRecovery = 15f;
    [SerializeField] private float minSprintStamina = 20f;
    private float stamina;
    private float currentSpeed;

    private bool sprintRequested;
    private bool isSprinting;

    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        stamina = maxStamina;
        currentSpeed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        ReadInput();
        Debug.DrawRay(transform.position, transform.forward * 3f, Color.blue);
    }

    void FixedUpdate()
    {
        CheckGround();
        HandleSprint();
        HandleStamina();
        HandleMovement();
        HandleRotation();
        HandleJump();
    }

    private void HandleJump()
    {
        if (jumpRequested && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        jumpRequested = false;
    }

    private void HandleRotation()
    {
        if (moveInput == Vector3.zero)
        {
            rb.angularVelocity = Vector3.zero;
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(moveInput);

        Quaternion rotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(rotation);

    }

    private void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        moveInput = CalculateMoveDirection(horizontal, vertical);

        if (Input.GetKeyDown(KeyCode.Space))
            jumpRequested = true;

        sprintRequested = Input.GetKey(KeyCode.LeftShift);
    }

    private Vector3 CalculateMoveDirection(float horizontal, float vertical)
    {
        Vector3 cameraRight = cameraTransform.right;
        Vector3 cameraForward = cameraTransform.forward;

        cameraRight.y = 0f;
        cameraForward.y = 0f;

        cameraRight.Normalize();
        cameraForward.Normalize();

        Vector3 direction = cameraRight * horizontal
                          + cameraForward * vertical;

        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void HandleSprint()
    {

        if (isSprinting)
        {
            if (stamina <= 0f || !sprintRequested || moveInput.sqrMagnitude <= 0 || !isGrounded)
            {
                isSprinting = false;
            }
        }
        else
        {
            if (sprintRequested && stamina >= minSprintStamina && isGrounded && moveInput.sqrMagnitude >= 0)
            {
                isSprinting = true;
            }
        }

        if (isSprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = moveSpeed;
    }

    private void HandleStamina()
    {

        if (isSprinting)
        {
            stamina -= staminaDrainRate * Time.fixedDeltaTime;
            if (stamina <= 0f)
            {
                isSprinting = false;
                currentSpeed = moveSpeed;
            }
        }
        else
        {
            stamina += staminaRecovery * Time.fixedDeltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
    }

    private void HandleMovement()
    {

        Vector3 targetVelocity = moveInput * currentSpeed;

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
