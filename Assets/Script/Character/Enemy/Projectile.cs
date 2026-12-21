using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Attributes")]
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private float lifeTime = 4f;


    private int damage;
    private float knockbackForce, knockbackUpForce, knockbackDuration;
    private bool hasHit;


    public void Launch(float direction, int damage, float speed, float knockbackForce, float knockbackUpForce, float knockbackDuration) 
    {
        this.damage = damage;
        this.knockbackForce = knockbackForce;
        this.knockbackUpForce = knockbackUpForce;
        this.knockbackDuration = knockbackDuration;

        rigidbody.linearVelocity = new Vector2(direction * speed, 0f);
        transform.localScale = new Vector3(direction, 1f, 1f);

        Destroy(gameObject, lifeTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) 
        {
            return;
        }

        if ((1 << collision.gameObject.layer & LayerMask.GetMask("Ground")) != 0) 
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        Rigidbody2D body = collision.attachedRigidbody;

        if (body == null || !body.TryGetComponent(out Health health))
        {
            return;
        }
        else 
        {
            hasHit = true;
            bool damaged = health.TakeDamage(damage);

            if (damaged && !health.IsDead && body.TryGetComponent(out Knockback knockback)) 
            {
                knockback.Apply(transform.position, knockbackForce, knockbackUpForce, knockbackDuration);
            }
        }
        

        Destroy(gameObject);        
    }

}