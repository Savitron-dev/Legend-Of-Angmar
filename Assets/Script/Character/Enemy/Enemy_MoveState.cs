using System;
using UnityEngine;

public class Enemy_MoveState : MonoBehaviour
{
    public enum MoveState
    {
        Idle,
        Run,        
        Attack,        
        Death,
        Damage,
    }

    public MoveState CurrentMoveState { get; private set; }

    [Header("Player Attributes")]
    [SerializeField] private Animator animator;
    [SerializeField] private Health health;           // drag the player's Health here
    [SerializeField] private float damageLockTime = 0.4f; // set to your Damage clip's length

    public static Action<MoveState> OnPlayerActionMoveStateChange;

    private float damageLockUntil;

    private const string idleAnim = "Idle";
    private const string runAnim = "Run";    
    private const string attackAnim = "Attack";    
    private const string DeathAnim = "Death";
    private const string DamageAnim = "Damage";


    public void SetMoveState(MoveState moveState)
    {

        if (CurrentMoveState == MoveState.Death)
        {
            return;   // death is final
        }

        bool damageLocked = CurrentMoveState == MoveState.Damage && Time.time < damageLockUntil;

        if (damageLocked && moveState != MoveState.Death)
        {
            return;
        }

        if (moveState == CurrentMoveState)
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

            case MoveState.Attack:
                animator.Play(attackAnim);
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

    private void HandleDamaged() 
    {
        SetMoveState(MoveState.Damage);
    }
    private void HandleDied() 
    { 
        SetMoveState(MoveState.Death);
    }

}
