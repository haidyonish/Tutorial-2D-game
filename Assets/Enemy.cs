using UnityEngine;
using UnityEngine.Windows;

public class Enemy : Entity
{
    private bool isPlayerInRadiusAttack;

    [Header("Movement details")]
    [SerializeField] protected float moveSpeed = 3.0f;

    protected override void Update()
    {
        base.Update();
        HandleAttack();
    }

    protected override void HandleMovement()
    {
        if (canMove)
            rigitbody.linearVelocity = new Vector2(facingDir * moveSpeed, rigitbody.linearVelocityY);
        else
            rigitbody.linearVelocity = new Vector2(0, rigitbody.linearVelocityY);
    }

    protected override void HandleCollision()
    {
        base.HandleCollision();
        isPlayerInRadiusAttack = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIsTarget);
    }

    protected override void HandleAttack()
    {
        if (isPlayerInRadiusAttack)
        {
            animator.SetTrigger("attack");
            Debug.Log("Atack");
        }
    }
}
