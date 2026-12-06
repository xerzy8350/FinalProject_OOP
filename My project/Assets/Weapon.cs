using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] private string weaponName = "Weapon";
    [SerializeField] protected int damage = 1;
    [SerializeField] protected float cooldown = 1f;
    [SerializeField] private int maxLevel = 5;

    protected int level = 1;
    private float timer;

    public string WeaponName => weaponName;
    public int Level => level;
    public bool IsOwned => enabled;   // ติ๊กคอมโพเนนต์ = มีอาวุธนี้แล้ว
    public bool IsMaxed => IsOwned && level >= maxLevel;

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

    public void Unlock()
    {
        enabled = true;
    }

    public virtual void LevelUp()
    {
        if (level >= maxLevel) return;
        level++;
        damage++;
    }

    public string GetUpgradeText()
    {
        return IsOwned ? $"{weaponName}\nLv {level} → {level + 1}" : $"{weaponName}\nNEW!";
    }
}