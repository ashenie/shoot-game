using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int health ;
    public event EventHandler OnDie;
    public event EventHandler OnDamage;
    private int maxHealth;

    private void Awake()
    {
        maxHealth = 100;
    }

    public void Damage(int damageAmount)
    {
        health -= damageAmount;
        if (health < 0)
        {
            health = 0;
        }
        
        OnDamage?.Invoke(this,EventArgs.Empty);

        if(health==0)
        {
            Die();
        }
    }

    public void CureHealth(int cureHealth)
    {
        health += cureHealth;
        OnDamage?.Invoke(this, EventArgs.Empty);
        if (health>=maxHealth)
        {
            health = maxHealth;
        }
    }

    private void Die()
    {
        
        OnDie?.Invoke(this,EventArgs.Empty);
    }

    public float GetHealthNormalized()
    {
        
        return (float)health / maxHealth;
    }

    public int GetHealth()
    {
        return health;
    }

}
