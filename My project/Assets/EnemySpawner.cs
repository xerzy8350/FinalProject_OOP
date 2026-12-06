using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<Enemy> enemyPrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private float startInterval = 1.5f;
    [SerializeField] private float minInterval = 0.2f;
    [SerializeField] private float rampTime = 300f; // ใช้กี่วินาทีจนเกิดถี่สุด

    private float timer;
    private float elapsed;

    private void Update()
    {
        if (player == null || !player.gameObject.activeInHierarchy) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            Spawn();
            timer = Mathf.Lerp(startInterval, minInterval, elapsed / rampTime);
        }
    }

    private void Spawn()
    {
        Enemy prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        Vector2 pos = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnRadius;
        Instantiate(prefab, pos, Quaternion.identity);
    }
}