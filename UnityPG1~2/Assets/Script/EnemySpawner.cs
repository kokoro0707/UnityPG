using UnityEngine;
public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab;

    [Header("スポーン間隔")]

    public float spawnInterval = 2f;

    [Header("出現範囲")]

    public float spawnRange = 10f;

    private float timer;

    void Update()
    {

        timer += Time.deltaTime;



        if (timer >= spawnInterval)
        {

            SpawnEnemy();

            timer = 0f;

        }

    }

    void SpawnEnemy()
    {

        Vector3 randomPos = new Vector3(Random.Range(-spawnRange, spawnRange), 0.5f,Random.Range(-spawnRange, spawnRange));



        Instantiate(enemyPrefab, randomPos, Quaternion.identity);

    }

}
