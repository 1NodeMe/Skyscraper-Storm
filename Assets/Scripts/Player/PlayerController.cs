using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float crouchMoveSpeed = 2.5f;

    [Header("Jump")] 
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Crouch")] 
    [SerializeField] private Vector2 standingColliderSize = new Vector2(1f, 2f);
    [SerializeField] private Vector2 crouchingColliderSize = new Vector2(1f, 0.1f);

    private Rigidbody2D rb;
    public BoxCollider2D heightCollider;
    private InputManager inputManager;

    private float moveInput;
    private bool isGrounded;
    private bool isCrouching;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputManager = FindFirstObjectByType<InputManager>();

        if (heightCollider != null)
        {
            standingColliderSize = heightCollider.size;
        }
    }

    private void Update()
    {
        HandleInput();
        CheckGround();
        HandleCrouch();
        HandleJump();
    }

    private void FixedUpdate()
    {
        HandleMove();
    }

    private void HandleInput()
    {
        if (inputManager != null)
        {
            moveInput = inputManager.Horizontal;
        }
        else
        {
            moveInput = Input.GetAxisRaw("Horizontal");
        }
    }

    private void HandleMove()
    {
        float speed = isCrouching ? crouchMoveSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        //Ќе ‘Ћ»ѕј“№ ѕерсоанажа, так как спрайт может быть сложным и с оружием
    }

    private void HandleJump()
    {
        bool jumpPressed = inputManager != null ? inputManager.JumpPressed : Input.GetKeyDown(KeyCode.Space);

        if (jumpPressed && isGrounded && !isCrouching)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void HandleCrouch()
    {
        bool crouchHeld = inputManager != null ? inputManager.CrouchHeld : Input.GetKey(KeyCode.LeftControl);

        if (crouchHeld && isGrounded)
        {
            if (!isCrouching)
            {
                isCrouching = true;
                if (heightCollider != null)
                {
                    heightCollider.size = crouchingColliderSize;
                    heightCollider.offset = new Vector2(heightCollider.offset.x, crouchingColliderSize.y / 2f);
                }
            }
        }
        else
        {
            if (isCrouching)
            {
                isCrouching = false;
                if (heightCollider != null)
                {
                    heightCollider.size = standingColliderSize;
                    heightCollider.offset = new Vector2(heightCollider.offset.x, standingColliderSize.y / 2f);
                }
            }
        }
    }

    private void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = true;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
