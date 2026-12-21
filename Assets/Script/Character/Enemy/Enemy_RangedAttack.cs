using UnityEditor.PackageManager.UI;
using System.Collections;
using UnityEngine;

public class Enemy_RangedAttack : Enemy_Attack
{
    [Header("Enemy Attributes")]
    [SerializeField] private float arrowSpeed = 8f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.67f;
    [SerializeField] private float knockbackForce = 4f;
    [SerializeField] private float knockbackUpForce = 2f;
    [SerializeField] private float knockbackDuration = 0.25f;


    [Header("Enemy Components")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Projectile arrowPrefab;

    private float direction;

    protected override void PerformAttack(Transform target)
    {
        direction = Mathf.Sign(target.position.x - attackPoint.position.x);
        StartCoroutine(AttackRoutine(target));
    }

    private IEnumerator AttackRoutine(Transform target)
    {
        IsAttacking = true;

        yield return new WaitForSeconds(attackWindUp);
        if (target != null) Fire(target);

        yield return new WaitForSeconds(attackRecovery);
        IsAttacking = false;
    }

    private void Fire(Transform target)
    {
        Projectile shot = Instantiate(arrowPrefab, attackPoint.position, Quaternion.identity);
        shot.Launch(direction, attackDamage, arrowSpeed, knockbackForce, knockbackUpForce, knockbackDuration);
    }

}
