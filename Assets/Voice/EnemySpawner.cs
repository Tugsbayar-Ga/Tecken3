using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnRadius = 15f;
    public float spawnInterval = 5f;
    public int enemiesPerWave = 3;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // Check timer
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        // Spawn enemies
        for (int i = 0; i < enemiesPerWave; i++)
        {
            // Random position 
            float angle = Random.Range(0f, 360f);
            float x = player.position.x + Mathf.Cos(angle) * spawnRadius;
            float z = player.position.z + Mathf.Sin(angle) * spawnRadius;
            Vector3 spawnPos = new Vector3(x, player.position.y, z);

            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            Enemy e = enemy.GetComponent<Enemy>();
            if (e != null) e.player = player;
        }
    }
}