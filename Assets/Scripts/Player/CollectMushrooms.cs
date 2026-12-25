using UnityEngine;

public class CollectMushrooms : MonoBehaviour
{
    [SerializeField] private GameObject vfxPrefab;
    [SerializeField] private ItemData mushroomItem;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            InventoryList inventoryList = InventoryList.Instance;


            if (inventoryList == null)
            {
                Debug.LogError("InventoryList Instance is null!");
                return;
            }

            Instantiate(vfxPrefab, transform.position, Quaternion.identity);
            Debug.Log("Mushroom Item: " + mushroomItem);
            Debug.Log("Inventory Instance: " + inventoryList);

            inventoryList.AddItem(new InventorySlot
            {
                item = mushroomItem,
                quantity = 1
            });

            Destroy(gameObject);
        }
    }
}