using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Damage Audio Settings")]
    [SerializeField] private AudioClip damageClip;

    [SerializeField] private float damageSoundInterval = 0.5f;
    private float damageSoundTimer;
    private AudioSource audioSource;
    private Health health;

    [Header("Pickups Sounds")]
    [SerializeField] private AudioClip healthPickupClip;
    [SerializeField] private AudioClip ammoPickupClip;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        health = GetComponent<Health>();
        audioSource  = GetComponent<AudioSource>();
    }

    // Update is called once per frame

    private void OnEnable()
    {
        health.OnDamageTaken += PlayDamageSound;
    }

    private void OnDisable()
    {
        health.OnDamageTaken -= PlayDamageSound;
    }
    private void Update()
    {
        damageSoundTimer = Mathf.Max(
            0f,
            damageSoundTimer - Time.deltaTime
        );
    }

    private void PlayDamageSound()
    {
        if (damageSoundTimer > 0f) return;

        audioSource.PlayOneShot(damageClip);
        damageSoundTimer = damageSoundInterval;
    }

    public void PlayHealthPickupSound()
    {
        audioSource.PlayOneShot(healthPickupClip);
    }

    public void PlayAmmoPickupSound()
    {
        audioSource.PlayOneShot(ammoPickupClip);
    }
}
