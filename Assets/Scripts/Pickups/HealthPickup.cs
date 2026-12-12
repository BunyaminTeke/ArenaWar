using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Heal Settings")]
    [SerializeField] private float healAmount = 25f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Health playerHealth = other.GetComponent<Health>();

        if (playerHealth == null)
            return;

        if (playerHealth.IsDead)
            return;

        if (playerHealth.CurrentHealth >= playerHealth.MaxHealth)
            return;

        playerHealth.Heal(healAmount);

        gameObject.SetActive(false);
    }
}