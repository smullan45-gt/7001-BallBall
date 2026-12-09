using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;
    public bool isGameOver;
    
    private void Awake()
    {
        Instance = this;
        isGameOver = false;
    }

    // Update is called once per frame
    public void GameOver()
    {
        if(isGameOver == false) //when gameover is called - turn off all spawners, kill all enemies
        {
            isGameOver = true;

            ShutUpInvokers();
            DestroySpawnedObjects();
            UIManager.Instance.SetGameOverScreen();
        }
    }

    void ShutUpInvokers()
    {
        gameObject.GetComponent<EnemySpawner>().GameOver();
        gameObject.GetComponent<PowerupSpawner>().GameOver();
    }

    void DestroySpawnedObjects()
    {
        GameObject[] destroyList = GameObject.FindGameObjectsWithTag("Enemy");

        foreach(GameObject enemy in destroyList)
        {
            Destroy(enemy);
        }
    }
}
