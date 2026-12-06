using UnityEngine;

public class Knockback : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    private float knockbackUntil;

    public bool IsKnockedBack => Time.time < knockbackUntil;

    public void Apply(Vector2 sourcePosition, float horizontalForce, float upwardForce, float duration)
    {
        float direction = Mathf.Sign(transform.position.x - sourcePosition.x);
        rb.linearVelocity = new Vector2(direction * horizontalForce, upwardForce);
        knockbackUntil = Time.time + duration;
    }
}
