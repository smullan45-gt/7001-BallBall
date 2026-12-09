using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : SuperSpawner
{
    public GameObject enemyPrefab;

    [field: SerializeField] private float startup {get; set;}
    [field: SerializeField] private float interval {get; set;}

    void Start()
    {
        FindSpawners();

        StartInvoke("SpawnEnemies", startup, interval);
    }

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
