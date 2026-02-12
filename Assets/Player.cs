using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpHeight = 5.0f;
    private float XInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleInput();
        HandleMovement();
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new Vector2(XInput * moveSpeed, rb.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.Space))
            Jump();
    }

    private void HandleInput()
    {
        XInput = Input.GetAxisRaw("Horizontal");
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
    }
}
