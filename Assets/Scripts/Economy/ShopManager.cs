using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private List<ShopItemRuntime> shopItems;
    [SerializeField] private GameObject shopslot;
    [SerializeField] private Transform slotParent;

    //cart reference
    [SerializeField] private List<ShopItemRuntime> cartItems = new ();
    public int totalCharge;
    public event Action onChargeUpdated;
    public event Action onCheckoutCompleted;
    private MoneyManager moneyManager;
    private InventoryList inventoryList;

    private void Start()
    {
        moneyManager = MoneyManager.Instance;
        inventoryList = InventoryList.Instance;
        Debug.Log($"ShopManager initialized. Money: {moneyManager.money}, Inventory slots: {inventoryList.slots.Count}");

    }

    private void Awake()
    {
        foreach (var shopItem in shopItems)
        {
            GameObject shopItemUIObject =
                Instantiate(shopslot, slotParent, false);

            ShopItemUI shopItemUI =
                shopItemUIObject.GetComponent<ShopItemUI>();

            shopItemUI.SetShopItem(shopItem, this);
        }
    }

    public void AddToCart(ShopItemRuntime shopItem)
    {
        cartItems.Add(shopItem);
        totalCharge += shopItem.price;
        onChargeUpdated?.Invoke();
       
    }

    public void Checkout()
    {
        if (moneyManager.SubtractMoney(totalCharge))
        {
            foreach (var cartItem in cartItems)
            {
                inventoryList.AddItem(new InventorySlot
                {
                    item = cartItem.shopItem,
                    quantity = 1
                });
            }
        }
        else
        {
            Debug.LogWarning("Not enough money to complete the checkout.");
        }

        ClearCart(); 
        onCheckoutCompleted?.Invoke();
    }

    private void ClearCart()
    {
        cartItems.Clear();
        totalCharge = 0;
        onChargeUpdated?.Invoke();
    }

}