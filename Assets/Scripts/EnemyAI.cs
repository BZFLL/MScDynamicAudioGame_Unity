using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float damageAmount = 5f;
    public float damageInterval = 1.0f;

    private Transform playerTransform;
    private bool canDealDamage = true;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    void Update()
    {
        if (playerTransform != null)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            GetComponent<Rigidbody2D>().velocity = direction * moveSpeed;
        }
        else
        {
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }


    void OnCollisionStay2D(Collision2D collision)
    {

        if (canDealDamage && collision.gameObject.CompareTag("Player"))
        {
            PlayerHealthController playerHealth = collision.gameObject.GetComponent<PlayerHealthController>();
            if (playerHealth != null)
            {

                playerHealth.TakeDamage(damageAmount);

                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    Vector2 knockbackDirection = (playerRb.transform.position - transform.position).normalized;
                    playerRb.AddForce(knockbackDirection * 5f, ForceMode2D.Impulse);
                }


                StartCoroutine(DamageCooldown());
            }
        }
    }


    private System.Collections.IEnumerator DamageCooldown()
    {
        canDealDamage = false;
        yield return new WaitForSeconds(damageInterval);
        canDealDamage = true;
    }
}
