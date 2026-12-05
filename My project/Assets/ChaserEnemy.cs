using UnityEngine;

public class ChaserEnemy : Enemy
{
    protected override void Move()
    {
        transform.position = Vector2.MoveTowards(
            transform.position, target.position, speed * Time.deltaTime);
    }
}