using System.Collections.Generic;
using UnityEngine;

public class EnemyHandHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float knockbackForce = 5f;

    private Collider hitCollider;
    private HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

    void Awake()
    {
        hitCollider = GetComponent<Collider>();
        DisableHitbox();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !alreadyHit.Contains(other.gameObject))
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                // Calculate knockback direction (away from enemy)
                Vector3 knockbackDirection = (other.transform.position - transform.parent.position).normalized;

                // Apply damage with knockback
                playerHealth.TakeDamage(damage, knockbackDirection);

                alreadyHit.Add(other.gameObject);
            }
        }
    }

    public void EnableHitbox()
    {
        hitCollider.enabled = true;
        alreadyHit.Clear();
    }

    public void DisableHitbox()
    {
        hitCollider.enabled = false;
        alreadyHit.Clear();
    }
}