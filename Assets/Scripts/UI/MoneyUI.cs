using System;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI moneyText;
    [SerializeField] private TMPro.TextMeshProUGUI totalChargeText;
    [SerializeField] private ShopManager shopManager;

    // alert panel to show when not enough money
    [SerializeField] private GameObject alertPanel;
    private MoneyManager moneyManager;

    private void Awake()
    {
        moneyManager = MoneyManager.Instance;
    }

    private void OnEnable()
    {
        shopManager.onChargeUpdated += UpdateMoneyUI;
        moneyManager.notEnoughMoney += AlertNotEnoughMoney;
    }

    private void OnDisable()
    {
        shopManager.onChargeUpdated -= UpdateMoneyUI;
        moneyManager.notEnoughMoney -= AlertNotEnoughMoney;
    }

    private void Start()
    {
        UpdateMoneyUI(); 
    }

    private void UpdateMoneyUI()
    {
        moneyText.text = $"Money: {moneyManager.money.ToString()}";
        totalChargeText.text = $"Total Charge: {shopManager.totalCharge.ToString()}";
    }

    private void AlertNotEnoughMoney()
    {
        alertPanel.SetActive(true);
        CancelInvoke(nameof(HideAlert));
        Invoke(nameof(HideAlert), 2f);
    }

    private void HideAlert()
    {
        alertPanel.SetActive(false);
    }
}
