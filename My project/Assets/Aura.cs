using UnityEngine;

public class Aura : Weapon
{
    [SerializeField] private float radius = 1.5f;
    [SerializeField] private Transform visual;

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
        radius += 0.3f;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (visual != null) visual.localScale = Vector3.one * radius * 2f;
    }
}