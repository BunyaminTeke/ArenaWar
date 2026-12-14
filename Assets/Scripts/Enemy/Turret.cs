using UnityEngine;

public class Turret : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;

    
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float loseRange = 20f;
    [SerializeField] private LayerMask obstacleLayer;


    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float aimTolerance = 5f;


    [Header("Attack Settings")]
    [SerializeField] private float fireInterval = 1f;
    [SerializeField] private float fireRange = 25f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private LayerMask hitLayer;

    private Health health;
    private Health playerHealth;

    private bool isTracking;
    private float distanceToPlayer;
    private float fireTimer;


    [Header("Audio Settings")]
    [SerializeField] private AudioClip fireClip;
    private AudioSource audioSource;

    private void Awake()
    {
        health = GetComponent<Health>();
        playerHealth = player.GetComponent<Health>();
        audioSource = GetComponent<AudioSource>();
    }


    // Update is called once per frame
    void Update()
    {
        if (health.IsDead || playerHealth.IsDead)
            return;


        HandleDetection();
        HandleRotation();
        HandleFire();
    }

    private void HandleFire()
    {
        if (!isTracking)
        {
            fireTimer = 0f;
            return;
        }

        Vector3 directionToPlayer = player.position - firePoint.position;

        if (directionToPlayer == Vector3.zero)
        {
            fireTimer = 0f;
            return;
        }

        float angle = Vector3.Angle(
            firePoint.forward,
            directionToPlayer
        );

        if (angle <= aimTolerance)
        {
            fireTimer += Time.deltaTime;
        }
        else
        {
            fireTimer = 0f;
        }

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            Fire();
        }
    }
    private void Fire()
    {
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(fireClip);

        if (Physics.Raycast(
            firePoint.position,
            firePoint.forward,
            out RaycastHit hit,
            fireRange,
            hitLayer))
        {
            Debug.DrawLine(
                firePoint.position,
                hit.point,
                Color.red,
                1f
            );

            if (hit.collider.CompareTag("Player"))
            {
                playerHealth.TakeDamage(damage);
            }
        }
        else
        {
            Debug.DrawRay(
                firePoint.position,
                firePoint.forward * fireRange,
                Color.yellow,
                1f
            );
        }
    }
    private void HandleRotation()
    {
        if (!isTracking) return;

        Vector3 directionToPlayer = player.position - turretHead.position;

        if (directionToPlayer == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

        turretHead.rotation = Quaternion.RotateTowards(
                turretHead.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );

    }

    private void HandleDetection()
    {
        distanceToPlayer = (player.position - transform.position).magnitude;

        if (isTracking)
        {
            if (distanceToPlayer > loseRange || !CanSeePlayer())
            {
                isTracking = false;
                Debug.Log("Takip Bırakıldı");
            }
        }
        else
        {
            if (distanceToPlayer <= detectionRange && CanSeePlayer())
            {
                isTracking = true;
                Debug.Log("Takip Ediliyor");
            }
        }
    }
    private bool CanSeePlayer()
    {
        Vector3 directionToPlayer = player.position - turretHead.position;
        float distance = directionToPlayer.magnitude;

        return !Physics.Raycast(
            turretHead.position,
            directionToPlayer.normalized,
            distance,
            obstacleLayer
        );
    }
}
