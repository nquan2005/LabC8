using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemies;
    public float spawnTime = 3f;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnTime);
    }

    void SpawnEnemy()
    {
        int rand = Random.Range(0, enemies.Length);
        Instantiate(enemies[rand], transform.position, Quaternion.identity);
    }
}