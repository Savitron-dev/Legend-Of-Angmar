using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Controller : MonoBehaviour
{
    private enum EnemyState { Chase, Patrol, Attack, Death }

    [Header("Enemy Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Enemy_MoveState enemyMoveState;
    [SerializeField] private Enemy_Drop enemyDrop;
    [SerializeField] private Enemy_Attack enemyAttack;
    [SerializeField] private EnemyState enemyState = EnemyState.Patrol;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform edgeCheck;
    [SerializeField] private Transform detectionPoint;
    [SerializeField] private Knockback knockback;
    [SerializeField] private Health health;          
    private Transform player;

    [Header("Enemy Attributes")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float checkRadius = 0.1f;
    [SerializeField] private int facing = 1;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float loseSightRange = 9f;
    [SerializeField] private float detectionHeight = 2f;
    [SerializeField] private float chaseSpeed = 3f;    
    [SerializeField] private float destroyDelay = 1.5f; 


    [Header("Debug Log")]
    [SerializeField] private bool debugLog = true;


    private void Start()
    {
        enemyMoveState.SetMoveState(Enemy_MoveState.MoveState.Run);
        SetState(EnemyState.Patrol);
    }

    private void FixedUpdate()
    {
        if (knockback.IsKnockedBack) 
        {
            return;
        }
        switch (enemyState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.Death:
                break;
        }
    }

    private void SetState(EnemyState newState)
    {
        if (enemyState == EnemyState.Death || enemyState == newState)
        {
            return;
        }
        enemyState = newState;


        switch (newState)
        {
            case EnemyState.Patrol:
                enemyMoveState.SetMoveState(Enemy_MoveState.MoveState.Run);
                break;

            case EnemyState.Chase:
                enemyMoveState.SetMoveState(Enemy_MoveState.MoveState.Run);
                break;
            case EnemyState.Attack:
                enemyMoveState.SetMoveState(Enemy_MoveState.MoveState.Attack);
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                enemyAttack.StartAttack(player);
                break;
           
            case EnemyState.Death:
                enemyMoveState.SetMoveState(Enemy_MoveState.MoveState.Death);
                enemyAttack.CancelAttack();
                break;


        }
    }


    //---------------------------------- STATE MACHINE ----------------------------------------------

    // Patrol
    private void Patrol()
    {
        bool hazardAhead = Physics2D.OverlapCircle(edgeCheck.position, checkRadius, LayerMask.GetMask("Hazard")) != null;
        bool groundAhead = Physics2D.OverlapCircle(edgeCheck.position, checkRadius, LayerMask.GetMask("Ground")) != null;
        bool checkAhead = Physics2D.OverlapCircle(wallCheck.position, checkRadius, LayerMask.GetMask("Check")) != null;
        bool wallAhead = Physics2D.OverlapCircle(wallCheck.position, checkRadius, LayerMask.GetMask("Ground")) != null;

        if (!groundAhead || wallAhead || hazardAhead || checkAhead)
        {
            FlipDirectionX();
        }

        rb.linearVelocity = new Vector2(facing * moveSpeed, rb.linearVelocity.y);

        Transform seen = DetectPlayer(detectionRange);

        if (seen != null && HasOnLineOfSight(seen))
        {
            player = seen;
            SetState(EnemyState.Chase);
        }
    }

    // Chase
    private void Chase()
    {
        if (player == null || DetectPlayer(detectionRange) == null)
        {
            player = null;
            SetState(EnemyState.Patrol);
            return;
        }

        float dx = player.position.x - transform.position.x;

        if (Mathf.Abs(dx) > 0.1f && Mathf.Sign(dx) != facing)
        {
            FlipDirectionX();
        }

        bool sameHeight = Mathf.Abs(player.position.y - transform.position.y) < 1f;
        if (sameHeight && HasOnLineOfSight(player) && enemyAttack.CanAttack(player)) 
        {
            SetState(EnemyState.Attack);
        }

        bool hazardAhead = Physics2D.OverlapCircle(edgeCheck.position, checkRadius, LayerMask.GetMask("Hazard")) != null;
        bool checkAhead = Physics2D.OverlapCircle(edgeCheck.position, checkRadius, LayerMask.GetMask("Check")) != null;
        bool groundAhead = Physics2D.OverlapCircle(edgeCheck.position, checkRadius, LayerMask.GetMask("Ground")) != null;
        bool wallAhead = Physics2D.OverlapCircle(wallCheck.position, checkRadius, LayerMask.GetMask("Ground")) != null;

        float speed = (!wallAhead && groundAhead && !hazardAhead) ? facing * chaseSpeed : 0f;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);

    }

    // Attack
    private void Attack()
    {
        if (!enemyAttack.IsAttacking) 
        {
            SetState(EnemyState.Chase);
        } 
    }

    private void Death()
    {

    }


    // ------------------------- PATROL SEQUENCE ----------------------------------

    private void FlipDirectionX()
    {
        facing *= -1;
        transform.localScale = new Vector3(facing, 1f, 1f);
    }


    // ------------------------- CHASE SEQUENCE ----------------------------------

    private Transform DetectPlayer(float range)
    {
        Vector2 size = new Vector2(range * 2f, detectionHeight);
        Collider2D hit = Physics2D.OverlapBox(detectionPoint.position, size, 0f, LayerMask.GetMask("Player"));
        return hit != null ? hit.transform : null;
    }

    private bool HasOnLineOfSight(Transform t)
    {
        return !Physics2D.Linecast(transform.position, t.position, LayerMask.GetMask("Ground"));
    }


    // ------------------------- ATTACK SEQUENCE ----------------------------------

    

    // ---------------------------- DEATH SEQUENCE --------------------------------

    private void OnEnable() { health.OnDied += HandleDied; }
    private void OnDisable() { health.OnDied -= HandleDied; }

    private void HandleDied()
    {
        SetState(EnemyState.Death);
        enemyDrop.Drop();
        Destroy(gameObject, destroyDelay);
    }



    // DEBUGGING 

    private void OnDrawGizmosSelected()
    {
        if (debugLog) 
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(edgeCheck.position, checkRadius);
            Gizmos.color = Color.darkOrange;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
            Gizmos.color = Color.purple;
            Gizmos.DrawWireCube(detectionPoint.position, new Vector3(detectionRange * 2f, detectionHeight, 0f));
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(detectionPoint.position, new Vector3(loseSightRange * 2f, detectionHeight, 0f));
            
        }

    }


}
