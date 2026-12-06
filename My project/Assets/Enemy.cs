using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class Enemy : MonoBehaviour, IDamageable
{
    // รายชื่อศัตรูที่ยังมีชีวิตทั้งหมด ให้อาวุธใช้หาเป้าหมาย (Data Structure: List)
    public static readonly List<Enemy> Active = new List<Enemy>();

    [SerializeField] protected int maxHp = 3;
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected int contactDamage = 1;
    [SerializeField] protected ExperienceGem gemPrefab;

    [Header("Visuals")]
    [SerializeField] protected SpriteRenderer body;
    [SerializeField] protected Color deathColor = Color.red;
    [SerializeField] protected float knockbackForce = 4f;

    protected int currentHp;
    protected Transform target;
    protected Rigidbody2D rb;
    protected HitFlash hitFlash;

    private float knockbackTimer;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hitFlash = GetComponent<HitFlash>();
    }

    protected virtual void OnEnable()  { Active.Add(this); }
    protected virtual void OnDisable() { Active.Remove(this); }

    protected virtual void Start()
    {
        currentHp = maxHp;
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) target = player.transform;
    }

    private void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        if (target != null) Move();
        else rb.linearVelocity = Vector2.zero;

        // หันหน้าไปทางที่เดิน
        if (body != null && Mathf.Abs(rb.linearVelocity.x) > 0.05f)
            body.flipX = rb.linearVelocity.x < 0f;
    }

    // คลาสลูกต้องเขียนวิธีเคลื่อนที่ของตัวเอง (Polymorphism)
    protected abstract void Move();

    public void TakeDamage(int amount)
    {
        if (currentHp <= 0) return;
        currentHp -= amount;

        if (hitFlash != null) hitFlash.Flash();
        Effects.DamageNumber(transform.position, amount, Color.white);
        SoundManager.Play(Sfx.Hit);
        ApplyKnockback();

        if (currentHp <= 0) Die();
    }

    private void ApplyKnockback()
    {
        if (target == null || knockbackForce <= 0f) return;
        Vector2 away = (rb.position - (Vector2)target.position).normalized;
        rb.linearVelocity = away * knockbackForce;
        knockbackTimer = 0.08f;
    }

    // Template Method: ลำดับการตายเหมือนกันทุกตัว แต่คลาสลูกเปลี่ยนรายละเอียดได้
    protected virtual void Die()
    {
        DropLoot();
        SpawnDeathEffect();
        Destroy(gameObject);
    }

    protected virtual void DropLoot()
    {
        if (gemPrefab != null)
            Instantiate(gemPrefab, transform.position, Quaternion.identity);
    }

    protected virtual void SpawnDeathEffect()
    {
        Effects.Burst(transform.position, deathColor, 10);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerHealth player))
            player.TakeDamage(contactDamage);
    }
}
