using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected int damage = 1;
    [SerializeField] protected float cooldown = 1f;

    protected int level = 1;
    private float timer;

    public int Level => level;

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Attack();
            timer = cooldown;
        }
    }

    // อาวุธแต่ละชนิดโจมตีไม่เหมือนกัน (Polymorphism)
    protected abstract void Attack();

    public virtual void LevelUp()
    {
        level++;
        damage++;
    }
}