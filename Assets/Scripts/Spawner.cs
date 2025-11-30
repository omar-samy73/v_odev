using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs; 
    public float spawnTime = 2f;  


    public Transform[] spawnPoints;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 0f, spawnTime);
    }

    void SpawnEnemy()
    {
      
        int randomIndex = Random.Range(0, spawnPoints.Length);

       
        Transform randomPoint = spawnPoints[randomIndex];


        int randomEnemyIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject prefabToSpawn = enemyPrefabs[randomEnemyIndex];

        Instantiate(prefabToSpawn, randomPoint.position, Quaternion.identity);
    }
}