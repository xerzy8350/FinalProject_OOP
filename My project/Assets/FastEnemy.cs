using UnityEngine;

public class FastEnemy : Enemy
{
    [SerializeField] private float zigzagAmount = 2f;
    [SerializeField] private float zigzagSpeed = 6f;

    protected override void Move()
    {
        Vector2 toPlayer = ((Vector2)target.position - rb.position).normalized;
        Vector2 side = new Vector2(-toPlayer.y, toPlayer.x);
        float wave = Mathf.Sin(Time.time * zigzagSpeed) * zigzagAmount;

        rb.linearVelocity = toPlayer * speed + side * wave;
    }
}