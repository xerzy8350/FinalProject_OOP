using UnityEngine;

public class TankEnemy : Enemy
{
    [SerializeField] private int gemDropCount = 5;

    protected override void Move()
    {
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    protected override void Die()
    {
        if (gemPrefab != null)
        {
            for (int i = 0; i < gemDropCount; i++)
            {
                Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle * 0.6f;
                Instantiate(gemPrefab, pos, Quaternion.identity);
            }
        }
        Destroy(gameObject);
    }
}