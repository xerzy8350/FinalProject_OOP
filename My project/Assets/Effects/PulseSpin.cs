using UnityEngine;

// หมุนช้า ๆ และกระพริบความโปร่งใส ใช้กับวงออร่า
[RequireComponent(typeof(SpriteRenderer))]
public class PulseSpin : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 30f;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.45f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.9f;

    private SpriteRenderer sr;

    private void Awake() => sr = GetComponent<SpriteRenderer>();

    private void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        Color c = sr.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
        sr.color = c;
    }
}
