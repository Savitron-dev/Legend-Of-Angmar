using System;
using UnityEngine;

public class Player_Wallet : MonoBehaviour
{
    public event Action<int> OnGoldChanged;
    public int Gold => Game_Session.Gold;

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        Game_Session.Gold += amount;
        OnGoldChanged?.Invoke(Gold);
    }

}