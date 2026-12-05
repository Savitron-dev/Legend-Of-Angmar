using Unity.VisualScripting;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    [Header("Debug Log")]
    [SerializeField] private bool debugLog = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (debugLog)
        {
            Debug.Log($"Hazard '{name}' touched by '{collision.name}'", this);
        }

        Rigidbody2D body = collision.attachedRigidbody;

        bool hasHealth = body.TryGetComponent(out Health health);

        if (hasHealth) 
        {
            health.TakeDamage(damage);
        } 

        bool isDead = hasHealth && health.IsDead;

        if (body.TryGetComponent(out Player_Respawn respawn))
        {
            respawn.Respawn();
        }
    }
}
