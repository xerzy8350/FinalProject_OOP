using UnityEngine;

// สั่นกล้องเมื่อผู้เล่นโดนตีหรือศัตรูใหญ่ตาย
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 basePos;
    private float timer;
    private float duration;
    private float magnitude;

    private void Awake()
    {
        Instance = this;
        basePos = transform.localPosition;
    }

    public static void Shake(float magnitude, float duration)
    {
        if (Instance == null) return;
        if (Instance.timer > 0f && magnitude < Instance.magnitude * (Instance.timer / Instance.duration)) return;
        Instance.magnitude = magnitude;
        Instance.duration = duration;
        Instance.timer = duration;
    }

    private void LateUpdate()
    {
        if (timer > 0f)
        {
            timer -= Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(timer / duration);
            transform.localPosition = basePos + (Vector3)(Random.insideUnitCircle * magnitude * k);
        }
        else
        {
            transform.localPosition = basePos;
        }
    }
}
