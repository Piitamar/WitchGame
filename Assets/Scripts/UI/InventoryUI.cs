using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    private InventoryList inventory;
    [SerializeField] private Transform slotsParent;
    [SerializeField] private GameObject panel;

    void Start() => panel.SetActive(false);

    private void Awake()
    {
        inventory = InventoryList.Instance;
    }

    void OnEnable()
    {
        for (int i = 0; i < slotsParent.childCount; i++)
        {
            Transform slot = slotsParent.GetChild(i);
            Image icon = slot.GetChild(0).GetComponent<Image>();
            TMP_Text count = slot.GetComponentInChildren<TMP_Text>(true);

            bool hasItem = i < inventory.slots.Count;
            icon.enabled = hasItem;
            if (hasItem) icon.sprite = inventory.slots[i].item.Icon;
            if (count) count.text = hasItem ? inventory.slots[i].quantity.ToString() : "";
        }
    }

    public void Toggle() => panel.SetActive(!panel.activeSelf);
}