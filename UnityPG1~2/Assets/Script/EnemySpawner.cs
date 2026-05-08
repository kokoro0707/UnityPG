using UnityEngine;
public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    [Header("スポーン間隔")]

    public float spawnInterval = 2f;

    [Header("出現範囲")]

    public float spawnRange = 10f;

    public float spawnY = 0.5f;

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

        Vector3 randomPos = new Vector3(Random.Range(-spawnRange, spawnRange), spawnY,Random.Range(-spawnRange, spawnRange));


        int index = Random.Range(0, enemyPrefabs.Length);

        Instantiate(enemyPrefabs[index], randomPos, Quaternion.identity);

    }

}
