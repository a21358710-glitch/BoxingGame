using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System.Collections;

public class EnemyFollow : MonoBehaviour
{
    [Header("Tracking")]
    private GameObject destination;
    private NavMeshAgent agent;
    Animator animator;

    [Header("Combat")]
    [SerializeField] private EnemyHandHitbox[] handHitboxes;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1f;

    private HealthSystem healthSystem;


    private bool canAttack = true;
    private bool isInAttackRange = false;

    void Start()
    {
        healthSystem = GetComponent<HealthSystem>();

        destination = GameObject.FindGameObjectWithTag("Player");
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        // Initialize hitboxes if not set in inspector
        if (handHitboxes == null || handHitboxes.Length == 0)
        {
            handHitboxes = GetComponentsInChildren<EnemyHandHitbox>();
        }

        // Ensure all hitboxes are disabled at start
        foreach (var hitbox in handHitboxes)
        {
            hitbox.DisableHitbox();
        }
    }

    void Update()
    {
        if (healthSystem != null && healthSystem.IsDead()) return;

        if (destination == null || !agent.enabled) return; // Add agent.enabled check

        float distanceToPlayer = Vector3.Distance(transform.position, destination.transform.position);
        isInAttackRange = distanceToPlayer <= attackRange;

        if (!isInAttackRange)
        {
            agent.SetDestination(destination.transform.position);
            agent.isStopped = false;
        }
        else
        {
            agent.isStopped = true;
            FacePlayer();

            if (canAttack)
            {
                Attack();
            }
        }

        // Update animator
        animator.SetBool("IsPunching", isInAttackRange);
    }

    private void FacePlayer()
    {
        Vector3 direction = (destination.transform.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    private void Attack()
    {
        canAttack = false;
        animator.SetTrigger("Attack");
        StartCoroutine(AttackCooldown());
    }

    // Called from animation events
    public void EnableHitboxes()
    {
        foreach (var hitbox in handHitboxes)
        {
            hitbox.EnableHitbox();
        }
    }

    // Called from animation events
    public void DisableHitboxes()
    {
        foreach (var hitbox in handHitboxes)
        {
            hitbox.DisableHitbox();
        }
    }

    private IEnumerator AttackCooldown()
    {

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
}