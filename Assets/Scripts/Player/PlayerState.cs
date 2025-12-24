using UnityEngine;

public enum PlayerStateType
{
    Idle,
    Walking,
    Jumping,
    Falling
}

public class PlayerState : MonoBehaviour
{
    [Header("Current State")]
    [SerializeField] private PlayerStateType currentState = PlayerStateType.Idle;

    [Header("Ground Check")] 
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Movement Thresholds")]
    [SerializeField] private float walkSpeedThreshold = 0.1f;
    [SerializeField] private float fallingVelocityThreshold = -0.1f;

    private Rigidbody2D rb;
    private bool isGrounded;

    public PlayerStateType CurrentState => currentState;
    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogWarning("PlayerState: Rigidbody2D not found, state will not update velocities.");
        }
    }

    private void Update()
    {
        UpdateGroundCheck();
        UpdateState();
    }

    private void UpdateGroundCheck()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
    }

    private void UpdateState()
    {
        if (rb == null) return;

        float velY = rb.linearVelocity.y;
        float velX = Mathf.Abs(rb.linearVelocity.x);

        if (!isGrounded)
        {
            if (velY > 0.01f)
                SetState(PlayerStateType.Jumping);
            else if (velY < fallingVelocityThreshold)
                SetState(PlayerStateType.Falling);
        }
        else
        {
            if (velX > walkSpeedThreshold)
                SetState(PlayerStateType.Walking);
            else
                SetState(PlayerStateType.Idle);
        }
    }

    public void SetState(PlayerStateType newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
    }

    public bool IsInState(PlayerStateType state)
    {
        return currentState == state;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
