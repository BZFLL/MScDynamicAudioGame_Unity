using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;


    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float originalSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalSpeed = moveSpeed;
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;


    }

    void FixedUpdate()
    {
        rb.velocity = moveInput * moveSpeed;
    }


    public void ApplySpeedBuff(float speedMultiplier, float duration)
    {
        StartCoroutine(SpeedBuffCoroutine(speedMultiplier, duration));
    }

    private IEnumerator SpeedBuffCoroutine(float speedMultiplier, float duration)
    {
        moveSpeed = originalSpeed * speedMultiplier;
        Debug.Log("Speed buff applied! New speed: " + moveSpeed);

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        Debug.Log("Speed buff expired! Speed back to: " + moveSpeed);

    }
}