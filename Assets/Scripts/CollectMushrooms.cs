using UnityEngine;

public class CollectMushrooms : MonoBehaviour
{
    [SerializeField] private GameObject vfxPrefab;   

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject vfx = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
            
            Destroy(gameObject);
        }
    }
}