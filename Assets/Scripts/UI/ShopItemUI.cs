using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    // UI references
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemPrice;
    [SerializeField] private TextMeshProUGUI itemQuantity;

    // cart reference
    private ShopItemRuntime currentItem;
    private ShopManager shopManager;
    [SerializeField] private Button buyButton;

    public void SetShopItem(ShopItemRuntime shopItem, ShopManager manager)
    {
        currentItem = shopItem;
        shopManager = manager;
        itemIcon.sprite = shopItem.shopItem.Icon;
        itemName.text = shopItem.shopItem.Name;
        itemPrice.text = shopItem.price.ToString();
        itemQuantity.text = shopItem.quantity.ToString();

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyButtonClicked);
    }

    public void OnBuyButtonClicked()
    {
        shopManager.AddToCart(currentItem);
    }

}
