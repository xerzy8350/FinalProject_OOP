using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float fireRate = 0.2f;

    private float cooldown;

    private void Update()
    {
        cooldown -= Time.deltaTime;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.isPressed && cooldown <= 0f)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
            Vector2 dir = (mouseWorld - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
            cooldown = fireRate;
        }
    }
}