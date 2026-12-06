using System.Text;
using UnityEngine;

public class Nova : Weapon
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int bulletCount = 6;
    [SerializeField] private int bulletsPerLevel = 2;

    protected override void Attack()
    {
        float step = 360f / bulletCount;
        float offset = Random.Range(0f, step);

        for (int i = 0; i < bulletCount; i++)
        {
            Bullet b = Instantiate(bulletPrefab, transform.position,
                                   Quaternion.Euler(0, 0, offset + step * i));
            b.Init(damage);
        }
        SoundManager.Play(Sfx.Nova);
    }

    public override void LevelUp()
    {
        base.LevelUp();
        bulletCount += bulletsPerLevel;
    }

    protected override void AppendCurrentStats(StringBuilder sb)
    {
        base.AppendCurrentStats(sb);
        AddStat(sb, "Bullets", bulletCount.ToString());
    }

    protected override void AppendUpgradeStats(StringBuilder sb)
    {
        base.AppendUpgradeStats(sb);
        AddChange(sb, "Bullets", bulletCount.ToString(), (bulletCount + bulletsPerLevel).ToString());
    }
}
