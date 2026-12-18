using UnityEngine;

public class Enemy_RangedAttack : Enemy_Attack
{
    [Header("Enemy Attributes")]
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackWindUp = 0.35f;
    [SerializeField] private float attackRecovery = 0.67f;
    [SerializeField] private float knockbackForce = 4f;
    [SerializeField] private float knockbackUpForce = 2f;
    [SerializeField] private float knockbackDuration = 0.25f;


    [Header("Enemy Components")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private GameObject ArrowPrefab;




}
