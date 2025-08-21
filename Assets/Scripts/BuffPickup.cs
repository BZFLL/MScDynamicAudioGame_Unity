using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BuffType { Heal, SpeedUp, SlowDown }

public class BuffPickup : MonoBehaviour
{
    public BuffType buffType;
    public float value = 20f;
    public float duration = 5f;

    public float lifeTime = 7f;

    private void Start()
    {
        StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(lifeTime);

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealthController playerHealth = other.GetComponent<PlayerHealthController>();
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();

            switch (buffType)
            {
                case BuffType.Heal:
                    if (playerHealth != null) playerHealth.Heal(value);
                    break;
                case BuffType.SpeedUp:
                    if (playerMovement != null) playerMovement.ApplySpeedBuff(1.5f, duration);
                    break;
                case BuffType.SlowDown:
                     if (playerMovement != null) playerMovement.ApplySpeedBuff(0.5f, duration);
                    break;
            }

            Destroy(gameObject);
        }
    }
}
