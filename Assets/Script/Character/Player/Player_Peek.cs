using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Peek : MonoBehaviour
{
    [Header("Player Action")]
    [SerializeField] private InputActionReference peekAction;

    [Header("Player Components")]
    [SerializeField] private Player_Controller playerController;
    [SerializeField] private Player_MoveState playerMoveState;

    private float lookDelay = 0.4f;

    public int PeekDirection
    {
        get; private set;
    }

    private int heldDirection;
    private float holdTimer;


    private void Update()
    {
        float input = playerController.ControlLocked ? 0f : peekAction.action.ReadValue<float>();

        int direction = Mathf.Abs(input) > 0f ? (int)Mathf.Sign(input) : 0;

        bool canLook = playerController.IsGrounded && Mathf.Abs(playerController.MoveInput) < 0.01f;

        if (direction != 0 && canLook && direction == heldDirection)
        {
            holdTimer += Time.deltaTime;
        }
        else
        { 
            holdTimer = 0f;
        }

        heldDirection = direction;
        PeekDirection = holdTimer >= lookDelay ? direction : 0;

    }

    private void OnEnable() 
    {
        peekAction.action.Enable();
    }
    private void OnDisable()
    {
        peekAction.action.Disable();
    }
}
