using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public int money { get; internal set; } = 1000;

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
            return false;
        }
    }
}
