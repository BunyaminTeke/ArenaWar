using UnityEngine;

public class FallDamage : MonoBehaviour
{

    [Header("Fall Damage Settings")]
    [SerializeField] private float safeImpactSpeed = 8f;
    [SerializeField] private float damageMultiplier = 8f;
    [SerializeField] private float minGroundNormal = 0.7f;

    private Health health;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (health.IsDead) return;

        float impactSpeed = Mathf.Abs(collision.relativeVelocity.y);

        if (impactSpeed <= safeImpactSpeed) return;


        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > minGroundNormal)
            {
                health.TakeDamage((impactSpeed - safeImpactSpeed) * damageMultiplier);

                break;
            }

        }
    }
}
