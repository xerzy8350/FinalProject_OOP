using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHp = 10;
    [SerializeField] private float invincibleTime = 0.5f;

    private int currentHp;
    private float invincibleTimer;

    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;

    private void Awake()
    {
        currentHp = maxHp;
    }

    private void Update()
    {
        if (invincibleTimer > 0f) invincibleTimer -= Time.deltaTime;
    }

    public void TakeDamage(int amount)
    {
        if (invincibleTimer > 0f || currentHp <= 0) return;

        currentHp -= amount;
        invincibleTimer = invincibleTime;
        Debug.Log($"Player HP: {currentHp}/{maxHp}");

        if (currentHp <= 0) Die();
    }

    private void Die()
    {
        Debug.Log("Game Over");
        gameObject.SetActive(false); // เดี๋ยวค่อยทำหน้า Game Over
    }
}