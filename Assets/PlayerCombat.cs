using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerCombat : MonoBehaviour
{
    Animator animator;
    bool isAttacking;
    float attackCooldown = 0.5f; // Adjust based on your animation length
    float lastAttackTime;

    [Header("Screen Shake")]
    [SerializeField] private float shakeDuration = 0.05f;
    [SerializeField] private float shakeMagnitude = 0.01f;
    private ScreenShake screenShake;

    [Header("Hitboxes")]
    [SerializeField] private PunchHitbox leftHandHitbox;
    [SerializeField] private PunchHitbox rightHandHitbox;
    [SerializeField] private GameObject lefthandpart;
    [SerializeField] private GameObject righthandpart;
    [SerializeField] private CapsuleCollider playercollider;

    void Start()
    {
        screenShake = Camera.main.GetComponent<ScreenShake>();
        if (screenShake == null)
        {
            screenShake = Camera.main.gameObject.AddComponent<ScreenShake>();
        }
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if we can attack (cooldown finished and not currently attacking)
        bool canAttack = Time.time > lastAttackTime + attackCooldown && !isAttacking;

        // Jab animation on left mouse click
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            StartAttack("Jab");
        }

        // Cross animation on right mouse click
        if (Input.GetMouseButtonDown(1) && canAttack)
        {
            StartAttack("Cross");
        }

        if(Input.GetKeyDown("q"))
        {
            StartCoroutine(DodgingLeft());
        }

        if (Input.GetKeyDown("e"))
        {
            StartCoroutine (DodgingRight());
        }

        // Update attacking state by checking current animation
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        isAttacking = stateInfo.IsTag("Attacking"); // Make sure to tag your attack animations
    }

    void StartAttack(string attackType)
    {
        StartCoroutine(shakingscreen());
        animator.SetTrigger(attackType);
        lastAttackTime = Time.time;
        isAttacking = true;
        if (attackType == "Jab")
        {
            StartCoroutine(ManageHitbox(leftHandHitbox, 0.2f, 0.4f)); // Adjust timing to match animation
        }
        else if (attackType == "Cross")
        {
            StartCoroutine(ManageHitbox(rightHandHitbox, 0.2f, 0.4f));
        }
        Debug.Log(attackType + " triggered");
    }

    private IEnumerator DodgingLeft()
    {
       
        animator.SetBool("IsDodgingLeft", true);
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("IsDodgingLeft", false);
       
    }

    private IEnumerator DodgingRight()
    {
    
        animator.SetBool("IsDodgingRight", true);
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("IsDodgingRight", false);
        
    }

    private IEnumerator shakingscreen()
    {
        yield return new WaitForSeconds(0.3f);
        screenShake.TriggerShake(shakeDuration, shakeMagnitude);
    }

    private IEnumerator ManageHitbox(PunchHitbox hitbox, float enableDelay, float activeDuration)
    {
        lefthandpart.SetActive(true);
        righthandpart.SetActive(true);
        yield return new WaitForSeconds(enableDelay);
        hitbox.EnableHitbox();
        yield return new WaitForSeconds(activeDuration);
        hitbox.DisableHitbox();
        lefthandpart.SetActive(false);
        righthandpart.SetActive(false);
    }

    public void EnableHitboxes()
    {
        playercollider.enabled = true;
    }

    public void DisableHitboxes()
    {
        playercollider.enabled = false;
    }
}