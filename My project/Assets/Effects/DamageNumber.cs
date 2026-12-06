using TMPro;
using UnityEngine;

// ตัวเลขดาเมจที่ลอยขึ้นแล้วจางหาย
public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
    [SerializeField] private float lifeTime = 0.6f;
    [SerializeField] private float riseSpeed = 1.5f;

    private Color baseColor;
    private float time;

    public void Init(int amount, Color color)
    {
        text.text = amount.ToString();
        baseColor = color;
        text.color = color;
    }

    private void Update()
    {
        time += Time.deltaTime;
        float k = time / lifeTime;

        transform.position += Vector3.up * riseSpeed * (1f - k) * Time.deltaTime;

        float scale = k < 0.15f ? Mathf.Lerp(0.5f, 1.25f, k / 0.15f)
                                : Mathf.Lerp(1.25f, 1f, (k - 0.15f) / 0.85f);
        transform.localScale = Vector3.one * scale;

        Color c = baseColor;
        c.a = 1f - Mathf.Clamp01((k - 0.5f) / 0.5f);
        text.color = c;

        if (time >= lifeTime) Destroy(gameObject);
    }
}
