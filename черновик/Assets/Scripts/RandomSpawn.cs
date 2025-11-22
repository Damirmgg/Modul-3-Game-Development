using Microsoft.Win32.SafeHandles;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class RandomSpawn : MonoBehaviour
{
    public GameObject[] houses;
    public List<Transform> spawnPoints;
    private void Start()
    {
        spawnPoints = new List<Transform>(spawnPoints);
        SpawnHouses();
    }
    void SpawnHouses()
    {
        for(int i =0; i< houses.Length; i++)
        {
            var spawn = Random.Range(0, spawnPoints.Count);
            Instantiate(houses[i], spawnPoints[spawn].transform.position, Quaternion.identity);
            spawnPoints.RemoveAt(spawn);
        }
    }
}
