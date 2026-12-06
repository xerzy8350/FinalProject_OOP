using UnityEngine;

// จุดกลางสำหรับเอฟเฟกต์ภาพ: อนุภาคแตกกระจาย และตัวเลขดาเมจ
public class Effects : MonoBehaviour
{
    public static Effects Instance { get; private set; }

    [SerializeField] private ParticleSystem burstSystem;
    [SerializeField] private DamageNumber damageNumberPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public static void Burst(Vector3 position, Color color, int count, float speed = 4f, float size = 0.15f)
    {
        if (Instance == null || Instance.burstSystem == null) return;

        var emit = new ParticleSystem.EmitParams();
        for (int i = 0; i < count; i++)
        {
            emit.position = position;
            emit.velocity = Random.insideUnitCircle.normalized * Random.Range(speed * 0.4f, speed);
            emit.startColor = Color.Lerp(color, Color.white, Random.Range(0f, 0.35f));
            emit.startSize = Random.Range(size * 0.6f, size * 1.3f);
            emit.startLifetime = Random.Range(0.3f, 0.6f);
            Instance.burstSystem.Emit(emit, 1);
        }
    }

    public static void DamageNumber(Vector3 position, int amount, Color color)
    {
        if (Instance == null || Instance.damageNumberPrefab == null) return;

        Vector3 pos = position + new Vector3(Random.Range(-0.25f, 0.25f), 0.5f, 0f);
        DamageNumber number = Instantiate(Instance.damageNumberPrefab, pos, Quaternion.identity);
        number.Init(amount, color);
    }
}
