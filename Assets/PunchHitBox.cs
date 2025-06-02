using System.Collections.Generic;
using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private PlayerCombat playerCombat;

    private Collider hitCollider;
    private HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

    void Awake()
    {
        hitCollider = GetComponent<Collider>();
        DisableHitbox();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !alreadyHit.Contains(other.gameObject))
        {
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null)
            {
                // Calculate knockback direction
                Vector3 knockbackDirection = (other.transform.position - playerCombat.transform.position).normalized;

                // Apply damage with knockback
                enemyHealth.TakeDamage(damage, knockbackDirection);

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