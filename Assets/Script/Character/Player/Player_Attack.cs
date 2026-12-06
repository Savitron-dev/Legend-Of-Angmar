using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Attack : MonoBehaviour
{
    [Header("Player Action")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Player Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Player_MoveState playerMoveState;
    [SerializeField] private Player_Controller playerController;
    [SerializeField] private Knockback knockback;
    [SerializeField] private Health health;

    [Header("Player Attributes")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackRadius = 0.25f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.25f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;

    [Header("Debug Log")]
    [SerializeField] private bool debugLog = true;


    private float attackBusyUntil;
    private bool IsAttacking => Time.time < attackBusyUntil;

    private void Update()
    {
        if (!attackAction.action.WasPressedThisFrame()) 
        {
            return;
        }

        if (IsAttacking || health.IsDead || playerController.ControlLocked || knockback.IsKnockedBack) 
        {
            return;
        }

        attackBusyUntil = Time.time + attackWindUp + attackRecovery;

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        playerMoveState.SetMoveState(Player_MoveState.MoveState.Attack);

        yield return new WaitForSeconds(attackWindUp);
        DealDamage();
    }

    private void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, LayerMask.GetMask("Enemy"));
        HashSet<Health> alreadyHit = new HashSet<Health>();

        foreach (Collider2D hit in hits)
        {
            Rigidbody2D body = hit.attachedRigidbody;
            if (body == null || !body.TryGetComponent(out Health enemyHealth)) continue;
            if (!alreadyHit.Add(enemyHealth)) continue;

            bool damaged = enemyHealth.TakeDamage(attackDamage);
            if (damaged && !enemyHealth.IsDead && body.TryGetComponent(out Knockback enemyKnockback))
                enemyKnockback.Apply(transform.position, knockbackForce, knockbackUpForce, knockbackDuration);
        }
    }
    private void OnEnable()
    {
        attackAction.action.Enable();
        health.OnDamaged += CancelAttack;
        health.OnDied += CancelAttack;
    }

    private void OnDisable()
    {
        attackAction.action.Disable();
        health.OnDamaged -= CancelAttack;
        health.OnDied -= CancelAttack;
    }

    private void CancelAttack()
    {
        StopAllCoroutines();
        attackBusyUntil = 0f;
    }



    // DEBUGGING 

    private void OnDrawGizmosSelected()
    {
        if (debugLog)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }

}
