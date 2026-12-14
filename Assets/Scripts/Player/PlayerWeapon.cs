using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{

    [Header("Aim Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float aimRange = 50f;
    [SerializeField] private LayerMask aimLayer;

    private Vector3 aimPoint;


    [Header("Weapon Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRange = 50f;
    [SerializeField] private LayerMask hitLayer;

    [Header("Weapon Rotation Settings")]
    [SerializeField] private Transform weaponTransform;
    [SerializeField] private float weaponRotationSpeed = 720f;

    [Header("Fire Rate Settings")]
    [SerializeField] private float fireRate = 5f;
    private float fireTimer;


    [Header("Ammo Settings")]
    [SerializeField] private int magazineSize = 10;
    [SerializeField] private int reserveAmmo = 50;
    [SerializeField] private int maxReserveAmmo = 100;
    public int ReserveAmmo => reserveAmmo;
    public int MaxReserveAmmo => maxReserveAmmo;
    private int currentAmmo;
    public int CurrentAmmo => currentAmmo;
    public bool IsReloading => isReloading;


    [Header("Reload Settings")]
    [SerializeField] private float reloadDuration = 2f;
    private float reloadTimer;
    private bool isReloading;


    [Header("Damage Settings")]
    [SerializeField] private float damage = 20f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip fireClip;
    [SerializeField] private AudioClip reloadClip;

    [SerializeField] private AudioSource fireAudioSource;
    [SerializeField] private AudioSource reloadAudioSource;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;


    void Awake()
    {
        currentAmmo = magazineSize;
    }
   
    void LateUpdate()
    {
        HandleAim();
        HandleWeaponRotation();
        HandleReload();
        HandleFire();
    }

    public void AddAmmo(int ammoAmount)
    {
        if (ammoAmount <= 0) return;

        reserveAmmo += ammoAmount;
        reserveAmmo =  Mathf.Clamp(reserveAmmo, 0, maxReserveAmmo);

    }

    private void HandleReload()
    {
        if (isReloading)
        {
            reloadTimer += Time.deltaTime;

            if (reloadTimer >= reloadDuration)
            {
                CompleteReload();
            }
        }
        else
        {
            bool reloadRequested = Input.GetKeyDown(KeyCode.R)
                                   || currentAmmo <= 0;

            if (reloadRequested &&
                currentAmmo < magazineSize &&
                reserveAmmo > 0)
            {
                StartReload();
            }
        }
    }

    private void StartReload()
    {
        isReloading = true;
        reloadTimer = 0f;

        reloadAudioSource.pitch = reloadClip.length / reloadDuration;
        reloadAudioSource.PlayOneShot(reloadClip);

        Debug.Log("Reload başladı.");
    }

    private void CompleteReload()
    {
        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        reloadTimer = 0f;
        isReloading = false;

    }


    private void HandleFire()
    {
        fireTimer = Mathf.Max(0f, fireTimer - Time.deltaTime);

        if (Cursor.lockState == CursorLockMode.Locked && Input.GetMouseButton(0) && !isReloading)
        {
            if(fireTimer <= 0 && currentAmmo > 0)
            {
                currentAmmo --;
                fireAudioSource.pitch = Random.Range(0.95f, 1.05f);
                fireAudioSource.PlayOneShot(fireClip);
                Fire();
                fireTimer = 1f / fireRate;
            }
        }
    }

    private void HandleWeaponRotation()
    {
        Vector3 aimDirection = aimPoint - weaponTransform.position;

        if (aimDirection == Vector3.zero)
        {
            return;
        }

        Quaternion weaponTargetRotation= Quaternion.LookRotation(aimDirection);

        weaponTransform.rotation = Quaternion.RotateTowards(weaponTransform.rotation, weaponTargetRotation, weaponRotationSpeed * Time.deltaTime);
    }

    private void Fire()
    {
        muzzleFlash.Play();
        Vector3 fireStartPoint = firePoint.position;
        Vector3 fireDirection = aimPoint - fireStartPoint;

        fireDirection.Normalize();

        if (Physics.Raycast(fireStartPoint, fireDirection, out RaycastHit hit, fireRange, hitLayer))
        {
            Debug.DrawLine(fireStartPoint, hit.point, Color.red, 3f);

            Health targetHealth = hit.collider.GetComponentInParent<Health>();
            
            if(targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }

        }
        else
        {
            Debug.DrawRay(fireStartPoint, fireDirection * fireRange, Color.red, 3f);
        }
    }

    private void HandleAim()
    {
        Vector3 rayCastStartPoint = cameraTransform.position;
        Vector3 rayCastDirection = cameraTransform.forward;

        if (Physics.Raycast(rayCastStartPoint, rayCastDirection,out RaycastHit hit , aimRange, aimLayer))
        {
            aimPoint = hit.point;
        }
        else
        {
            aimPoint = rayCastStartPoint + rayCastDirection * aimRange;
        }


        Debug.DrawLine(rayCastStartPoint, aimPoint, Color.green);
    }
}
