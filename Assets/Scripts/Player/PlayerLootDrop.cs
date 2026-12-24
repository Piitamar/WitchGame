using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLootDrop : MonoBehaviour
{
    private ItemSlot nearbyLoot;
    private InventoryList inventory;

    private void Awake()
    {
        inventory = InventoryList.Instance;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out ItemSlot loot)) nearbyLoot = loot;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out ItemSlot loot) && loot == nearbyLoot)
            nearbyLoot = null;
    }

    public void OnLootDrop(InputAction.CallbackContext context)
    {
        if (!context.performed || nearbyLoot == null) return;

        inventory.AddItem(new InventorySlot { item = nearbyLoot.item, quantity = nearbyLoot.quantity });
        Destroy(nearbyLoot.gameObject);
        nearbyLoot = null;
    }
}