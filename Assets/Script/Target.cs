using System;
using UnityEngine;

public class Health : MonoBehaviour,IDamagable
{
    public static event Action<Health> OnTargetDie; // event

    public float health = 100f;

    public void Damage(float dmg)
    {
        health -= dmg;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // Ölüm anýnda event tetiklenir
        Destroy(gameObject);
        OnTargetDie?.Invoke(this);
       
    }
}
