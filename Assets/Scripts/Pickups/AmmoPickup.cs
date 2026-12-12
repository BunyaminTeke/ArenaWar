using UnityEngine;

public class AmmoPickup : MonoBehaviour
{

    [Header("Ammo Pickup Settings")]
    [SerializeField] private int ammoAmount = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.GetComponent<PlayerWeapon>() == null) return;

        if (other.GetComponent<Health>().IsDead) return;

        if (other.GetComponent<PlayerWeapon>().ReserveAmmo == other.GetComponent<PlayerWeapon>().MaxReserveAmmo) return;


        other.GetComponent<PlayerWeapon>().AddAmmo(ammoAmount);
        this.gameObject.SetActive(false);

    }
}
