using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public TextMeshProUGUI waveText;

    private int waveNumber = 1;
    private int enemiesPerWave = 3;
    private float enemySpeed = 2.5f;
    private int enemiesRemaining;

    void Start()
    {
        StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {

        UpdateWaveUI();
        enemiesRemaining = enemiesPerWave;


        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f);
        }


        while (enemiesRemaining > 0)
        {
            yield return null;
        }


        PrepareNextWave();
        StartCoroutine(SpawnWave());
    }

    void SpawnEnemy()
    {

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);


        newEnemy.GetComponent<EnemyAI>().moveSpeed = enemySpeed;
    }

    public void OnEnemyKilled()
    {
        enemiesRemaining--;
    }

    void PrepareNextWave()
    {
        waveNumber++;
        enemiesPerWave += 2;
        enemySpeed += 0.2f;
    }

    void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "Wave: " + waveNumber;
        }
    }
}