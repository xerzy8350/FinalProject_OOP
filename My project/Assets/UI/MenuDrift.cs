using UnityEngine;

// เลื่อนกล้องหน้าเมนูไปช้า ๆ ให้พื้นหลังดูมีชีวิต
public class MenuDrift : MonoBehaviour
{
    [SerializeField] private Vector2 velocity = new Vector2(0.6f, 0.25f);

    private void Update()
    {
        transform.position += (Vector3)(velocity * Time.unscaledDeltaTime);
    }
}
