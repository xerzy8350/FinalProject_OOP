using System.Text;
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
        SoundManager.Play(Sfx.Shoot);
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

    // ยิงเร็วขึ้นทุกเลเวล (ใช้สูตรเดียวกันทั้งตอนอัปเกรดจริงและตอนแสดงบนการ์ด)
    private float NextCooldown() => Mathf.Max(0.2f, cooldown * 0.85f);

    public override void LevelUp()
    {
        base.LevelUp();
        cooldown = NextCooldown();
    }

    protected override void AppendCurrentStats(StringBuilder sb)
    {
        base.AppendCurrentStats(sb);
        AddStat(sb, "Cooldown", $"{cooldown:0.##}s");
    }

    protected override void AppendUpgradeStats(StringBuilder sb)
    {
        base.AppendUpgradeStats(sb);
        float next = NextCooldown();
        if (next < cooldown)
            AddChange(sb, "Cooldown", $"{cooldown:0.##}s", $"{next:0.##}s");
    }
}
