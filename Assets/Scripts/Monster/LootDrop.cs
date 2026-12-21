using System;
using UnityEngine;

public class LootDrop : MonoBehaviour
{
    // Loot drop settings
    [SerializeField] private GameObject lootPrefab1;
    [SerializeField] private GameObject lootPrefab2;
    [SerializeField] private GameObject dropPosition;

    [SerializeField] private int dropQuantity1 = 2;
    [SerializeField] private int dropQuantity2 = 1;

    [SerializeField] private float horizontalForce = 2f;
    [SerializeField] private float upwardForce = 5f;

    // Event handlers for loot drop events
    private Action dropLoot1Handler;
    private Action dropLoot2Handler;

    // Reference to the Health component
    [SerializeField] private Health health;

    private void OnEnable()
    {
        if (health != null)
        {
            dropLoot1Handler = () => DropLoot(lootPrefab1, dropQuantity1);
            dropLoot2Handler = () => DropLoot(lootPrefab2, dropQuantity2);

            health.DeathEvent += dropLoot1Handler;
            health.DeathEvent += dropLoot2Handler;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.DeathEvent -= dropLoot1Handler;
            health.DeathEvent -= dropLoot2Handler;
        }
    }

    void DropLoot(GameObject lootPrefab, int dropQuantity)
    {
        for (int i = 0; i < dropQuantity; i++)
        {
            GameObject loot = Instantiate(
                lootPrefab,
                dropPosition.transform.position,
                Quaternion.identity
            );

            Rigidbody2D rb = loot.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 force = new Vector2(
                    -horizontalForce + UnityEngine.Random.Range(-0.5f, 0.5f),
                    upwardForce + UnityEngine.Random.Range(-1f, 1f)
                );

                rb.AddForce(force, ForceMode2D.Impulse);
            }
        }
    }
}