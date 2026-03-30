using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerUp;
    public int enemyCount;
    public int waveNumber = 1;
    private float spawnRange = 9;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(waveNumber);
        SpawnPowerUp();
    }

    // Update is called once per frame
    void Update()
    {
        SpawnWave();
    }

    private void SpawnWave()
    {
        enemyCount = FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;

        if (enemyCount == 0)
        {
            waveNumber++;
            SpawnEnemyWave(waveNumber);
            SpawnPowerUp();
        }
    }

    private void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Vector3 spawnPosition = GenerateSpawnPosition();
            Instantiate(enemyPrefab, spawnPosition, enemyPrefab.transform.rotation);
        }
    }

    private void SpawnPowerUp()
    {
        Vector3 spawnPosition = GenerateSpawnPosition();
        Instantiate(powerUp, spawnPosition, powerUp.transform.rotation);
    }

    private Vector3 GenerateSpawnPosition()
    {
        float randomPositionX = Random.Range(-spawnRange, spawnRange);
        float randomPositionZ = Random.Range(-spawnRange, spawnRange);


        return new Vector3(randomPositionX, 0, randomPositionZ);
    }
}
