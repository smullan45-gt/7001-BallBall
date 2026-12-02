using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SuperSpawner : MonoBehaviour
{
    private List<Spawner> spawnerList = new List<Spawner>();
    
    public void FindSpawners()
    {
        GameObject[] objectList = GameObject.FindGameObjectsWithTag("Spawner");

        foreach (GameObject gObject in objectList)
        {
            Spawner spawner = gObject.GetComponent<Spawner>();
            spawnerList.Add(spawner);
        }
    }

    public void StartInvoke(string name, float startup, float interval)
    {
        InvokeRepeating(name, startup, interval);
    }

    public Spawner FindRandomSpawner()
    {
        float listLength = spawnerList.Count;
        int randomIndex = (int)Random.Range(0.0f, listLength);
        Spawner randomSpawner = spawnerList[randomIndex];

        return randomSpawner;
    }

    public void CancelSpawnInvoke(string invokeName)
    {
        CancelInvoke(invokeName);
    }
}
