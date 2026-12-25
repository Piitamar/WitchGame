using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public int money { get; internal set; } = 10000;
    public event Action notEnoughMoney;
    public static MoneyManager Instance;

    private void Awake()
    {
        Debug.Log($"Money Awake | ID: {GetInstanceID()} | Money: {money}");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    public bool SubtractMoney(int amount)
    {
        if (amount <= money)
        {
            money -= amount;
            return true;
        }
        else
        {
            Debug.LogWarning("Not enough money to subtract the specified amount.");
            notEnoughMoney?.Invoke();
            return false;
        }
    }
}
