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

    protected int currentHp;
    protected Transform target;
    protected Rigidbody2D rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
        if (target != null) Move();
        else rb.linearVelocity = Vector2.zero;
    }

    // คลาสลูกต้องเขียนวิธีเคลื่อนที่ของตัวเอง (Polymorphism)
    protected abstract void Move();

    public void TakeDamage(int amount)
    {
        if (currentHp <= 0) return;
        currentHp -= amount;
        if (currentHp <= 0) Die();
    }

    protected virtual void Die()
    {
        if (gemPrefab != null)
            Instantiate(gemPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerHealth player))
            player.TakeDamage(contactDamage);
    }
}