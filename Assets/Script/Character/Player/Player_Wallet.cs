using System;
using UnityEngine;

public class Player_Wallet : MonoBehaviour
{
    public event Action<int> OnGoldChanged;
    public int Gold { get; private set;}

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        Gold += amount;
        OnGoldChanged?.Invoke(Gold);
    }

}