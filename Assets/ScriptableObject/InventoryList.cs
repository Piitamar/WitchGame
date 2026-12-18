using System.Collections.Generic;
using UnityEngine;

public class InventoryList : MonoBehaviour
{
    public List<InventorySlot> slots = new List<InventorySlot>();

    public void AddItem(InventorySlot newSlot)
    {
        InventorySlot slot = slots.Find(x => x.item == newSlot.item);

        if (slot != null)
        {
            slot.quantity += newSlot.quantity;
        }
        else
        {
            slots.Add(new InventorySlot
            {
                item = newSlot.item,
                quantity = newSlot.quantity
            });
        }
    }
}