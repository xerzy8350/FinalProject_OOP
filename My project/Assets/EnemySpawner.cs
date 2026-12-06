using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    private class SpawnEntry
    {
        public Enemy prefab;
        public float unlockTime;   // วินาทีที่เริ่มเกิดได้
    }

    [SerializeField] private List<SpawnEntry> spawnTable;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private float startInterval = 1.5f;
    [SerializeField] private float minInterval = 0.2f;
    [SerializeField] private float rampTime = 300f;

    private float timer;
    private float elapsed;

    private void Update()
    {
        if (player == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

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
        List<Enemy> available = new List<Enemy>();
        foreach (SpawnEntry entry in spawnTable)
            if (elapsed >= entry.unlockTime) available.Add(entry.prefab);

        if (available.Count == 0) return;

        Enemy prefab = available[Random.Range(0, available.Count)];
        Vector2 pos = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnRadius;
        Instantiate(prefab, pos, Quaternion.identity);
    }
}