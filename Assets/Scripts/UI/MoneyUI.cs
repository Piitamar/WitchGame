using System;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI moneyText;
    [SerializeField] private TMPro.TextMeshProUGUI totalChargeText;
    [SerializeField] private ShopManager shopManager;

    private void OnEnable()
    {
        shopManager.onChargeUpdated += UpdateMoneyUI;
    }

    private void OnDisable()
    {
        shopManager.onChargeUpdated -= UpdateMoneyUI;
    }

    private void UpdateMoneyUI()
    {
        moneyText.text = $"Money: {shopManager.moneyManager.money.ToString()}";
        totalChargeText.text = $"Total Charge: {shopManager.totalCharge.ToString()}";
    }
}
