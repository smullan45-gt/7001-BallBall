using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : SuperSpawner
{
    public GameObject enemyPrefab;

    [field: SerializeField] private float startup {get; set;}
    [field: SerializeField] private float interval {get; set;}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindSpawners();

        StartInvoke("SpawnEnemies", startup, interval);
    }

    // Update is called once per frame
    void SpawnEnemies()
    {
        Spawner randomSpawner = FindRandomSpawner();

        int powerupRoll = (int)Random.Range(0.0f, 10.0f);

        randomSpawner.SpawnEnemy(enemyPrefab);
    }

    public void GameOver()
    {
        CancelSpawnInvoke("SpawnEnemies");
    }
}
