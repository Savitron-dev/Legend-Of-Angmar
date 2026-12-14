using UnityEngine;

public class Pickup : MonoBehaviour
{
    [Header("Collectibles Attributes")]
    [SerializeField] private int goldAmount;
    [SerializeField] private int healAmount;
    [SerializeField] private float lifeTime = 30f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D body = collision.rigidbody;
        if (body == null)
        {
            return;
        }

        bool collected = false;

        if ( goldAmount > 0 && body.TryGetComponent(out Player_Wallet playerWallet)) 
        {
            playerWallet.AddGold(goldAmount);
            collected = true;
        }

        if (healAmount > 0 && body.TryGetComponent(out Health health)) 
        {
            health.Heal(healAmount);
            collected = true;
        }

        if (collected)
        {
            Destroy(gameObject);
        }
    }
}
