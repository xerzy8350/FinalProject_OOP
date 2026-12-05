using UnityEngine;

public abstract class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] protected int maxHp = 3;
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected int scoreValue = 10;

    protected int currentHp;
    protected Transform target;

    protected virtual void Start()
    {
        currentHp = maxHp;
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) target = player.transform;
    }

    private void Update()
    {
        if (target != null) Move();
    }

    // คลาสลูกต้องเขียนวิธีเคลื่อนที่ของตัวเอง (Polymorphism)
    protected abstract void Move();

    public void TakeDamage(int amount)
    {
        currentHp -= amount;
        if (currentHp <= 0) Die();
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}