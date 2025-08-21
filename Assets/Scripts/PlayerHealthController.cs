using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using FMODUnity; 

public class PlayerHealthController : MonoBehaviour
{
    [Range(0, 100)]
    public float currentHealth = 100f;

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0f) currentHealth = 0f;



        if (currentHealth <= 0f) Die();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > 100f) currentHealth = 100f;
        

    }

    private void Die()
    {
        GameManager.Instance.EndGame();
        Destroy(gameObject);
    }
}