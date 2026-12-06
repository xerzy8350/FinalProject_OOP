using UnityEngine;

// ทำให้สไปรต์กระพริบเป็นสีทึบชั่วครู่เมื่อโดนโจมตี (ใช้คู่กับ shader Custom/SpriteFlash)
public class HitFlash : MonoBehaviour
{
    private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");
    private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");

    [SerializeField] private SpriteRenderer target;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float duration = 0.1f;

    private MaterialPropertyBlock block;
    private Color currentColor;
    private float timer;

    private void Awake()
    {
        if (target == null) target = GetComponentInChildren<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash() => Flash(flashColor);

    public void Flash(Color color)
    {
        currentColor = color;
        timer = duration;
        Apply(1f);
    }

    private void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.unscaledDeltaTime;
        Apply(Mathf.Clamp01(timer / duration));
    }

    private void Apply(float amount)
    {
        if (target == null) return;
        target.GetPropertyBlock(block);
        block.SetFloat(FlashAmountId, amount);
        block.SetColor(FlashColorId, currentColor);
        target.SetPropertyBlock(block);
    }
}
