using UnityEngine;

public class Enemy_RangedAttack : Enemy_Attack
{
    [Header("Enemy Attributes")]
    [SerializeField] private float attackRadius = 0.25f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.25f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;
}
