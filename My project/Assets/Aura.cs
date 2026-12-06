using System.Text;
using UnityEngine;

public class Aura : Weapon
{
    [SerializeField] private float radius = 1.5f;
    [SerializeField] private float radiusPerLevel = 0.3f;
    [SerializeField] private Transform visual;

    // Awake ทำงานแม้คอมโพเนนต์ถูกปิดอยู่ จึงซ่อนวงออร่าไว้ก่อนที่จะได้อาวุธนี้
    private void Awake()
    {
        if (visual != null && !enabled) visual.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (visual != null)
        {
            visual.gameObject.SetActive(true);
            UpdateVisual();
        }
    }

    private void OnDisable()
    {
        if (visual != null) visual.gameObject.SetActive(false);
    }

    protected override void Attack()
    {
        for (int i = Enemy.Active.Count - 1; i >= 0; i--)
        {
            Enemy e = Enemy.Active[i];
            if (Vector2.Distance(e.transform.position, transform.position) <= radius)
                e.TakeDamage(damage);
        }
    }

    public override void LevelUp()
    {
        base.LevelUp();
        radius += radiusPerLevel;
        UpdateVisual();
    }

    protected override void AppendCurrentStats(StringBuilder sb)
    {
        base.AppendCurrentStats(sb);
        AddStat(sb, "Range", $"{radius:0.#}");
    }

    protected override void AppendUpgradeStats(StringBuilder sb)
    {
        base.AppendUpgradeStats(sb);
        AddChange(sb, "Range", $"{radius:0.#}", $"{radius + radiusPerLevel:0.#}");
    }

    private void UpdateVisual()
    {
        if (visual != null) visual.localScale = Vector3.one * radius * 2f;
    }
}