using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 1.5f;

    private float screenHalfWidthInWorldUnits;

    void Start()
    {
        // Find the half-width of the screen in world units
        float halfEnemyWidth = enemyPrefab.transform.localScale.x / 2f;
        screenHalfWidthInWorldUnits = Camera.main.aspect * Camera.main.orthographicSize - halfEnemyWidth;

        // Start spawning
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        // Random X within the screen limits
        float randomX = Random.Range(-screenHalfWidthInWorldUnits, screenHalfWidthInWorldUnits);

        // Spawn just above the top of the screen
        Vector3 spawnPos = new Vector3(randomX, Camera.main.orthographicSize + 1f, 0f);

        // Create enemy
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
