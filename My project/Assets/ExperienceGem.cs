using UnityEngine;

public class ExperienceGem : MonoBehaviour
{
    [SerializeField] private int xpValue = 1;
    [SerializeField] private float magnetRange = 2.5f;
    [SerializeField] private float moveSpeed = 8f;

    private Transform player;

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        if (player == null) return;

        if (Vector2.Distance(transform.position, player.position) < magnetRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerExperience exp))
        {
            exp.AddXP(xpValue);
            Effects.Burst(transform.position, new Color(0.5f, 0.78f, 1f), 3, 2f, 0.07f);
            SoundManager.Play(Sfx.Gem);
            Destroy(gameObject);
        }
    }
}