using UnityEngine;

public class DamageZone : MonoBehaviour
{

    [Header("Damage Settings")]
    [SerializeField] private float damagePerSecond = 15f;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Health playerHealth = other.GetComponent<Health>();

        if (playerHealth == null) return;
        if (playerHealth.IsDead) return;

        playerHealth.TakeDamage(Time.fixedDeltaTime * damagePerSecond);
    }
}
