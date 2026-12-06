using UnityEngine;

public class MagicWand : Weapon
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float range = 8f;

    protected override void Attack()
    {
        Enemy target = FindNearestEnemy();
        if (target == null) return;

        Vector2 dir = (target.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Bullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        bullet.Init(damage);
    }

    private Enemy FindNearestEnemy()
    {
        Enemy nearest = null;
        float bestDist = range * range;

        foreach (Enemy e in Enemy.Active)
        {
            float d = (e.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                nearest = e;
            }
        }
        return nearest;
    }

    public override void LevelUp()
    {
        base.LevelUp();
        cooldown = Mathf.Max(0.2f, cooldown * 0.85f); // ยิงเร็วขึ้นทุกเลเวล
    }
}