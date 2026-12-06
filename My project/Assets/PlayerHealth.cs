using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHp = 10;
    [SerializeField] private float invincibleTime = 0.5f;
    [SerializeField] private SpriteRenderer body;

    private int currentHp;
    private float invincibleTimer;
    private HitFlash hitFlash;

    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;

    private void Awake()
    {
        currentHp = maxHp;
        hitFlash = GetComponent<HitFlash>();
    }

    private void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
            // กระพริบระหว่างอมตะ
            if (body != null) body.enabled = invincibleTimer <= 0f || Mathf.Repeat(invincibleTimer, 0.12f) > 0.05f;
        }
    }

    public void TakeDamage(int amount)
    {
        if (invincibleTimer > 0f || currentHp <= 0) return;

        currentHp -= amount;
        invincibleTimer = invincibleTime;

        if (hitFlash != null) hitFlash.Flash();
        CameraShake.Shake(0.15f, 0.2f);
        SoundManager.Play(Sfx.Hurt);
        Effects.DamageNumber(transform.position, amount, new Color(1f, 0.35f, 0.35f));

        if (currentHp <= 0) Die();
    }

    private void Die()
    {
        if (body != null) body.enabled = true;
        Effects.Burst(transform.position, new Color(0.36f, 0.43f, 0.88f), 30, 5f, 0.2f);
        GameManager.Instance.GameOver();
    }
}
