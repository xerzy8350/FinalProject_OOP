using UnityEngine;

// ยืด-หด และเด้งขึ้นลงเบา ๆ ให้ตัวละครดูมีชีวิต ใส่ไว้ที่ลูก "Visual" ของตัวละคร
public class SquashBob : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float squash = 0.08f;
    [SerializeField] private float hop = 0f;
    [Tooltip("ถ้าติ๊ก จะขยับแรงเฉพาะตอนเคลื่อนที่ (อ่านความเร็วจาก Rigidbody2D ของพ่อ)")]
    [SerializeField] private bool onlyWhenMoving = false;
    [SerializeField, Range(0f, 1f)] private float idleAmount = 0.3f;

    private Rigidbody2D rb;
    private Vector3 baseScale;
    private Vector3 basePos;
    private float phase;
    private float amount = 1f;

    private void Awake()
    {
        rb = GetComponentInParent<Rigidbody2D>();
        baseScale = transform.localScale;
        basePos = transform.localPosition;
        phase = Random.value * 10f;
    }

    private void Update()
    {
        float targetAmount = 1f;
        if (onlyWhenMoving && rb != null)
            targetAmount = rb.linearVelocity.sqrMagnitude > 0.05f ? 1f : idleAmount;
        amount = Mathf.MoveTowards(amount, targetAmount, Time.deltaTime * 5f);

        float s = Mathf.Sin((Time.time + phase) * speed);
        transform.localScale = new Vector3(
            baseScale.x * (1f + s * squash * amount),
            baseScale.y * (1f - s * squash * amount),
            baseScale.z);
        transform.localPosition = basePos + Vector3.up * (Mathf.Abs(s) * hop * amount);
    }
}
