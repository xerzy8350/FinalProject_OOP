using UnityEngine;

public class ChaserEnemy : Enemy
{
    protected override void Move()
    {
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = dir * speed;
    }
}