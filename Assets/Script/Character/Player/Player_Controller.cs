using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Controller : MonoBehaviour
{
    [Header("Player Attributes")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float doubleJumpForce = 12f;
    [SerializeField] private float groundCheckRadius = 0.5f;

    [Header("Player Action")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    [Header("Player Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Player_MoveState playerMoveState;
    [SerializeField] private Player_Peek playerPeek;
    [SerializeField] private Knockback knockback;


    [Header("Debug Log")]
    [SerializeField] private bool debugLog = true;


    private float moveInput;
    private int maxJump = 2;
    private bool jumpQueued;
    private int jumpRemaining;
    private bool isGrounded;
    private bool wasGrounded;


    // Player_Respawn Attributes;
    public bool IsGrounded => isGrounded;
    public bool ControlLocked { get; set; } // It is a switch that tells player controller to ignore the player's input for a short time.
    public float MoveInput => moveInput;


    private void Update()
    {
        // Takes Movement Input
        bool blocked = ControlLocked || knockback.IsKnockedBack;
        moveInput = blocked ? 0f : moveAction.action.ReadValue<float>();

        // Take Jump Input
        if (!blocked && !ControlLocked && jumpAction.action.WasPressedThisFrame())
        {
            jumpQueued = true;
        }

        UpdateMoveState();

        // Flip the Direction of the Player
        FlipDirectionX();

        
    }

    private void FixedUpdate()
    {
        if (knockback.IsKnockedBack)
        {
            return;
        }
        // For Player Movement
        PlayerMovement();

        // For Player Jump
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, LayerMask.GetMask("Ground", "Platform", "Enemy")) != null;

        if (isGrounded && !wasGrounded)
        {
            jumpRemaining = maxJump;
        }

        wasGrounded = isGrounded;

        if (jumpQueued)
        {
            HandleJump();
            jumpQueued = false;
        }        
    }

        
    private void UpdateMoveState()     // Player Movement Animaition
    {
        bool onGrounded = isGrounded && rb.linearVelocity.y <= 0.1f;

        if (!onGrounded) 
        {
            if (rb.linearVelocity.y < -0.1f)
            {
                playerMoveState.SetMoveState(Player_MoveState.MoveState.Fall);
            }
            return;
        }
        if (moveInput != 0)
        {
            playerMoveState.SetMoveState(Player_MoveState.MoveState.Run);
        }
        else if (playerPeek.PeekDirection > 0)
        {
            playerMoveState.SetMoveState(Player_MoveState.MoveState.Look_Up);
        }
        else if (playerPeek.PeekDirection < 0)
        {
            playerMoveState.SetMoveState(Player_MoveState.MoveState.Look_Down);
        }
        else
        {
            playerMoveState.SetMoveState(Player_MoveState.MoveState.Idle);
        }
    }

    private void PlayerMovement()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput * moveSpeed;
        rb.linearVelocity = velocity;
    }

    private void FlipDirectionX()
    {
        if (moveInput > 0) 
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);            
        }
    }

    private void HandleJump()
    {
        if (jumpRemaining <= 0) return;

        if (jumpRemaining == 2)
        {
            PlayerJump();
        }
        else if (jumpRemaining == 1)
        {
            PlayerDoubleJump();
        }
    }

    private void PlayerJump() 
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        jumpRemaining--;

        playerMoveState.SetMoveState(Player_MoveState.MoveState.Jump);
    }

    private void PlayerDoubleJump() 
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * doubleJumpForce, ForceMode2D.Impulse);

        jumpRemaining--;

        playerMoveState.SetMoveState(Player_MoveState.MoveState.Double_Jump);
    }

    private void OnDrawGizmos()
    {
        if (debugLog)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }
    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }
}
