using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffSpawner : MonoBehaviour
{
    public GameObject[] buffPrefabs;
    public float spawnInterval = 10f;
    
    public Transform spawnAreaMin;
    public Transform spawnAreaMax;

    void Start()
    {
        StartCoroutine(SpawnBuffs());
    }

    private IEnumerator SpawnBuffs()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (buffPrefabs != null && buffPrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, buffPrefabs.Length);
                GameObject buffToSpawn = buffPrefabs[randomIndex];

                float randomX = Random.Range(spawnAreaMin.position.x, spawnAreaMax.position.x);
                float randomY = Random.Range(spawnAreaMin.position.y, spawnAreaMax.position.y);
                Vector3 spawnPosition = new Vector3(randomX, randomY, 0);

                Instantiate(buffToSpawn, spawnPosition, Quaternion.identity);

                Debug.Log($"Spawned a {buffToSpawn.name} at {spawnPosition}");
            }
            else
            {
                Debug.LogWarning("BuffSpawner: buffPrefabs array is empty. Nothing to spawn.");
            }
        }
    }
}
