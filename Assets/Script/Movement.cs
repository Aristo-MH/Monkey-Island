using UnityEngine;

public class Movement : MonoBehaviour
{
    public float movementSpeed;

    public CharacterController controller;

    public Vector3 movementDirection;

    public float gravity = -9.81f;

    public float fallMultiplier = 2.5f;

    Vector3 velocity;

    public Animator animator;

    public float jumpHeight;

    bool jumpTriggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(movementDirection.magnitude >= 0.1f)
        {
            animator.SetBool("IsWalking", true);
            Vector3 move = movementDirection * movementSpeed * Time.deltaTime;
            controller.Move(move);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }

        HandleJump();
        ApplyGravity();

        if(controller.isGrounded)
        {
            animator.SetBool("IsJumping", false);
        }
    }

    public void SetMovementDirection(Vector2 input)
    {
        movementDirection = new Vector3(input.x, 0, input.y).normalized;
    }

    void HandleJump()
    {
        if(jumpTriggered && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetBool("IsJumping", true);
            jumpTriggered = false;
        }
    }

    public void TriggerJump()
    {
        jumpTriggered = true;
    }

    void ApplyGravity()
    {
        if (velocity.y < 0)
        {
            velocity.y += gravity * fallMultiplier * Time.deltaTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
        controller.Move(velocity * Time.deltaTime);
        if(controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }
}
