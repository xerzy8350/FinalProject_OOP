using UnityEngine;
using UnityEngine.EventSystems;

// แอนิเมชันการ์ดอัปเกรด: ชี้แล้วขยายแบบเด้งนิด ๆ ไอคอนโยกเบา ๆ กดแล้วยุบลง
// ใช้ unscaledDeltaTime เพราะตอนเลือกการ์ดเกมหยุดอยู่ (timeScale = 0)
public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                         IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.96f;
    [Tooltip("ความแข็งของสปริง ยิ่งมากยิ่งเร็ว")]
    [SerializeField] private float stiffness = 260f;
    [Tooltip("แรงหน่วง ยิ่งน้อยยิ่งเด้ง")]
    [SerializeField] private float damping = 20f;

    [Header("Icon")]
    [SerializeField] private RectTransform icon;
    [SerializeField] private float iconTilt = 6f;
    [SerializeField] private float iconExtraScale = 0.08f;

    [SerializeField] private bool playHoverSound = true;

    private float scale = 1f;
    private float velocity;
    private float hoverAmount;
    private bool hovered;
    private bool pressed;

    private void OnEnable()
    {
        // รีเซ็ตทุกครั้งที่แผงเลเวลอัปเปิดขึ้นมาใหม่
        scale = 1f;
        velocity = 0f;
        hoverAmount = 0f;
        hovered = false;
        pressed = false;
        Apply();
    }

    public void OnPointerEnter(PointerEventData e)
    {
        hovered = true;
        if (playHoverSound) SoundManager.Play(Sfx.Click);
    }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        pressed = false;
    }

    public void OnPointerDown(PointerEventData e) => pressed = true;
    public void OnPointerUp(PointerEventData e) => pressed = false;

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        float target = pressed ? pressScale : hovered ? hoverScale : 1f;

        // สปริงแบบหน่วงไม่เต็มที่ จึงเด้งเลยเป้านิดหนึ่งแล้วกลับ ดูนุ่มนวล
        float accel = stiffness * (target - scale) - damping * velocity;
        velocity += accel * dt;
        scale += velocity * dt;

        hoverAmount = Mathf.MoveTowards(hoverAmount, hovered ? 1f : 0f, dt * 6f);
        Apply();
    }

    private void Apply()
    {
        transform.localScale = new Vector3(scale, scale, 1f);

        if (icon != null)
        {
            float t = Time.unscaledTime;
            float ease = hoverAmount * hoverAmount * (3f - 2f * hoverAmount);   // smoothstep
            icon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 4f) * iconTilt * ease);
            icon.localScale = Vector3.one * (1f + iconExtraScale * ease);
        }
    }
}
