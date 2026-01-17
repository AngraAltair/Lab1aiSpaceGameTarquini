using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public int asteroidCount = 10;
    public float spawnAreaX = -4f;
    public float spawnAreaY = 4f;
    public float spawnAreaZ = 4f;
    public float spawnDelay = 0.5f;

    private int spawnedCount = 0;
    private float spawnTimer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnedCount < asteroidCount)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnDelay)
            {
                SpawnAsteroid();
                spawnTimer = 0f;
            }
        }
    }

    void SpawnAsteroid()
    {
        Vector3 randomPosition = new Vector3(
            Random.Range(-spawnAreaX, spawnAreaX),
            Random.Range(-spawnAreaY, spawnAreaY),
            Random.Range(-spawnAreaZ, spawnAreaZ)
        );

        Quaternion randomRotation = Random.rotation;

        Instantiate(asteroidPrefab, transform.position + randomPosition, randomRotation);
        spawnedCount++;
    }
}
