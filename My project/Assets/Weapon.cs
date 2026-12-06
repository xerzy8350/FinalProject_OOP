using System.Text;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] private string weaponName = "Weapon";
    [SerializeField] private Sprite icon;
    [SerializeField] protected int damage = 1;
    [SerializeField] protected int damagePerLevel = 1;
    [SerializeField] protected float cooldown = 1f;
    [SerializeField] private int maxLevel = 5;

    protected int level = 1;
    private float timer;

    public string WeaponName => weaponName;
    public Sprite Icon => icon;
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
        damage += damagePerLevel;
    }

    // Template Method: โครงข้อความบนการ์ดเหมือนกันทุกอาวุธ
    // ส่วนรายการค่าสถานะ ให้คลาสลูก override เพิ่มของตัวเองได้
    public string GetUpgradeText()
    {
        var sb = new StringBuilder();
        sb.Append($"<color=#F2D16B>{weaponName}</color>\n");

        if (IsOwned)
        {
            sb.Append($"<size=75%>Lv {level} → {level + 1}</size>\n\n<size=60%>");
            AppendUpgradeStats(sb);
        }
        else
        {
            sb.Append("<size=75%><color=#7FE3FF>NEW!</color></size>\n\n<size=60%>");
            AppendCurrentStats(sb);
        }

        sb.Append("</size>");
        return sb.ToString();
    }

    // ค่าสถานะตอนยังไม่มีอาวุธ (การ์ด NEW!)
    protected virtual void AppendCurrentStats(StringBuilder sb)
    {
        AddStat(sb, "Damage", damage.ToString());
    }

    // ค่าที่จะเปลี่ยนเมื่ออัปเกรด เช่น Damage 2 → 3
    protected virtual void AppendUpgradeStats(StringBuilder sb)
    {
        AddChange(sb, "Damage", damage.ToString(), (damage + damagePerLevel).ToString());
    }

    protected static void AddStat(StringBuilder sb, string label, string value)
    {
        sb.Append($"<color=#B9B3D6>{label}</color>  {value}\n");
    }

    protected static void AddChange(StringBuilder sb, string label, string from, string to)
    {
        sb.Append($"<color=#B9B3D6>{label}</color>  {from} → <color=#8CFF8C>{to}</color>\n");
    }
}
