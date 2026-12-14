using UnityEngine;

public class EnemyAI : MonoBehaviour
{

    [Header("Target Settings")]
    [SerializeField] private Transform player;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float loseRange = 18f;
    [SerializeField] private LayerMask obstacleLayer;


    [Header("Movements Settings")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 360f;

    private Rigidbody rb;
    private Health health;

    private float distanceToPlayer;
    private bool isChasing = false;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackInterval = 1f;

    private float attackTimer;
    private bool isAttacking;

    private Health playerHealth;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip attackClip;
    private AudioSource audioSource;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();

        playerHealth = player.GetComponent<Health>();
        audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        if (health.IsDead)
            return;

        if (playerHealth.IsDead)
        {
            isChasing = false;
            isAttacking = false;
            attackTimer = 0f;

            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );

            rb.angularVelocity = Vector3.zero;

            return;
        }

        HandleDetection();
        HandleMovement();
        HandleRotation();
        HandleAttack();
    }

    private void HandleAttack()
    {

        if (!isAttacking)
        {
            attackTimer = 0f;
            return;
        }
        else
        {
            attackTimer += Time.fixedDeltaTime;

            if(attackTimer >= attackInterval)
            {
                playerHealth.TakeDamage(attackDamage);
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(attackClip);
                attackTimer = 0f;
            }

        }
    }

    private bool CanSeePlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;

        float distanceToPlayer = directionToPlayer.magnitude;

        return !Physics.Raycast(transform.position, directionToPlayer, distanceToPlayer, obstacleLayer);
    }

    private void HandleDetection()
    {
        distanceToPlayer = (player.position - transform.position).magnitude;

        if (isAttacking)
        {
            if (distanceToPlayer > loseRange || !CanSeePlayer())
            {
                isAttacking = false;
                isChasing = false;

                Debug.Log("Idle");
            }
            else if (distanceToPlayer > attackRange)
            {
                isAttacking = false;
                isChasing = true;

                Debug.Log("Chase");
            }
        }
        else if (isChasing)
        {
            if (distanceToPlayer > loseRange || !CanSeePlayer())
            {
                isChasing = false;

                Debug.Log("Idle");
            }
            else if (distanceToPlayer <= attackRange)
            {
                isChasing = false;
                isAttacking = true;

                Debug.Log("Attack");
            }
        }
        else
        {
            if (distanceToPlayer <= detectionRange && CanSeePlayer())
            {
                isChasing = true;

                Debug.Log("Chase");
            }
        }
    }

    private void HandleMovement()
    {
        if (isChasing && !isAttacking)
        {
            Vector3 directionToPlayer = player.position - transform.position;

            directionToPlayer.y = 0f;
            directionToPlayer.Normalize();

            Vector3 targetVelocity = directionToPlayer * moveSpeed;

            rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );
        }
    }

    private void HandleRotation()
    {
        if (!isChasing && !isAttacking)
        {
            rb.angularVelocity = Vector3.zero;
            return;
        }

        Vector3 directionToPlayer = player.position - transform.position;

        directionToPlayer.y = 0f;

        if (directionToPlayer == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }
}
