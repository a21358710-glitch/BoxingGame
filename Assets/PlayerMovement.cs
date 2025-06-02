using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    Animator animator;
    public float speed = 5f;
    public float jumpHeight = 0.5f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool wasMoving;
    public int playerscore = 0;

    void Start()
    {
        animator = GetComponent<Animator>();
       
        if (animator == null) Debug.LogError("No Animator found!");
        if (animator.runtimeAnimatorController == null)
            Debug.LogError("No Animator Controller assigned!");
        controller = GetComponent<CharacterController>();
        Debug.Log("PlayerMovement initialized");
    }

    void Update()
    {
        // Ground check
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Movement input
        Vector3 move = Vector3.zero;
        bool isMoving = false;

        if (Input.GetKey(KeyCode.W)) { move += transform.forward; isMoving = true; }
        if (Input.GetKey(KeyCode.S)) { move -= transform.forward; isMoving = true; }
        if (Input.GetKey(KeyCode.A)) { move -= transform.right; isMoving = true; }
        if (Input.GetKey(KeyCode.D)) { move += transform.right; isMoving = true; }

        // Debug current input state
        if (isMoving)
        {
            Debug.Log($"Movement input detected: {move}");
        }

        // Only update animator when state changes
        if (isMoving != wasMoving)
        {
            Debug.Log($"Movement state changed. IsRunning = {isMoving}");
            animator.SetBool("IsRunning", isMoving);
            wasMoving = isMoving;
        }

        // Apply movement
        if (move.magnitude > 1)
        {
            move.Normalize();
            Debug.Log("Normalized movement vector");
        }

        controller.Move(move * speed * Time.deltaTime);

        // Jumping
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            StartCoroutine(JumpingJoseph());
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private IEnumerator JumpingJoseph()
    {
        animator.SetBool("IsJumping", true);
        Debug.Log("Jump triggered");
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("IsJumping", false);
    }
}