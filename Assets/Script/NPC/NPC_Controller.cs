using UnityEngine;
using UnityEngine.InputSystem;

public class NPC_Controller : MonoBehaviour
{
    [Header("Player Attributes")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float doubleJumpForce = 5f;
    private float xPosLastFrame;
    private float xPosLastFrame1;

    [Header("Player Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidbody2D;
    [SerializeField] private NPC_MoveState npcMoveState;

    Vector2 movement;

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x == xPosLastFrame1 && rigidbody2D.linearVelocity.y == 0)
        {
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Idle);
            //PlayerLookUp();
            //PlayerLookDown();
        }
        else if (transform.position.x != xPosLastFrame1 && rigidbody2D.linearVelocity.y == 0) 
        {
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Run);
        }
        else if (rigidbody2D.linearVelocity.y < 0)
        {
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Fall);
        }

        xPosLastFrame1 = transform.position.x;


        PlayerMovement();
        PlayerJump();
        FlipDirection();
        

        Debug.DrawRay(transform.position, Vector2.down * 1.5f, Color.red);
    }

    private void FlipDirection() 
    {
        float input = Input.GetAxisRaw("Horizontal");
        if (input > 0 && (transform.position.x > xPosLastFrame))
        {
            spriteRenderer.flipX = false; //Moving Right
        }
        else if (input < 0 && (transform.position.x < xPosLastFrame))
        {
            spriteRenderer.flipX = true; //Moving Left
        }

        xPosLastFrame = transform.position.x;
    }
    public void PlayerMovement()
    {
        // Using Transform for Movement (NOT USING RIGIDBODY)
        float input = Input.GetAxisRaw("Horizontal");
        movement.x = input * speed * Time.deltaTime;
        transform.Translate(movement);
    }
    public void PlayerJump() 
    {
        if (Input.GetButtonDown("Jump") && GetIsGrounded()) 
        {
            rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Jump);
        }
    }

    private bool GetIsGrounded() 
    {
        return Physics2D.Raycast(transform.position, Vector2.down, 1.5f, LayerMask.GetMask("Ground"));
    }

    public void PlayerLookUp() 
    {
        if (Gamepad.current.dpad.up.isPressed || Input.GetKey(KeyCode.W))
        {
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Look_Up);            
        }
    }

    public void PlayerLookDown() 
    {
        if (Gamepad.current.dpad.down.isPressed || Input.GetKey(KeyCode.S))
        {
            npcMoveState.SetMoveState(NPC_MoveState.MoveState.Look_Down);            
        }
    }
}
