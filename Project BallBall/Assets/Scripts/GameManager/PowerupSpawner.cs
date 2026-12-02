using UnityEngine;

public class PowerupSpawner : SuperSpawner
{

    public GameObject[] powerupList;

    [field: SerializeField] private float startup {get; set;}
    [field: SerializeField] private float interval {get; set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindSpawners();
        StartInvoke("SpawnPowerups", startup, interval);
    }

    void SpawnPowerups()
    {
        Spawner randomSpawner = FindRandomSpawner();

        if (randomSpawner.GetHasPowerup() == false)
        {
            int randomPowerup = (int)Random.Range(0.0f, powerupList.Length);
            randomSpawner.SpawnPowerup(powerupList[randomPowerup]);
        }
    }

    public void GameOver()
    {
        CancelSpawnInvoke("SpawnPowerups");
    }
}
