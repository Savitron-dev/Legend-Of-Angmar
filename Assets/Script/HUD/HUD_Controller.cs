using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD_Controller : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private Health health;
    [SerializeField] private Player_Wallet playerWallet;

    [Header("HUD Components")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text goldText;


    private void Start()
    {
        UpdateBar(health.CurrentHealth, health.MaxHealth);
        UpdateGold(playerWallet.Gold);
    }

    private void UpdateBar(int current, int max)
    {
        fillImage.fillAmount = (float)current / max;
    }

    private void UpdateGold(int gold)
    {
        goldText.text = gold.ToString();
    }

    private void OnEnable()
    { 
        health.OnHealthChanged += UpdateBar;
        playerWallet.OnGoldChanged += UpdateGold;    
    }
    private void OnDisable() 
    { 
        health.OnHealthChanged -= UpdateBar;
    }

}
