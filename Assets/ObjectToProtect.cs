using UnityEngine;

public class ObjectToProtect : Entity
{
    [Header("Extra details")]
    [SerializeField] Transform player;

    protected override void Update()
    {
        HandleFlip();
    }

    protected override void HandleFlip()
    {
        if ((player.transform.position.x > transform.position.x) && !isFacingRight)
            Flip();
        else if ((player.transform.position.x < transform.position.x) && isFacingRight)
            Flip();
    }
}
