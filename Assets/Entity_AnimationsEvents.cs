using UnityEngine;

public class Entity_AnimationsEvents : MonoBehaviour
{
    Entity entity;
    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }


    private void Attack() => entity.DamageTargets();
    private void DisableMovementAndJump() => entity.SetMovementEnabled(false);
    private void EnableMovementAndJump() => entity.SetMovementEnabled(true);
}
