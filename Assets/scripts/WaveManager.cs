using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;
    public UpgradeManager upgradeManager;

    [Header("Enemy Prefabs")]
    public GameObject basicEnemy;
    public GameObject shooterEnemy;
    public GameObject chargerEnemy;

    [Header("Wave Settings")]
    public int currentWave = 0;
    public int totalWaves = 12;
    
    private int _enemiesToSpawn;
    private int _enemiesRemaining;
    private bool _isWaveActive = false;

    [Header("UI")]
    public TextMeshProUGUI waveText;
    public GameObject upgradePanel; // Placeholder for your 1-of-3 menu
    [Header("Difficulty Scaling")]
    public float healthBonusPerWave = 0.5f;

    void Awake() { Instance = this; }

    void Start()
    {
        StartCoroutine(GameLoop());
    }

    // The master loop that controls the whole game flow
    IEnumerator GameLoop()
    {
        while (currentWave < totalWaves)
        {
            // 1. Prepare Wave
            currentWave++;
            _enemiesToSpawn = 3 + (currentWave * 2);
            _enemiesRemaining = _enemiesToSpawn;
            
            waveText.text = "WAVE " + currentWave;
            
            // Refill energy at start of wave
            FindObjectOfType<EnergySystem>().RefillEnergy();

            yield return new WaitForSeconds(2f); // Countdown/Breath time

            // 2. Spawn Wave
            _isWaveActive = true;
            yield return StartCoroutine(SpawnRoutine());

            // 3. WAIT until all enemies are dead
            // This is the "Independent" part: the code pauses here 
            // until the EnemyDied() function brings the count to 0.
            while (_enemiesRemaining > 0)
            {
                yield return null; // Wait for next frame and check again
            }

            // 4. Wave Cleared!
            _isWaveActive = false;
            Debug.Log("Wave " + currentWave + " Complete!");

            // 5. Upgrade Phase (Wait for user to pick 1 of 3)
            yield return StartCoroutine(UpgradePhaseRoutine());
        }

        // Final Elite Wave or End Game
        GameManager.Instance.EndGame();
    }

    IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < _enemiesToSpawn; i++)
        {
            SpawnRandomEnemy();
            // Scaling: Spawn delay gets shorter as waves go up
            float delay = Mathf.Max(0.4f, 1.5f - (currentWave * 0.1f));
            yield return new WaitForSeconds(delay);
        }
    }


    IEnumerator UpgradePhaseRoutine()
    {
        Debug.Log("Waiting for Player to pick an upgrade...");
    
        // Show the menu
        upgradeManager.PresentUpgrades();

        // Wait until the menu is closed
        while (upgradeManager.gameObject.activeSelf)
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
    }

    void SpawnRandomEnemy()
    {
        List<GameObject> pool = new List<GameObject> { basicEnemy };
        if (currentWave >= 2) pool.Add(shooterEnemy);
        if (currentWave >= 4) pool.Add(chargerEnemy);

        GameObject selection = pool[Random.Range(0, pool.Count)];
    
        Vector2 spawnPos = Random.insideUnitCircle.normalized * 15f;
    
        // 1. Instantiate the enemy
        GameObject newEnemy = Instantiate(selection, spawnPos, Quaternion.identity);
    
        // 2. Get the Enemy component and scale health
        Enemy enemyScript = newEnemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            // Formula: Base Health + (Bonus * (Current Wave - 1))
            // Wave 1: 3 + (0.5 * 0) = 3 HP
            // Wave 5: 3 + (0.5 * 4) = 5 HP
            // Wave 10: 3 + (0.5 * 9) = 7.5 HP
            float extraHealth = healthBonusPerWave * (currentWave - 1);
            enemyScript.health += extraHealth;
        
            Debug.Log(newEnemy.name + " spawned with " + enemyScript.health + " HP.");
        }
    }

    public void EnemyDied()
    {
        _enemiesRemaining--;
        Debug.Log("Enemies left: " + _enemiesRemaining);
    }

}