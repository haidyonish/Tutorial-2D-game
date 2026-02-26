using UnityEngine;

public class Player : Entity
{
    private bool canJump = true;
    private float XInput;

    [Header("Movement details")]
    [SerializeField] protected float moveSpeed = 8.0f;
    [SerializeField] private float jumpHeight = 12.0f;



    protected override void Update()
    {
        base.Update();
        HandleInput();
    }

    public override void SetMovementEnabled(bool enabled)
    {
        base.SetMovementEnabled(enabled);
        canJump = enabled;
    }

    protected override void HandleMovement()
    {
        if (canMove)
            rigitbody.linearVelocity = new Vector2(XInput * moveSpeed, rigitbody.linearVelocityY);
        else
            rigitbody.linearVelocity = new Vector2(0, rigitbody.linearVelocityY);
    }

    private void HandleInput()
    {
        XInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
            TryToJump();
        if (Input.GetKeyDown(KeyCode.Mouse0))
            HandleAttack();
    }

    private void TryToJump()
    {
        if (isOnGround && canJump)
            rigitbody.linearVelocity = new Vector2(rigitbody.linearVelocityX, jumpHeight);
    }
}
