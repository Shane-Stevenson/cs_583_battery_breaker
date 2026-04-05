using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject basicEnemyPrefab;
    public GameObject shooterEnemyPrefab;
    public GameObject chargerEnemyPrefab;

    [Header("Spawn Settings")]
    public float spawnRate = 3f;
    public float spawnDistance = 12f; // Distance from center to spawn
    private float _nextSpawnTime;

    void Update()
    {
        // --- 1. MANUAL TESTING (Press keys to spawn) ---
        // if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnEnemy(basicEnemyPrefab);
        // if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnEnemy(shooterEnemyPrefab);
        // if (Input.GetKeyDown(KeyCode.Alpha3)) SpawnEnemy(chargerEnemyPrefab);

        // --- 2. AUTOMATIC SPAWNING (Random types) ---
        if (Time.time >= _nextSpawnTime)
        {
            SpawnRandomEnemy();
            _nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnRandomEnemy()
    {
        // Pick a random number between 0 and 2
        int roll = Random.Range(0, 3);
        
        if (roll == 0) SpawnEnemy(basicEnemyPrefab);
        else if (roll == 1) SpawnEnemy(shooterEnemyPrefab);
        else SpawnEnemy(chargerEnemyPrefab);
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null) return;

        // Get a random direction and multiply by distance
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = randomDir * spawnDistance;

        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
}