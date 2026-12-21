using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float HPfull = 200f;
    public float HPcurrent = 200f;
    private bool isDead => HPcurrent <= 0;
    public event Action DeathEvent;

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        HPcurrent -= damage;
        if (HPcurrent <= 0)
        {
            HPcurrent = 0;
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        HPcurrent += amount;
        if (HPcurrent > HPfull)
        {
            HPcurrent = HPfull;
        }
    }

    private void Die()
    {
        DeathEvent?.Invoke();
    }

}
