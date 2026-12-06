using UnityEngine;

public class TankEnemy : Enemy
{
    [SerializeField] private int gemDropCount = 5;

    protected override void Move()
    {
        Vector2 dir = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    // ตัวใหญ่ดรอปเจมหลายเม็ด
    protected override void DropLoot()
    {
        if (gemPrefab == null) return;
        for (int i = 0; i < gemDropCount; i++)
        {
            Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle * 0.6f;
            Instantiate(gemPrefab, pos, Quaternion.identity);
        }
    }

    // ตายแล้วระเบิดใหญ่กว่าและกล้องสั่น
    protected override void SpawnDeathEffect()
    {
        Effects.Burst(transform.position, deathColor, 28, 6f, 0.22f);
        CameraShake.Shake(0.2f, 0.25f);
    }
}
