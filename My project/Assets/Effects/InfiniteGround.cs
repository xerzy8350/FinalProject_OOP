using UnityEngine;

// พื้นไม่มีที่สิ้นสุด: แผ่นพื้นเลื่อนตามผู้เล่นตลอด แล้วเลื่อนลาย texture สวนทาง
// ลายพื้นจึงติดอยู่กับโลกเสมอ ไม่กระโดดหรือวาร์ป
[RequireComponent(typeof(MeshRenderer))]
public class InfiniteGround : MonoBehaviour
{
    [SerializeField] private Transform player;
    [Tooltip("ขนาดของลายพื้น 1 แผ่น ในหน่วยโลก (128px / 16 PPU = 8)")]
    [SerializeField] private float tileSize = 8f;

    private Material material;

    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 p = player.position;
        transform.position = new Vector3(p.x, p.y, transform.position.z);

        Vector3 size = transform.localScale;
        material.mainTextureScale = new Vector2(size.x / tileSize, size.y / tileSize);
        material.mainTextureOffset = new Vector2(
            (p.x - size.x * 0.5f) / tileSize,
            (p.y - size.y * 0.5f) / tileSize);
    }
}
