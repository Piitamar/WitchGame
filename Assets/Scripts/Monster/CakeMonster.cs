using UnityEngine;

public class CakeMonster : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.DeathEvent += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.DeathEvent -= HandleDeath;
    }

    private void HandleDeath()
    {
        Debug.Log("Enemy died!");
        Destroy(gameObject);
        
    }
}
