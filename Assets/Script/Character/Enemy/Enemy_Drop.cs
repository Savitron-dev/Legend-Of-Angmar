using UnityEngine;

public class Enemy_Drop : MonoBehaviour
{
    [Header("Drop Attribute")]
    [SerializeField] private float maxX = 2.5f;
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxY = 6f;
    [SerializeField] private float minY = 4f;
    [SerializeField] private int minCoins = 0;
    [SerializeField] private int maxCoins = 2;
    [SerializeField] private float healthPackChance = 0.4f;

    [Header("Drop Components")]
    [SerializeField] GameObject goldPrefab;
    [SerializeField] GameObject healthPackPrefab;


    public void Drop() 
    {
        int coins = Random.Range(minCoins, maxCoins + 1);
        for (int i = 0; i < coins; i++) 
        {
            Spawn(goldPrefab);
        }

        if (Random.value <= healthPackChance)
        {
            Spawn(healthPackPrefab);
        }
    }

    private void Spawn(GameObject prefab) 
    {
        Vector3 spawnPoint = transform.position + Vector3.up * 0.5f;
        GameObject item = Instantiate(prefab, spawnPoint, Quaternion.identity);

        if (item.TryGetComponent(out Rigidbody2D itemRb)) 
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            itemRb.AddForce(new Vector2(x,y), ForceMode2D.Impulse);
        }
    }

}
