using System;
using UnityEngine;

public class Player_MoveState : MonoBehaviour
{
    public enum MoveState
    {
        Idle,
        Run,
        Jump,
        Double_Jump,
        Fall,
        Look_Up,
        Look_Down,
    }

    public MoveState CurrentMoveState { get; private set; }

    [Header("Player Attributes")]
    [SerializeField] private Animator animator;
    private const string idleAnim = "Idle";
    private const string runAnim = "Run";
    private const string jumpAnim = "Jump";
    private const string doubleJumpAnim = "Double_Jump";
    private const string fallAnim = "Fall";
    private const string lookUpAnim = "Look_Up";
    private const string lookDownAnim = "Look_Down";

    public static Action<MoveState> OnPlayerActionMoveStateChange;
    public void SetMoveState(MoveState moveState)
    {
        if (moveState == CurrentMoveState) return;

        switch (moveState)
        {
            case MoveState.Idle:
                animator.Play(idleAnim);
                break;

            case MoveState.Run:
                animator.Play(runAnim);
                break;

            case MoveState.Jump:
                animator.Play(jumpAnim);
                break;

            case MoveState.Double_Jump:
                animator.Play(doubleJumpAnim);
                break;

            case MoveState.Fall:
                animator.Play(fallAnim);
                break;

            case MoveState.Look_Down:
                animator.Play(lookDownAnim);
                break;

            case MoveState.Look_Up:
                animator.Play(lookUpAnim);
                break;

            default:
                Debug.LogError("Incorrect Movement State: {moveState} ");
                break;

        }

        OnPlayerActionMoveStateChange?.Invoke(moveState);
        CurrentMoveState = moveState;
    }
}
