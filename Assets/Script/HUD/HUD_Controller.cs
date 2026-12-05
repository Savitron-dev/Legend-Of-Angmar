using UnityEngine;
using UnityEngine.UI;

public class HUD_Controller : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private Health health;

    [Header("HUD Components")]
    [SerializeField] private Image fillImage;


    private void Start()
    {
        UpdateBar(health.CurrentHealth, health.MaxHealth);
    }

    private void UpdateBar(int current, int max)
    {
        fillImage.fillAmount = (float)current / max;
    }

    private void OnEnable()
    { 
        health.OnHealthChanged += UpdateBar;
    
    }
    private void OnDisable() 
    { 
        health.OnHealthChanged -= UpdateBar;
    }

}
