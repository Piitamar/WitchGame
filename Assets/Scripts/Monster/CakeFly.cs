
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CakeFly : MonoBehaviour
{
    // Movement settings
    [SerializeField] private float speed = 100f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float damage = 10f;

    // References
    private Vector2 direction;
    private Rigidbody2D rb;

    // Target settings
    [SerializeField] private string targetTag = "monster";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;
        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    { 
        if (!collision.transform.root.CompareTag(targetTag))
            return;

        Health health = collision.gameObject.GetComponentInParent<Health>();

        if (health != null)
            {
                health.TakeDamage(damage);
            }

        Destroy(gameObject);
        
    }
}
