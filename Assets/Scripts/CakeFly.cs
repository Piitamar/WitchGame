
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CakeProjectile : MonoBehaviour
{
    public float speed = 100f;
    public float lifeTime = 5f;
    public float damage = 10f;

    private Vector2 direction;
    private Rigidbody2D rb;

    [Header("Target Settings")]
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
