using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IndigrientSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] new TMP_Text name;
    [SerializeField] TMP_Text quantity;

    public void Setup(Ingredient ingredient)
    {
        icon.sprite = ingredient.item.Icon;
        name.text = ingredient.item.Name;
        quantity.text = ingredient.amount.ToString();
    }

    public void UpdateAmount(int amount)
    {
        quantity.text = amount.ToString();
    }
}
