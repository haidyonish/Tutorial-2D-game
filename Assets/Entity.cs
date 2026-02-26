using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Animator animator;
    protected Rigidbody2D rigitbody;
    protected Collider2D col;
    protected SpriteRenderer spriteRenderer;

    [Header("Health")]
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int curentHealth = 1;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = .1f;
    private Coroutine damageFeedbackCoroutine;

    [Header("Attack")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;

    protected float facingDir = 1;
    protected bool canMove = true;
    protected bool isFacingRight = true;

    [Header("Collision details")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private LayerMask whatIsGround;
    protected bool isOnGround;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigitbody = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        curentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        HandleCollision();
        HandleMovement();
        HandleAnimator();
        HandleFlip();
    }

    public void DamageTargets()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsTarget);

        foreach (Collider2D collider in colliders)
        {
            collider.GetComponent<Entity>().TakeDamage();
        }
    }

    private void TakeDamage()
    {
        curentHealth -= 1;
        PlayDamageFeedback();

        if (curentHealth <= 0)
        {
            Die();
        }
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
            StopCoroutine(damageFeedbackCoroutine);
        StartCoroutine(DamageFeedbackCoroutine());
    }

    private IEnumerator DamageFeedbackCoroutine()
    {
        Material originalMaterial = spriteRenderer.material;
        spriteRenderer.material = damageMaterial;

        yield return new WaitForSeconds(damageFeedbackDuration);

        spriteRenderer.material = originalMaterial;
    }

    private void Die()
    {
        animator.enabled = false;
        col.enabled = false;

        rigitbody.gravityScale = 12;
        rigitbody.linearVelocityY = 15;
    }

    public virtual void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;
    }
    protected virtual void HandleCollision()
    {
        isOnGround = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    protected virtual void HandleMovement()
    {
    }

    protected virtual void HandleAttack()
    {
        if (isOnGround)
            animator.SetTrigger("attack");
    }




    protected void HandleAnimator()
    {
        animator.SetBool("isOnGround", isOnGround);
        animator.SetFloat("xVelocity", rigitbody.linearVelocityX);
        animator.SetFloat("yVelocity", rigitbody.linearVelocityY);
    }

    protected virtual void HandleFlip()
    {
        if ((rigitbody.linearVelocityX > 0) && !isFacingRight)
            Flip();
        else if ((rigitbody.linearVelocityX < 0) && isFacingRight)
            Flip();
    }

    protected virtual void Flip()
    {
        transform.Rotate(0, 180, 0);
        isFacingRight = !isFacingRight;
        facingDir *= -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
