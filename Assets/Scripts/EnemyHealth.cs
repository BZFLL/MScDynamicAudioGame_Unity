using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int scoreValue = 75;


    public void TakeDamage(int damage)
    {
        Die();
    }

    void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }


        FindObjectOfType<EnemySpawner>().OnEnemyKilled();


        Destroy(gameObject);
    }
}
