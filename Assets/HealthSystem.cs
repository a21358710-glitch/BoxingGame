using UnityEngine;
using UnityEngine.AI; // Add this namespace
using System.Collections.Generic;
using System.Collections;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] public int currentHealth;
    public GameObject particlesystem;

    [Header("Damage Effects")]
    [SerializeField] private Material damagedMaterial;
    [SerializeField] private float materialChangeDuration = 0.2f;
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private float knockbackDuration = 0.3f; // How long to disable NavMeshAgent
    [SerializeField] private SkinnedMeshRenderer targetSkinnedMeshRenderer;

    private Material originalMaterial;
    private Coroutine materialRevertCoroutine;
    private Rigidbody rb;
    private NavMeshAgent navMeshAgent; // Reference to NavMeshAgent
    private Coroutine knockbackCoroutine;
    private bool isDead = false;
    Animator animator;

    [SerializeField] private HealthBarScript _healthbar;
    public PlayerMovement playermovement;
    public GameObject sign;
   


    void Start()
    {
       
        currentHealth = maxHealth;
        _healthbar.UpdateHealthBar(maxHealth, currentHealth);
        rb = GetComponent<Rigidbody>();
        navMeshAgent = GetComponent<NavMeshAgent>(); // Get the NavMeshAgent

        if (targetSkinnedMeshRenderer == null)
        {
            targetSkinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (targetSkinnedMeshRenderer == null)
            {
                Debug.LogError("No SkinnedMeshRenderer found on " + gameObject.name + " or its children!");
            }
        }
        animator = GetComponent<Animator>();

        if (targetSkinnedMeshRenderer != null)
        {
            originalMaterial = new Material(targetSkinnedMeshRenderer.material);
            targetSkinnedMeshRenderer.material = originalMaterial;
        }
    }

    public void TakeDamage(int damage, Vector3 knockbackDirection)
    {
        currentHealth -= damage;
        if (playermovement != null)
        {
            playermovement.playerscore += 5;
            // Find the ScoreUI and update it
            FindObjectOfType<ScoreUI>()?.UpdateScore(playermovement);
        }
        _healthbar.UpdateHealthBar(maxHealth, currentHealth);

        if (animator != null)
        {
            animator.SetTrigger("IsHit"); // Changed from SetBool to SetTrigger
        }

        // Apply visual damage effect
        if (targetSkinnedMeshRenderer != null && damagedMaterial != null)
        {
            if (materialRevertCoroutine != null)
                StopCoroutine(materialRevertCoroutine);

            targetSkinnedMeshRenderer.material = new Material(damagedMaterial);
            materialRevertCoroutine = StartCoroutine(RevertMaterial());
        }

        // Apply knockback
        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);

        knockbackCoroutine = StartCoroutine(ApplyKnockback(knockbackDirection));

        if (currentHealth <= 0)
            StartCoroutine(Die());
    }

    private IEnumerator ApplyKnockback(Vector3 direction)
    {
        if (rb != null)
        {
            // Disable NavMeshAgent temporarily
            if (navMeshAgent != null)
            {
                navMeshAgent.enabled = false;
                animator.SetBool("IsHit", true);
            }

            // Apply knockback force
            rb.isKinematic = false; // Ensure rigidbody is not kinematic
            rb.AddForce(direction * knockbackForce, ForceMode.Impulse);

            // Wait for knockback duration
            yield return new WaitForSeconds(knockbackDuration);

            // Re-enable NavMeshAgent
            if (navMeshAgent != null)
            {
                rb.linearVelocity = Vector3.zero; // Stop any remaining movement
                rb.isKinematic = true; // Set kinematic to prevent physics interference
                navMeshAgent.enabled = true;
                animator.SetBool("IsHit", false);
            }
        }
    }

    private System.Collections.IEnumerator RevertMaterial()
    {
        yield return new WaitForSeconds(materialChangeDuration);
        if (targetSkinnedMeshRenderer != null)
        {
            targetSkinnedMeshRenderer.material = originalMaterial;
        }
        materialRevertCoroutine = null;
    }

    

    private IEnumerator Die()
    {
        sign.SetActive(true);
        isDead = true;
        navMeshAgent.enabled = false;
        animator.SetBool("IsDead", true);
        // Disable collider and other components
        GetComponent<Collider>().enabled = false;
        if (TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
        }
        Instantiate(particlesystem, transform.position + new Vector3(0, -1f, 0), Quaternion.identity);

        yield return new WaitForSeconds(3f);
        gameObject.SetActive(false);
    }



    public bool IsDead() => isDead;

}