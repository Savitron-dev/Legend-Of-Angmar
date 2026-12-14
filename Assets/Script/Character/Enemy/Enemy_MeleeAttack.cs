using UnityEngine;

public class Enemy_MeleeAttack : MonoBehaviour
{

    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackRadius = 0.25f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.25f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;


    private float attackReadyAt;


    private IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(attackWindUp);
        if (enemyState == EnemyState.Death) yield break;

        DealDamage();

        yield return new WaitForSeconds(attackRecovery);
        attackReadyAt = Time.time + attackCooldown;
        SetState(EnemyState.Chase);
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
}
