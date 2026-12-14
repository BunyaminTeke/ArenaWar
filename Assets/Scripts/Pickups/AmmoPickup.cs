using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Ammo Pickup Settings")]
    [SerializeField] private int ammoAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerWeapon playerWeapon = other.GetComponent<PlayerWeapon>();
        Health playerHealth = other.GetComponent<Health>();

        if (playerWeapon == null) return;
        if (playerHealth == null) return;
        if (playerHealth.IsDead) return;

        if (playerWeapon.ReserveAmmo >= playerWeapon.MaxReserveAmmo)
            return;

        if (ammoAmount <= 0) return;

        PlayerAudio playerAudio = other.GetComponent<PlayerAudio>();

        if (playerAudio != null)
        {
            playerAudio.PlayAmmoPickupSound();
        }
        playerWeapon.AddAmmo(ammoAmount);
        other.GetComponent<PlayerAudio>().PlayAmmoPickupSound();
        gameObject.SetActive(false);
    }
}