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
        Attack,
        Look_Up,
        Look_Down,
        Death,
        Damage,
    }

    public MoveState CurrentMoveState { get; private set; }

    [Header("Player Attributes")]
    [SerializeField] private Animator animator;
    [SerializeField] private Health health;           // drag the player's Health here
    [SerializeField] private float damageLockTime = 0.4f; // set to your Damage clip's length
    [SerializeField] private float attackLockTime = 0.3f;   // set to windup + recovery
    private float attackLockUntil;

    public static Action<MoveState> OnPlayerActionMoveStateChange;

    private float damageLockUntil;


    private const string idleAnim = "Idle";
    private const string runAnim = "Run";
    private const string jumpAnim = "Jump";
    private const string doubleJumpAnim = "Double_Jump";
    private const string fallAnim = "Fall";
    private const string attackAnim = "Attack";
    private const string lookUpAnim = "Look_Up";
    private const string lookDownAnim = "Look_Down";
    private const string DeathAnim = "Death";
    private const string DamageAnim = "Damage";

    public void SetMoveState(MoveState moveState)
    {

        if (CurrentMoveState == MoveState.Death)
        {
            return;   // death is final
        }

        bool attackLocked = CurrentMoveState == MoveState.Attack && Time.time < attackLockUntil;

        bool damageLocked = CurrentMoveState == MoveState.Damage && Time.time < damageLockUntil;

        if (damageLocked && moveState != MoveState.Death)
        {
            return;
        }

        if (attackLocked && moveState != MoveState.Damage && moveState != MoveState.Death) 
        {
            return;
        }

        if (moveState == CurrentMoveState && moveState != MoveState.Attack) 
        {
            return;
        }        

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

            case MoveState.Attack:
                attackLockUntil = Time.time + attackLockTime;
                animator.Play(attackAnim);
                break;

            case MoveState.Look_Down:
                animator.Play(lookDownAnim);
                break;

            case MoveState.Look_Up:
                animator.Play(lookUpAnim);
                break;

            case MoveState.Death:
                animator.Play(DeathAnim);
                break;

            case MoveState.Damage:
                damageLockUntil = Time.time + damageLockTime;
                animator.Play(DamageAnim);
                break;

            default:
                Debug.LogError("Incorrect Movement State: {moveState} ");
                break;

        }

        OnPlayerActionMoveStateChange?.Invoke(moveState);
        CurrentMoveState = moveState;
    }

    private void OnEnable()
    {
        health.OnDamaged += HandleDamaged;
        health.OnDied += HandleDied;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamaged;
        health.OnDied -= HandleDied;
    }

    private void HandleDamaged() { SetMoveState(MoveState.Damage); }
    private void HandleDied() { SetMoveState(MoveState.Death); }


}
