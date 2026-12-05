using Unity.VisualScripting;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    [Header("Debug Log")]
    [SerializeField] private bool debugLog = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (debugLog)
        {
            Debug.Log($"Hazard '{name}' touched by '{collision.name}'", this);
        }

        Rigidbody2D body = collision.attachedRigidbody;

        if (body.TryGetComponent(out Player_Respawn respawn))
        {
            respawn.Respawn();
        }
    }
}
