using UnityEngine;

public abstract class Enemy_Attack : MonoBehaviour
{
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected float cooldown = 1f;

    public float AttackRange => attackRange;
    public bool IsAttacking { get; protected set; }
    private float nextAttackTime;

    public bool CanAttack(Transform target)
    {
        if (target == null || IsAttacking || Time.time < nextAttackTime) return false;
        return Vector2.Distance(transform.position, target.position) <= attackRange;
    }

    public void StartAttack(Transform target)
    {
        nextAttackTime = Time.time + cooldown;
        PerformAttack(target);
    }

    public virtual void CancelAttack()
    {
        StopAllCoroutines();
        IsAttacking = false;
    }

    protected abstract void PerformAttack(Transform target);
}