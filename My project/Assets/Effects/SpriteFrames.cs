using UnityEngine;

// แอนิเมชันแบบสลับเฟรมสไปรต์ง่าย ๆ (เช่น ค้างคาวกระพือปีก)
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrames : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 8f;

    private SpriteRenderer sr;
    private float time;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        time = Random.value;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        time += Time.deltaTime;
        sr.sprite = frames[(int)(time * fps) % frames.Length];
    }
}
