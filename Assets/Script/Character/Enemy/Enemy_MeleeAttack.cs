using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_MeleeAttack : Enemy_Attack
{

    [Header("Enemy Attributes")]
    [SerializeField] private float attackRadius = 0.25f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.25f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;


    [Header("Enemy Components")]
    [SerializeField] private Transform attackPoint;


    private IEnumerator AttackRoutine()
    {
        IsAttacking = true;

        yield return new WaitForSeconds(attackWindUp);
        DealDamage();

        yield return new WaitForSeconds(attackRecovery);
        IsAttacking = false;
    }
    private void DealDamage()
    {

        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRadius, LayerMask.GetMask("Player"));
        if (hit == null)
        {
            return;
        }

        Rigidbody2D body = hit.attachedRigidbody;

        if (body != null && body.TryGetComponent(out Health health))
        {
            bool damaged = health.TakeDamage(attackDamage);

            if (damaged && !health.IsDead && body.TryGetComponent(out Knockback knockback))
            {
                knockback.Apply(transform.position, knockbackForce, knockbackUpForce, knockbackDuration);
            }
        }
    }

    protected override void PerformAttack(Transform target)
    {
        StartCoroutine(AttackRoutine());
    }

    private void OnDrawGizmosSelected() 
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
