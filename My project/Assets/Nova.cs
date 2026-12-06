using UnityEngine;

public class Nova : Weapon
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int bulletCount = 6;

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
    }

    public override void LevelUp()
    {
        base.LevelUp();
        bulletCount += 2;
    }
}