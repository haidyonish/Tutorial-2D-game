using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5.0f;
    private float XInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        XInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(XInput * moveSpeed, rb.linearVelocity.y);
    }
}
