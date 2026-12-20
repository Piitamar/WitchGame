
using UnityEngine;

public class ShopToggle : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;
    public void ToggleShopPanel()
    {
        shopPanel.SetActive(!shopPanel.activeSelf);
    }
}
